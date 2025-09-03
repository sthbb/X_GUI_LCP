<script setup>
import X2dFmb from "@lcp/3dfmb";
import { Hooks, Utils } from "@lcp/xrenderer";

import { toRef, defineExpose, watch, ref, nextTick, onMounted } from "vue";
import { ElMessage, ElMessageBox } from "element-plus";

import CNotification from "@/widgets/__notification/index.js";
import { cloneDeep } from "lodash-es";

const { I18n } = Hooks;
const { request } = Utils;

const { t } = I18n.useTranslate();
const stageData = ref({});
const showEqpInfoList = ref([]);
const statusColor = ref([]);
const eqpInfoList = ref([]);

//#region 组件相关参数定义
// 运行模式
//   mode: {
//     type: String,
//     default: "design",
//   },
//舞台数据
//   stageData: {
//     type: Object,
//     default: {},
//   },
//设备信息弹框
//   showEqpInfoList: {
//     type: Array,
//     default: [],
//   },
// 设备信息
//   eqpInfoList: {
//     type: Array,
//     default: [],
//   },
// 是否使用signalr
//   useSignalR: { type: Boolean, default: true },
//   signalRName: {
//     type: String,
//     default: "ThreeDFMBMonitor",
//   },
//   signalRMethodName: {
//     type: String,
//     default: "ThreeFmbData",
//   },
//#endregion
//mode
const deviceList = ref([]);

const searchForm = ref({
  facId: "",
  eqpType: "",
  areaId: "",
  lineId: "",
  modelId: "",
});

const filterEqpData = ref([]);

const filterRegionData = ref([]);

const allEqpTypeAndModelList = ref([]);

const factoryList = ref([]);

const eqpTypeList = ref([]);

const areaIdList = ref([]);

const lineList = ref([]);

const eqpModelList = ref([]);

const refMode = ref("run");

const rules = {
  facId: [
    {
      required: true,
      message: t("rms_tip_factory_type"),
      trigger: "change",
    },
  ],
  areaId: [
    {
      required: true,
      message: t("tb_must_areaid"),
      trigger: "change",
    },
  ],
};
let saveData;

const initData = () => {
  getEqpInfonList();
  getElementBarData();
  getStageDataInfo();
  getAllEqpTypeAndModelId();
};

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

const getAreaId = async () => {
  const { data = [] } =
    (await request({
      method: "get",
      url: "/api/Common/GetEnumDefListByEnumId",
      reqData: {
        enumId: "AREA_ID",
      },
    })) || [];
  areaIdList.value = data;
  searchForm.value.areaId = "";
};
const getLineId = async () => {
  const { data = [] } =
    (await request({
      method: "get",
      url: "/api/EqpListen/GetLineData",
      reqData: {
        eqpType: searchForm.value.eqpType ?? "",
        areaId: searchForm.value.areaId ?? "",
      },
    })) || [];
  lineList.value = data.records ?? [];
  searchForm.value.lineId = "";
};
//初始化设备型号
const getEqpModel = () => {
  request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpModel",
    reqData: {
      eqpType: searchForm.value.eqpType ?? "",
    },
  }).then((res) => {
    eqpModelList.value = res.data.records.map((m) => {
      return {
        id: m.MODEL_ID,
        value: m.MODEL_ID,
        label: m.MODEL_ID,
      };
    });
  });
};
const getEqpInfonList = () => {
  request({
    method: "get",
    url: "/api/EqpListen/GetFMBQueryData",
    reqData: {
      eqpType: "",
      modelId: "",
      facId: "",
    },
  }).then((res) => {
    if (res.data.records.length > 0) {
      eqpInfoList.value = res.data.records;
    } else {
    }
  });
};

const getStageDataInfo = () => {
  if (searchForm.value.facId == "") {
    CNotification.openWarning(t("please_choose_factory"));
    return;
  }
  if (searchForm.value.areaId == "") {
    CNotification.openWarning(t("tb_must_areaid"));
    return;
  }
  request({
    method: "get",
    url: "/api/ThreeDfmb/Get3DFMBData",
    reqData: {
      facId: searchForm.value.facId,
      areaId: searchForm.value.areaId,
    },
  }).then((res) => {
    if (Object.keys(res.data).length > 0) {
      stageData.value =
        refMode.value == "design"
          ? JSON.parse(res.data.STAGE_DATA)
          : filterDataFunction(JSON.parse(res.data.STAGE_DATA));
      showEqpInfoList.value = JSON.parse(res.data.EQP_SHOW_INFO);
      statusColor.value = JSON.parse(res.data.STATUS_COLOR);
      saveData = res.data;
      // CNotification.openSuccess(t("alert_querySuccess"));
    } else {
      saveData = {};
      stageData.value = {};
      showEqpInfoList.value = [];
      statusColor.value = [];
      CNotification.openSuccess(t("no_data"));
    }
  });
};

