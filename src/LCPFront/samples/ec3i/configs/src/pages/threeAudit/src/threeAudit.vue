<template>
  <el-container>
    <el-header>
      <vxe-form :data="searchForm" @reset="reload">
        <vxe-form-item
          :span="4"
          :title="t('approve_type')"
          field="APPROVE_TYPE"
        >
          <el-select
            v-model="searchForm.APPROVE_TYPE"
            clearable
            :placeholder="t('tg_placeholder')"
          >
            <el-option value="Recipe" :label="t('recipe')"></el-option>
            <el-option value="EWI" label="EWI"></el-option>
            <el-option
              value="AlarmRepeat"
              :label="t('alarm_repeat')"
            ></el-option>
          </el-select>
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
            clearable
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
          <el-cascader
            v-model="searchForm.BPM_PROC_TL_ID"
            clearable
            :emitPath="false"
            :show-all-levels="false"
            :options="templateList"
            :placeholder="t('tg_placeholder')"
            @change="handleCascaderChange"
          >
          </el-cascader>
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
            clearable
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
            <vxe-button @click="reload">{{ t("btn_reset") }}</vxe-button>
            <vxe-button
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
    <el-main>
      <vxe-table
        ref="xTable"
        border
        resizable
        keep-source
        highlight-current-row
        highlight-hover-row
        auto-resize
        align="center"
        style="height: 99%"
        :tree-config="{ childrenField: 'children' }"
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
      <bpmInsert
        ref="refBpmBindComp"
        @compCommit="(bpmFormData) => compBindCommit(bpmFormData)"
      ></bpmInsert>
    </vxe-modal>
  </el-container>
</template>
<script setup>
import CNotification from "@/widgets/__notification/index.js";
import bpmInsert from "./threeAuditInsert.vue";
import { Hooks, Utils } from "@lcp/xrenderer";

import { onMounted, ref } from "vue";

const { I18n } = Hooks;
const { request } = Utils;

const { t } = I18n.useTranslate();

const loading = ref(false);
const refxTable = ref(null);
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
const eqpModelList = ref([]);
const factoryList = ref([]);
const eqpTypeList = ref([]);
onMounted(() => {
  //初始化下拉框
  initComboBpmProcess();
  getFactory();
  getEqpType();
  searchEvent();
});
const getFactory = async () => {
  const { data: { list = [] } = {} } =
    (await request({
      method: "get",
      url: "/api/Common/GetFactory",
    })) || {};
  factoryList.value = list;
};
const getEqpType = async () => {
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

//复制
const copyTrees = (source, target, how) => {
  for (const s of source) {
    //处理s节点
    const t = how(s);
    target.push(t);
    if (s.children?.length) {
      t.children = [];
      copyTrees(s.children, t.children, how);
    }
  }
};

const initComboBpmProcess = () => {
  request({
    method: "get",
    url: "/api/Bpm/GetProcessKindCombList",
    reqData: { isShowAll: true },
  }).then((res) => {
    //原始森林
    const sourceTrees = JSON.parse(res.data);
    //目标森林
    const targetTrees = [];
    //调用
    copyTrees(sourceTrees, targetTrees, (s) => {
      return {
        label: s.label,
        value: s.id,
      };
    });
    templateList.value = targetTrees;
  });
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
    eqpModelList.value = [];
  }
};
const getTable = (currentPage, pageSize) => {
  let templateId = searchForm.value.BPM_PROC_TL_ID ?? "";
  request({
    method: "get",
    url: "/api/Bpm/GetProcessKindList",
    reqData: {
      templateId: templateId,
      Page: currentPage,
      Size: pageSize,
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
  searchForm.value = {
    BPM_PROC_TL_ID: "",
    EQP_TYPE: "",
    MODEL_ID: "",
    FAC_ID: "",
    APPROVE_TYPE: "",
  };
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
  return new Promise((resolve) => {
    request({
      method: "get",
      url: "/api/Bpm/GetProcessBindList",
      reqData: {
        approveType: approveType,
        templateId: row.id,
        facId: facId,
        eqpType: eqpType,
        modelId: modelId,
      },
    }).then((res) => {
      if (!res.data.IsOk) {
        CNotification.openWarning(res.data.Msg);
      } else {
        row.childData = res.data.List;
      }
    });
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
  const validateFlag = await refBpmBindComp.value.compFormSubmit();
  if (!validateFlag) {
    //重置 阻止弹窗关闭 标识
    preventEvent.value = false;
    return;
  }

  //重置 阻止弹窗关闭 标识
  preventEvent.value = false;
  //组装数据，发送请求
  request({
    method: "post",
    url: "/api/Bpm/BindBpmProcess",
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
</script>

<style lang="scss" scoped>
.el-header,
.el-footer {
  padding: 0;
  height: max-content !important;
}

.el-main {
  padding: 0;
  height: 100% !important;
}

::v-deep.vxe-toolbar .vxe-tools--operate {
  padding-left: 0.8em;
}
::v-deep.vxe-modal--wrapper .vxe-modal--content {
  display: flex;
  justify-content: center;
}
</style>
