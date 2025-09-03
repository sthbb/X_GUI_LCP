<template>
  <el-container>
    <el-header>
      <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
        <vxe-form-item
          :span="4"
          :title="t('approve_type')"
          field="APPROVE_TYPE"
        >
          <template #default="{ data }">
            <vxe-select
              v-model="data.APPROVE_TYPE"
              clearable
              style="width: 100%"
              :placeholder="t('tg_placeholder')"
            >
              <vxe-option value="Recipe" :label="t('recipe')"></vxe-option>
              <vxe-option value="EWI" label="EWI"></vxe-option>
              <vxe-option
                value="AlarmRepeat"
                :label="t('alarm_repeat')"
              ></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :span="4"
          :title="t('FactoryId')"
          field="FAC_ID"
          reset-value=""
        >
          <el-select
            v-model="searchForm.FAC_ID"
            :placeholder="t('tg_placeholder')"
          >
            <el-option
              :label="item"
              :value="item"
              :key="item"
              v-for="item in factoryList"
            />
          </el-select>
        </vxe-form-item>
        <vxe-form-item
          :span="4"
          :title="t('tb_bpm_process')"
          field="BPM_PROC_TL_ID"
          reset-value=""
        >
          <template #default="{ data }">
            <el-cascader
              style="width: 100%"
              v-model="data.BPM_PROC_TL_ID"
              clearable
              :emitPath="false"
              :show-all-levels="false"
              :options="templateList"
              :placeholder="t('tg_placeholder')"
              @change="handleCascaderChange"
            >
              <template slot-scope="{ node, data }">
                <span>{{ data.label }}</span>
                <span v-if="!node.isLeaf"> ({{ data.children.length }}) </span>
              </template>
            </el-cascader>
          </template>
        </vxe-form-item>
        <vxe-form-item :span="12">
          <template v-slot>
            <span style="display: none">换行，占位行</span>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :span="4"
          :title="t('tb_eqp_type_kind')"
          field="EQP_TYPE"
          reset-value=""
        >
          <el-select
            v-model="searchForm.EQP_TYPE"
            :placeholder="t('tg_placeholder')"
            @change="eqpTypeChange"
          >
            <el-option
              :key="item"
              :label="item"
              :value="item"
              v-for="item in eqpTypeList"
            />
          </el-select>
        </vxe-form-item>
        <vxe-form-item
          :span="4"
          :title="t('tb_addeqp_modelid')"
          field="MODEL_ID"
          reset-value=""
        >
          <el-select
            v-model="searchForm.MODEL_ID"
            :placeholder="t('tg_placeholder')"
            clearable
          >
            <el-option
              v-for="(item, index) in eqpModelList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </vxe-form-item>
        <vxe-form-item>
          <template v-slot>
            <vxe-button status="primary" @click="searchEvent">{{
              t("btn_query")
            }}</vxe-button>
            <vxe-button icon="fa fa-undo" @click="reload">{{
              t("btn_reset")
            }}</vxe-button>
            <vxe-button
              icon="fa fa-plus"
              @click="
                () => {
                  showModelEdit = true;
                  selectRow = null;
                }
              "
              >{{ t("btn_add") }}</vxe-button
            >
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-main style="height: 100%">
      <vxe-table
        ref="xTable"
        border
        resizable
        keep-source
        highlight-current-row
        highlight-hover-row
        auto-resize
        align="center"
        height="99%"
        :tree-config="{ children: 'children' }"
        :expand-config="{ lazy: true, loadMethod: loadContentMethod }"
        :data="tableData"
      >
        <vxe-table-column
          field="SEQ"
          type="seq"
          :title="t('tb_menu_index')"
          width="60"
        ></vxe-table-column>
        <vxe-table-column
          field="label"
          :title="t('process_name')"
          tree-node
        ></vxe-table-column>
        <vxe-table-column type="expand" width="80">
          <template v-slot:content="{ row }">
            <vxe-grid
              border
              resizable
              keep-source
              highlight-current-row
              highlight-hover-row
              auto-resize
              align="center"
              :columns="row.childCols"
              :data="row.childData"
            >
            </vxe-grid>
          </template>
        </vxe-table-column>
        <vxe-table-column
          field="version"
          :title="t('process_version')"
        ></vxe-table-column>
        <vxe-table-column
          field="current_version"
          :title="t('a_current_version')"
        ></vxe-table-column>
        <vxe-table-column
          field="is_enabled"
          :title="t('tb_wmc_rule_isEnable')"
          :edit-render="{
            name: '$select',
            options: isEnableColumnList,
            defaultValue: 'N',
          }"
        ></vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager
        style="background: white"
        :loading="loading"
        :current-page="tablePage.currentPage"
        :page-size="tablePage.pageSize"
        :total="tablePage.totalResult"
        :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]"
        @page-change="handlePageChange"
      >
      </vxe-pager>
    </el-footer>
    <vxe-modal
      class="def-vxe-modal"
      ref="myModelEdit"
      v-model="showModelEdit"
      type="confirm"
      :title="t('tb_bpm_process')"
      width="600"
      height="400"
      destroy-on-close
      :esc-closable="true"
      :showFooter="true"
      :loading="submitLoading"
      :before-hide-method="beforeHideMethod"
      @confirm="confirmEvent"
    >
      <template v-solt:default>
        <!-- <bpm-insert
          ref="refBpmBindComp"
          :tRowSelected="selectRow"
          @compCommit="compBindCommit"
        ></bpm-insert> -->
      </template>
    </vxe-modal>
    <vxe-modal
      class="def-vxe-modal"
      ref="myModelDetail"
      v-model="showModelDetail"
      type="alert"
      :title="t('tb_bpm_process')"
      width="1024"
      height="570"
      destroy-on-close
      :esc-closable="true"
      :showFooter="true"
      :loading="submitLoading"
      :before-hide-method="beforeHideMethod"
    >
      <template v-solt:default>
        <!-- <bpm-select ref="bpmSelectComp" :processId="selectChildRow.BPM_PROC_ID"></bpm-select> -->
        <!-- <bpm-select
          ref="bpmSelectComp"
          processId="3a0c608f-3ff1-d168-9f9b-98abbc97ee6a"
        ></bpm-select> -->
        <!-- <bpm-select ref="bpmSelectComp" processId=""></bpm-select> -->
      </template>
    </vxe-modal>
  </el-container>