const getElementBarData = () => {
  request({
    method: "get",
    url: "/api/ThreeDfmb/GetElementBarData",
    reqData: {},
  }).then((res) => {
    if (res.data.records?.length > 0) {
      deviceList.value = res.data.records;
    } else {
    }
  });
};

const disabled = ref(false);

const saveEditedData = (val) => {
  if (searchForm.value.facId == "") {
    CNotification.openWarning(t("please_choose_factory"));
    return;
  }
  saveData.STAGE_DATA = JSON.stringify(val.stageData);
  saveData.STATUS_COLOR = JSON.stringify(val.statusColor);
  saveData.EQP_SHOW_INFO = JSON.stringify(val.showEqpInfoList);
  saveData.FAC_ID = searchForm.value.facId;
  saveData.AREA_ID = searchForm.value.areaId;
  // //区域信息
  // if (filterEqpData.value.length > 0) {
  //   saveData.STAGE_DATA.layers[2].push(cloneDeep(filterEqpData.value));
  // }
  // if (filterRegionData.value.length > 0) {
  //   saveData.STAGE_DATA.layers[0].push(cloneDeep(filterEqpData.value));
  // }
  request({
    method: "post",
    url: "/api/ThreeDfmb/SaveOrUpdate3DFMBData",
    reqData: {
      data: saveData,
      recordDeviceLocation: val.recordDeviceLocation ?? [],
    },
  }).then((res) => {
    if (res.data.IsOk) {
      CNotification.execSuccess();
      disabled.value = false;
      refMode.value = "run";
      initData();
    } else {
      CNotification.openWarning(res.data.message);
    }
  });
};

const changeMode = () => {
  if (searchForm.value.facId == "") {
    CNotification.openWarning(t("please_choose_factory"));
    return;
  } else if (searchForm.value.areaId == "") {
    CNotification.openWarning(t("tb_must_areaid"));
    return;
  } else {
    refMode.value = "design";
    disabled.value = true;
    initData();
  }
};

const changeModeToRun = () => {
  if (searchForm.value.facId == "") {
    CNotification.openWarning(t("please_choose_factory"));
    return;
  }
  ElMessageBox.confirm(t("tb_confirm_logout"), "Warning", {
    confirmButtonText: t("login_button_confirm"),
    cancelButtonText: t("a_cancel"),
    type: "warning",
  })
    .then(() => {
      initData();
      refMode.value = "run";
      disabled.value = false;
    })
    .catch(() => { });
};

const resetEvent = () => {
  searchForm.value = {
    facId: "",
    eqpType: "",
    areaId: "",
    lineId: "",
    modelId: "",
  };
  stageData.value = {};
  showEqpInfoList.value = [];
  statusColor.value = [];
};

const saveElementBarData = (data) => {
  request({
    method: "post",
    url: "/api/ThreeDfmb/UploadImgFile",
    file: true,
    reqData: {
      elementType: data.elementType,
      dType: data.dtype,
      name: data.name,
      id: data.id,
      label: data.label,
      width: data.width,
      height: data.height,
      parentId: data.parentId,
      eqpType: data.parentId,
      modelId: data.name,
      imageUrl: data.imageUrl,
      formFile: data.imgInfo,
    },
  }).then((res) => {
    if (res.data.IsOk) {
      CNotification.execSuccess();
      getElementBarData();
    } else {
      CNotification.openWarning(res.data.message);
    }
  });
};

