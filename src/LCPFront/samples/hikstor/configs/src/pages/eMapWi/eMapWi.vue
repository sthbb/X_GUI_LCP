<script setup>
import { ref } from "vue";
import { request } from "@lcp/xrenderer/utils/index.js";
import CusTable from "../ppc/component/CusTable.vue";
import EditEMapWi from "./editEMapWi.vue";
import ThreeAuditSelect from "../threeAuditSelect/src/threeAuditSelect.vue";
import { columns, ewiStateList, rules as initRules } from "./utils/initData.js";
import { toast, confirm } from "../ppc/utils/initData.js";
import { ElNotification } from "element-plus";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
const { t } = I18n.useTranslate();
const isPublic = import.meta.env.MODE === 'production'
const getRules = () => {
  for (const [key, value] of Object.entries(initRules)) {
    value[0].message = t(value[0].message);
  }
  return initRules;
};
const rules = ref(getRules());
const searchForm = ref({
  facId: isPublic ? "" : "FAC_1",
  eqpType: isPublic ? "" : "DieBond",
  venderId: isPublic ? "" : "AGB",
  waferType: "",
  dieType: "",
  ewiState: isPublic ? "" : "Y",
  rowct: "",
  colct: "",
  fnloc: "",
  pageCurrent: 1,
  pageSize: 10,
});
const tableData = ref({
  columns: columns,
  data: [],
  page: {
    pageCurrent: 1,
    pageSize: 10,
  },
});
const type = ref(2); //模态框中的类型  2是EditEMapWi 新增 3是EditEMapWi 编辑  1是流程图预览
const isVisible = ref(false);
const modelData = ref({});
const ruleFormRef = ref(null);
const processId = ref();
const getFactory = async () => {
  const { data: { list = [] } = {} } =
    (await request({
      method: "get",
      url: "/api/Common/GetFactory",
    })) || {};
  factoryList.value = list;
};
const getEqpType = async (page) => {
  const { data = [] } =
    (await request({
      method: "get",
      url: "/api/EqpManagement/GetAllEqpStation",
    })) || [];
  eqpTypeList.value = data.map((v) => v.ENUM_VAL);
};
let factoryList = ref(getFactory());
let eqpTypeList = ref(getEqpType());
const toSearch = async (ruleFormRef) => {
  const isValid = ruleFormRef && (await ruleFormRef.validate((valid) => valid));
  if (ruleFormRef && !isValid) {
    return;
  }
  const start = (searchForm.value.pageCurrent - 1) * searchForm.value.pageSize
  const { data: { list = [], recordsTotal = 0 } = {} } =
    (await request({
      method: "get",
      url: "/api/WaferMap/GetWaferEwi",
      reqData: {...searchForm.value,start},
    })) || {};
  tableData.value.data = list;
  tableData.value.page = {
    total:recordsTotal,
    pageCurrent:searchForm.value.pageCurrent,
    pageSize:searchForm.value.pageSize
  }
  isVisible.value = false;
};
const pageChange = (data) => {
  searchForm.value = { ...searchForm.value, ...data };
  toSearch();
};
// 获取图片
const getWaferEwiPic = async (params) => {
  return await request({
    method: "post",
    url: "/api/WaferMap/GetWaferEwiPic",
    reqData: params,
  });
};
// 审批详情接口
const getApproveInfoGroupByNode = async (params) => {
  return await request({
    method: "get",
    url: "/api/Bpm/GetApproveInfoGroupByNode",
    reqData: params,
  });
};
//详情
const toDetail = async (data) => {
  let rowData = { ...data, disabled: true, remarkDisabled: true };
  const imgData = await getWaferEwiPic(rowData);
  if (!imgData.data.IsOk) {
    toast(imgData.data.Msg);
    return;
  }
  if (
    !imgData.data.MapPic ||
    !imgData.data.MapRefpPic ||
    !imgData.data.RealMapPic ||
    !imgData.data.RealRefpPic
  ) {
    toast(t("tb_png_lost"));
    return;
  }
  rowData = { ...rowData, ...imgData.data };
  const detail = await getApproveInfoGroupByNode({
    processId: data.BPM_PROC_ID,
  });
  if (!detail.IsOk) {
    toast(detail.Msg);
    return;
  }
  Object.keys(detail.Dict).forEach((key, index) => {
    if (index === 0 || index === 1) {
      const approveUserStr = detail.Dict[key]
        .map((v) => v.HANDLER_NAME)
        .join(",");
      const lastFinishTime = detail.Dict[key]
        .map((v) => v.FINISH_TIME)
        .sort((a, b) => {
          return new Date(a) - new Date(b);
        })
        .slice(-1)[0]; //时间取最早
      rowData[index === 0 ? "CHECK_USER" : "CONFIRM_USER"] = approveUserStr;
      rowData[index === 0 ? "CHECK_TIME" : "CONFIRM_TIME"] = lastFinishTime;
    }
  });
  modelData.value = rowData;
  isVisible.value = true;
  type.value = 3;
};
//新增
const toAdd = async (ruleFormRef) => {
  const isValid = await ruleFormRef.validate((valid) => valid);
  if (!isValid) {
    return;
  }
  modelData.value = {
    FAC_ID: searchForm.value.facId,
    EQP_TYPE: searchForm.value.eqpType,
  };
  type.value = 2;
  isVisible.value = true;
};
//删除
const toDelete = async (data) => {
  const isConfirm = await confirm(
    t("tb_menu_del_data"),
    t("notice"),
    t("login_button_confirm"),
    t("btn_cancel")
  );
  if (isConfirm !== "confirm") {
    return;
  }
  const { IsOk = false } =
    (await request({
      method: "post",
      url: "/api/WaferMap/deleteEwi",
      reqData: data,
    })) || {};
  IsOk ? pageChange({ pageCurrent: 1 }) : toast(t("tb_permission_insufficient"));
  IsOk && toast("tb_operation_success");
};
//发起审批前检测有没有流程
const checkHasBpm = async () => {
  return await request({
    method: "get",
    url: "/api/Bpm/GetProcessBindList",
    reqData: {
      approveType: "EWI",
      templateId: "",
      facId: searchForm.value.facId,
      eqpType: searchForm.value.eqpType,
      modelId: searchForm.value.modelId,
    },
  });
};
//发起审批
const createBpmProcess = async (data) => {
  const { data: { IsOk, List = [] } = {} } = (await checkHasBpm()) || {};
  if (!IsOk) {
    toast(t("bind_bpm_process_first"));
    return;
  }
  const { data: res } =
    (await request({
      method: "post",
      url: "/api/Bpm/CreateBpmProcess",
      reqData: {
        approveType: "EWI",
        approveData: data,
        bpmConfig: List[0],
      },
    })) || {};
  if (res.IsOk) {
    ElNotification({
      title: t("success"),
      message: t("bpm_process_create_success"),
      type: "success",
    });
    pageChange({ pageCurrent: 1, ewiState: "A" });
  }
};
//创建Ewi
const createEwi = async (data) => {
  const { data:{IsOk = false, Msg = ""} ={} } =
    (await request({
      method: "post",
      url: "/api/WaferMap/createEwi",
      file: true,
      reqData: data,
    })) || {};
  if (!IsOk) {
    toast(Msg);
    return;
  }
  toast(t("alert_strip_genarate_14"));
  pageChange({ pageCurrent: 1 });
};
//审核锁定Ewi
const approveEwi = async (data) => {
  const { data:{IsOk = false, Msg = ""} ={} } =
    (await request({
      method: "post",
      url: "/api/WaferMap/approveEwi",
      reqData: data,
    })) || {};
  if (IsOk) {
    toast(t("tb_audit_success"));
    pageChange({ pageCurrent: 1 });
  } else if (Msg === "当前状态已过期，请刷新界面!") {
    toast(t("tb_status_expired"));
  } else {
    toast(t("tb_permission_insufficient") + (data.IsLock ? "" : Msg));
  }
};
//查看流程
const toBpmProcess = (data) => {
  isVisible.value = true;
  type.value = 1;
  processId.value = data.BPM_PROC_ID;
};
</script>
<template>
  <div class="c-page">
    <div class="c-page-toolbar">
      <el-form
        :model="searchForm"
        ref="ruleFormRef"
        :rules="rules"
        inline="true"
        label-position="right"
      >
        <el-form-item :label="t('tb_eqplv_facid')" prop="facId">
          <el-select
            v-model="searchForm.facId"
            :placeholder="t('tg_placeholder')"
          >
            <el-option
              :label="item"
              :value="item"
              :key="item"
              v-for="item in factoryList"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('tb_eqp_type_kind')" prop="eqpType">
          <el-select
            v-model="searchForm.eqpType"
            :placeholder="t('tg_placeholder')"
          >
            <el-option
              :key="item"
              :label="item"
              :value="item"
              v-for="item in eqpTypeList"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('colorset_cust')" prop="venderId">
          <el-input
            v-model="searchForm.venderId"
            :placeholder="t('tg_placeholder_input')"
          ></el-input>
        </el-form-item>
        <el-form-item :label="t('tb_wafermap_type')" prop="waferType">
          <el-input
            v-model="searchForm.waferType"
            :placeholder="t('tg_placeholder_input')"
          ></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_approveState')" prop="ewiState">
          <el-select
            v-model="searchForm.ewiState"
            :placeholder="t('tg_placeholder')"
          >
            <el-option
              v-for="item in ewiStateList"
              :key="item"
              :value="item"
              :label="item"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item :label="t('tb_strip_dieTrace_waferType')" prop="dieType">
          <el-input
            v-model="searchForm.dieType"
            :placeholder="t('tg_placeholder_input')"
          ></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_trace_column')" prop="colct">
          <el-input
            v-model="searchForm.colct"
            :placeholder="t('tg_placeholder_input')"
          ></el-input>
        </el-form-item>
        <el-form-item :label="t('tb_wafer_history_rowCt')" prop="rowct">
          <el-input
            v-model="searchForm.rowct"
            :placeholder="t('tg_placeholder_input')"
          ></el-input>
        </el-form-item>
        <el-form-item :label="t('tb_fnloc')" prop="fnloc">
          <el-input
            v-model="searchForm.fnloc"
            :placeholder="t('tg_placeholder_input')"
          ></el-input>
        </el-form-item>
        <el-form-item>
          <el-button @click="toSearch(ruleFormRef)" icon="Search" square>{{
            t("a_Query")
          }}</el-button>
          <el-button @click="toAdd(ruleFormRef)" icon="Plus" square>{{
            t("a_add")
          }}</el-button>
        </el-form-item>
      </el-form>
    </div>
    <div class="c-page-body">
      <CusTable
        :sourceData="tableData"
        @pageChange="
          (data) => {
            pageChange(data);
          }
        "
      >
        <template v-slot="{ data = {} }">
          <el-button link @click="toDetail(data)">{{
            t("tb_check_details")
          }}</el-button>
          <el-button
            link
            :disabled="
              !(
                (data.EWI_STATE === 'A' && !data.BPM_PROC_ID) ||
                data.EWI_STATE === 'N'
              )
            "
            @click="createBpmProcess(data)"
            >{{ t("btn_approval") }}</el-button
          >
          <el-button
            link
            :disabled="!data.BPM_PROC_ID"
            @click="toBpmProcess(data)"
            >{{ t("tb_check_bpm_details") }}</el-button
          >
          <el-button link @click="toDelete(data)">{{ t("btn_del") }}</el-button>
        </template>
      </CusTable>
    </div>
  </div>
  <el-dialog
    v-model="isVisible"
    width="1024px"
    :title="
      type === 1
        ? t('btn_trace_proc')
        : type === 2
        ? t('btn_enum_insert')
        : t('tb_check_details')
    "
  >
    <ThreeAuditSelect :processId="processId" v-if="type === 1" />
    <EditEMapWi
      v-else
      :modelData="modelData"
      @createEwi="createEwi"
      @approveEwi="approveEwi"
    />
  </el-dialog>
</template>
<style></style>