</template>
<script setup>
import bpmTemplate from "./bpmTemplate.json";
import CNotification from "@/widgets/__notification/index.js";
// import bpmInsert from "./threeAuditInsert.vue";
// import bpmSelect from "./threeAuditSelect.vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import { request } from "@lcp/xrenderer/utils/index.js";
import { onMounted, ref } from "vue";
const { t } = I18n.useTranslate();
const eqpModelList = ref([]);
const loading = ref(false);
const refxTable = ref(null);
const refSearchForm = ref(null);
const refBpmBindComp = ref(null);
const showModelEdit = ref(false);
const showModelDetail = ref(false);
const submitLoading = ref(false);
const preventEvent = ref(false);
const selectRow = ref(null);
const selectChildRow = ref(null);
const templateList = ref([]);
const isEnableColumnList = ref([
  { value: "false", label: "N" },
  { value: "true", label: "Y" },
]);
const tableData = ref([]);
const tablePage = ref({
  currentPage: 1,
  pageSize: 10,
  totalResult: 0,
});
const searchForm = ref({
  BPM_PROC_TL_ID: "",
  EQP_TYPE: "",
  MODEL_ID: "",
  FAC_ID: "",
  APPROVE_TYPE: "",
});

const factoryList = ref([]);
const eqpTypeList = ref([]);
onMounted(() => {
  //初始化下拉框
  initComboBpmProcess();
  getFactory();
  getEqpType();
});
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
//初始化设备型号
const initComboEqpModel = () => {
  request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpModel",
    reqData: {
      eqpType: searchForm.value.EQP_TYPE,
    },
  }).then((res) => {
    // eqpModelList.value = res.map((m) => {
    eqpModelList.value = res.data.records.map((m) => {
      return {
        id: m.MODEL_ID,
        value: m.MODEL_ID,
        label: m.MODEL_ID,
      };
    });
  });
};
const initComboBpmProcess = () => {
  request({
    method: "get",
    url: "/Bpm/GetProcessKindCombList",
    reqData: { isShowAll: true },
  }).then((res) => {
    const data = res.data;
    //const data = bpmTemplate
    //console.log("DNO获取到的数据："+JSON.stringify(data))
    templateList.value =
      // 递归处理子节点
      data?.map(async (item) => {
        let itemHandle = {
          value: item.id,
          label: item.label,
          children: await processNode(item.children),
          leaf: !!item.is_kind ? false : true,
        };
        // el-cascader 叶子节点不能有children属性
        if (itemHandle.children.length == 0 && !!itemHandle.leaf) {
          delete itemHandle.children;
        }
        return itemHandle;
      });
    //console.log("EC3I处理后的数据："+JSON.stringify(this.templateList))
  });
};
const processNode = async (childArr) => {
  let processedChildren = [];
  processedChildren = await Promise.all(
    // 递归处理子节点
    childArr?.map(async (item) => {
      let itemHandle = {
        value: item.id,
        label: item.label,
        children: await processNode(item.children),
        leaf: !!item.is_kind ? false : true,
      };
      // el-cascader 叶子节点不能有children属性
      if (itemHandle.children.length == 0 && !!itemHandle.leaf) {
        delete itemHandle.children;
      }
      return itemHandle;
    })
  );
  return processedChildren;
};
const handleCascaderChange = (value) => {
  if (Array.isArray(value)) {
    // 只获取叶子节点的 value 值
    searchForm.value.BPM_PROC_TL_ID = value[value.length - 1];
  } else {
    searchForm.value.BPM_PROC_TL_ID = value;
  }
};
const eqpTypeChange = () => {
  searchForm.value.MODEL_ID = undefined;
  if (searchForm.value.EQP_TYPE) {
    initComboEqpModel(searchForm.value.EQP_TYPE);
  } else {
    eqpModelList = [];
  }
};
const getTable = (currentPage, pageSize) => {
  let templateId = searchForm.value.BPM_PROC_TL_ID ?? "";
  request({
    method: "get",
    url: "/Bpm/GetProcessKindList",
    reqData: {
      templateId: templateId,
      currentPage: currentPage,
      pageSize: pageSize,
    },
  }).then((res) => {
    if (!res.data.IsOk) {
      CNotification.openWarning(res.data.Msg);
      return;
    }
    tableData.value = res.data.List;
    tablePage.value.totalResult = res.data.RecordsTotal;
  });
};
const handlePageChange = ({ currentPage, pageSize }) => {
  tablePage.value.currentPage = currentPage;
  tablePage.value.pageSize = pageSize;
  getTable(currentPage, pageSize);
};
const searchEvent = () => {
  // 清除所有状态
  refxTable.value = "";
  // 获取新数据
  tablePage.value.currentPage = 1;
  getTable(1, tablePage.value.pageSize);
};
const reload = async () => {
  //重置查询条件
  refSearchForm.value = "";
  //查询表单
  searchEvent();
};
const loadContentMethod = ({ row }) => {
  let approveType = searchForm.value.APPROVE_TYPE ?? "";
  let facId = searchForm.value.FAC_ID ?? "";
  let eqpType = searchForm.value.EQP_TYPE ?? "";
  let modelId = searchForm.value.MODEL_ID ?? "";

  row.childCols = [
    { type: "seq", title: t("tb_menu_index"), width: "60" },
    { field: "EQP_TYPE", title: "EQP_TYPE" },
    { field: "MODEL_ID", title: "MODEL_ID" },
    { field: "APPROVE_TYPE", title: "APPROVE_TYPE" },
    { field: "FAC_ID", title: "FAC_ID" },
    // { title: t('tb_col_action'), width: 100, align:"center", slots: { default: 'operate' }}
  ];
  request({
    method: "get",
    url: "/Bpm/GetProcessBindList",
    reqData: {
      approveType: approveType,
      templateId: "",
      facId: facId,
      eqpType: eqpType,
      modelId: modelId,
    },
  }).then((res) => {
    if (!res.data.IsOk) {
      CNotification.openWarning(res.data.Msg);
      return;
    }
    row.childData = res.data.List;
    resolve(row);
  });
};
const beforeHideMethod = () => {
  if (preventEvent.value) {
    return new Error();
  }
};
const confirmEvent = async () => {
  //异步操作前，阻止弹窗关闭
  preventEvent.value = true;

  //异步校验提交表单(基本页面、参数页面)
  const compForm = refBpmBindComp.value.refCompForm;
  const validateFlag1 = await compForm.submit();
  if (!validateFlag1) {
    //重置 阻止弹窗关闭 标识
    preventEvent.value = false;
    return;
  }

  //重置 阻止弹窗关闭 标识
  preventEvent.value = false;
  //组装数据，发送请求
  request({
    method: "post",
    url: "/Bpm/BindBpmProcess",
    reqData: selectRow.value,
  }).then((res) => {
    if (!res.data.IsOk) {
      CNotification.openWarning(res.data.Msg);
      return;
    }
    //手动关闭弹窗
    showModelEdit.value = false;
    CNotification.openSuccess(res.data.Msg);
    reload();
  });
};
const compBindCommit = (bpmFormData) => {
  selectRow.value = Object.assign({}, bpmFormData);
};
const showProcessInfo = (childRow, childIndex) => {
  showModelDetail.value = true;
  selectChildRow.value = childRow;
};
</script>

<style scoped>
.el-header,
.el-footer {
  padding: 0;
  height: max-content !important;
}
.el-main {
  padding: 0;
  height: 100% !important;
}
</style>