const deleteElementBarItem = (element, parent) => {
  request({
    method: "get",
    url: "/api/ThreeDfmb/DeleteImgFile",
    reqData: {
      elementId: element,
      parentId: parent,
    },
  }).then((res) => {
    if (res.data.IsOk) {
      CNotification.execSuccess();
      getElementBarData();
    } else {
      CNotification.openWarning(res.data.Msg);
    }
  });
};
const filterDataFunction = (data) => {
  //过滤区域
  data.layers[0].children = data.layers[0].children.filter(
    (v) =>
      // (v.regionId == searchForm.value.areaId ||
      //   searchForm.value.areaId == "") &&
      v.laneId == searchForm.value.lineId || searchForm.value.lineId == ""
  );
  data.layers[2].children = data.layers[2].children.filter(
    (v) =>
      (v.eqpType == searchForm.value.eqpType ||
        searchForm.value.eqpType == "") &&
      (v.modelId == searchForm.value.modelId ||
        searchForm.value.modelId == "") &&
      // (v.regionId == searchForm.value.areaId ||
      //   searchForm.value.areaId == "") &&
      (v.laneId == searchForm.value.lineId || searchForm.value.lineId == "")
  );
  return data;
};
const getAllEqpTypeAndModelId = () => {
  request({
    method: "get",
    url: "/api/EqpListen/GetAllEqpTypeAndModelId",
  }).then((res) => {
    if (res.data.records.length > 0) {
      allEqpTypeAndModelList.value = res.data.records;
    } else {
    }
  });
};
onMounted(() => {
  getFactory();
  getEqpType();
  getAreaId();
});
</script>
<template>
  <div style="
      width: 100%;
      height: 100%;
      display: flex;
      flex-direction: column;
      overflow: hidden;
    " class="c-page-toolbar">
    <el-form :model="searchForm" ref="ruleFormRef" :rules="rules" :inline="true" label-position="right">
      <el-form-item :label="t('tb_eqplv_facid')" prop="facId">
        <el-select v-model="searchForm.facId" :placeholder="t('tg_placeholder')" :disabled="disabled" clearable>
          <el-option :label="item" :value="item" :key="item" v-for="item in factoryList" />
        </el-select>
      </el-form-item>
      <el-form-item :label="t('tb_menu_AREAID')" prop="areaId">
        <el-select v-model="searchForm.areaId" :placeholder="t('tg_placeholder')" :disabled="disabled"
          @change="getLineId" clearable>
          <el-option :label="item.ENUM_VAL_DESC" :value="item.ENUM_VAL" :key="item" v-for="item in areaIdList" />
        </el-select>
      </el-form-item>
      <el-form-item :label="t('tb_eqp_type_kind')" prop="eqpType">
        <el-select v-model="searchForm.eqpType" :placeholder="t('tg_placeholder')" :disabled="disabled"
          @change="getEqpModel" clearable>
          <el-option :label="item" :value="item" :key="item" v-for="item in eqpTypeList" />
        </el-select>
      </el-form-item>
      <el-form-item :label="t('tb_lineId')" prop="lineId">
        <el-select v-model="searchForm.lineId" :placeholder="t('tg_placeholder')" :disabled="disabled" clearable>
          <el-option :label="item.LINE" :value="item.LINE" :key="item" v-for="item in lineList" />
        </el-select>
      </el-form-item>
      <el-form-item :label="t('tb_model_id')" prop="modelId">
        <el-select v-model="searchForm.modelId" :placeholder="t('tg_placeholder')" :disabled="disabled" clearable>
          <el-option v-for="(item, index) in eqpModelList" :key="index" :value="item.value" :label="item.label">
          </el-option>
        </el-select>
      </el-form-item>
      <el-form-item v-if="refMode == 'run'">
        <el-button @click="initData()" square type="primary">{{
          t("a_Query")
          }}</el-button>
        <el-button @click="resetEvent()" square>{{ t("btn_reset") }}</el-button>
      </el-form-item>
    </el-form>
    <!-- <el-divider style="margin-top: 0" /> -->
    <div style="flex: 1; overflow: hidden">
      <el-button v-if="refMode == 'run'" circle type="success" class="fa-solid fa-paintbrush"
        style="position: absolute; bottom: 100px; right: 90px; z-index: 1000" @click="changeMode"></el-button>
      <el-button v-if="refMode == 'design'" circle type="primary" class="fa-solid fa-arrow-right-from-bracket"
        style="position: absolute; bottom: 100px; right: 90px; z-index: 1000" @click="changeModeToRun"></el-button>
      <X2dFmb :mode="refMode" @saveEditedData="saveEditedData" @saveElementBarData="saveElementBarData"
        @deleteElementBarItem="deleteElementBarItem" :stageData="stageData" :showEqpInfoList="showEqpInfoList"
        :statusColor="statusColor" :eqpInfoList="eqpInfoList" :deviceList="deviceList"
        :allEqpTypeAndModelList="allEqpTypeAndModelList" :showFilterArea="true" />
    </div>
  </div>
</template>
<style lang="scss" scoped></style>
