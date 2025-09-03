<script setup>
import eqpType from "../../select/eqpType/index.vue";
import eqpModel from "../../select/eqpModel/index.vue";
import eqpId from "../../select/eqpId/index.vue";
import facId from "../../select/facID/index.vue";
import {
  ref,
  onMounted,
  onUnmounted,
  computed,
  onActivated,
  onDeactivated,
} from "vue";
import { components } from "@lcp/xwidgets";

const { CWafer } = { ...components };
import CNotification from "@/widgets/__notification";

import { GetWaferInProcessByEqpId } from "./api";
import { Hooks, Utils } from "@lcp/xrenderer";

const { request } = Utils;
const { SignalR, I18n } = Hooks;
const { t } = I18n.useTranslate();

const signalRChannel = SignalR.useSignalR();
const groupName = ref("WaferInProcessPointsMonitor");

const autoSearch = ref({
  count: "0",
  time: new Date(),
});
const waferMapView = ref(null);
const eqpModelList = ref([]);
const eqpModelRef = ref("");
const eqpIdRef = ref("");
const orlocList = ref([
  { value: "0", label: "Center" },
  { value: "1", label: "UpRight" },
  { value: "2", label: "UpLeft" },
  { value: "3", label: "DownLeft" },
  { value: "4", label: "DownRight" },
]);
const searchForm = ref({
  EQP_TYPE: "DieBond",
  MODEL_ID: "AD8312PLUS",
  FAC_ID: "",
  EQP_ID: "D1100-0042",
});
const searchFormRef = ref(null);
const angleList = ref([
  //组件限制传0，会不旋转
  { value: 0, label: "0" },
  { value: 90, label: "90" },
  { value: 180, label: "180" },
  { value: 270, label: "270" },
]);
const resultForm = ref({
  WAFER_ID: "",
  CUST_ID: "",
  LOT_ID: "",
  BCEQU: "",
  ROWCT: "",
  COLCT: "",
  FNLOC: "",
  ORLOC: "3", //为了便于作业人员查看，起始点默认左下
  SAMPLE_X: "",
  SAMPLE_Y: "",
  DO_X: "",
  DO_Y: "",
});
const waferData = ref({
  waferid: "waferMapViewInProcess",
  row: 0,
  column: 0,
  nullBin: ["."],
  goodBin: [],
  sourceText: "",
});
const allPointMap = ref({
  moveToPoint: [],
  pickUpPoint: [],
});
const pickDies = ref([]); // 捡起过的点
const highDies = ref([]); // 高亮过的点
const ANGLE = ref(null);

// //接收消息
// signalRChannel.on(()=>{});
onMounted(() => {
  signalRChannel.startServiceMonitorListener(
    groupName.value,
    "AllWaferInProcessWithDiePoints"
  );
  signalRChannel.on("signalR_Status", (status) => {
    signalRChannel.startServiceMonitorListener(
      groupName.value,
      "AllWaferInProcessWithDiePoints"
    );
  });
  // 将SignalR发来的数据 绑定到wafer数据
  signalRChannel.on("AllWaferInProcessWithDiePoints", async (obj = null) => {
    //此逻辑不能省略。否则不能及时拿到仅推送一次的历史点信息（前端赋值时，后端已推送完毕）
    if (
      !resultForm.value.WAFER_ID ||
      !searchForm.value.EQP_ID ||
      !waferMapView.value
    ) {
      return;
    }
    // console.log(obj)
    let allPointMap = JSON.parse(obj)?.Message;
    // 移动到目标Die
    const moveToPoint =
      allPointMap.moveToPoint?.[searchForm.value.EQP_ID] || {};
    const hasMoveLoc = moveToPoint.WAFER_ID === resultForm.value.WAFER_ID;
    const nextLoc = hasMoveLoc ? moveToPoint.X + "," + moveToPoint.Y : "";
    if (!!nextLoc) {
      const transferLoc = waferMapView.value.transformLoc(nextLoc);
      resultForm.value.DO_X = +transferLoc.split(",")[0];
      resultForm.value.DO_Y = +transferLoc.split(",")[1];
      waferMapView.value.highDie(nextLoc);
    }
    // 当前捡起来的die
    const pickUpPoint =
      allPointMap.pickUpPoint?.[searchForm.value.EQP_ID] || {};
    const hasloc = pickUpPoint.WAFER_ID === resultForm.value.WAFER_ID;
    const curLoc = hasloc ? pickUpPoint.X + "," + pickUpPoint.Y : "";
    // 捡起过的所有的die(不再每次都推送，只有点击【查询】按钮或机台作业下一张Wafer时推送)
    const diePointList =
      mergeChunks(allPointMap.diePointList?.[searchForm.value.EQP_ID]) || [];
    // 暂存获取到的捡起历史点
    let pickAllLocs = [];
    // 这次推送中需要处理的捡起来的die
    let pickCurLocs = [];
    // 拿到推送的历史点的集合取拿到的新数据，拿不到时取本地保存的点集合
    if (diePointList.length > 0) {
      const hasAllLoc = diePointList[0].WAFER_ID === resultForm.value.WAFER_ID;
      if (!hasAllLoc) {
        searchEvent(true);
        return;
      }
      // 每次拿到历史捡起点的集合，重置Die
      waferMapView.value.resetHighDies(pickDies.value);
      pickDies.value = [];
      // 捡起过的die和当前要捡的die的集合 当前要捡的die和要当前的移动的die几乎是同时产生  所以移动当前die的时候，需要同步处理当前捡起来的die
      pickAllLocs = [
        ...(hasAllLoc ? diePointList : []),
        { X: curLoc.split(",")[0], Y: curLoc.split(",")[1] },
      ].map((v) => `${v.X},${v.Y}`);
      pickCurLocs = pickAllLocs.filter((v) => !pickDies.value.includes(v));
      pickDies.value = pickAllLocs;
    } else {
      pickCurLocs.push(curLoc);
      pickDies.value = pickDies.value.concat([curLoc]);
    }
    // 置灰捡起来过的die
    pickCurLocs.length > 0 && waferMapView.value.highPickDie(pickCurLocs);
    // console.log(resultForm.value)
  });
});
// //执行方法
// signalRChannel.invokeMethod();

const getGoodNum = computed(() => {
  // "良品颗数" -- 随动态作业展示变化
  return (
    resultForm.value.GOOD_DIE_NUM &&
    Math.max(resultForm.value.GOOD_DIE_NUM - pickDies.value.length, 0)
  );
});

const mergeChunks = (chunks) => {
  return chunks?.reduce((prev, curr) => prev.concat(curr), []);
};

function initComboEqpModel() {
  searchForm.value.MODEL_ID = undefined;
  if (searchForm.value.EQP_TYPE) {
    eqpModelRef.value.initComboEqpModel(searchForm.value.EQP_TYPE);
  } else {
    eqpModelRef.value.eqpModelList = [];
  }
}

function modelIdChange() {
  searchForm.value.EQP_ID = undefined;
  eqpIdRef.value.initComboEqpId(
    searchForm.value.EQP_TYPE,
    searchForm.value.MODEL_ID
  );
}

const searchEvent = (isAutoSubmit) => {
  //此逻辑不能省略。否则不能及时拿到仅推送一次的历史点信息（前端赋值时，后端已推送完毕）
  if (!searchForm.value.EQP_ID) {
    CNotification.openWarning(t("tb_menu_cho_eqpid"));
    //重置查询条件
    searchForm.value = {};
    //左侧信息表单
    resultForm.value = {};
    //wafer图
    clearWafer();
    return;
  }
  // 每自动查询正在作业Wafer坐标一次，增加相应的查询次数（手动查询时，次数归零）
  autoSearch.value.count = isAutoSubmit ? ++autoSearch.value.count : 0;
  // 当自动查询次数超过限定次数时，不再发起请求，减轻服务器压力
  if (autoSearch.value.count === 0) {
    //记录次数归零的时间，排除(操作下一张wafer自动查询累计)的情况
    autoSearch.value.time = new Date();
    console.log("手动查询,重置自动查询累计信息！");
  } else if (autoSearch.value.count > 5) {
    // 向上取整到最接近的整数(如：22.253283333333332 分钟处理成23分钟)
    let minutes = (new Date() - autoSearch.value.time) / 60 / 1000;
    minutes = Math.ceil(minutes);

    if (minutes < 5) {
      console.log(`在${minutes}分钟内，自动查询次数超过5次,已超过限定次数！`);
      return;
    } else {
      autoSearch.value.count = 0;
      autoSearch.value.time = new Date();
      console.log(
        `在${minutes}分钟内，自动查询次数超过5次,重置自动查询累计信息！`
      );
    }
  } else {
    console.log(`自动查询第${autoSearch.value.count}次！`);
  }

  return new Promise((resolve) => {
    request({
      method: "get",
      url: GetWaferInProcessByEqpId,
      reqData: {
        facId: searchForm.value.FAC_ID ?? "",
        eqpType: searchForm.value.EQP_TYPE ?? "",
        modelId: searchForm.value.MODEL_ID ?? "",
        eqpId: searchForm.value.EQP_ID ?? "",
      },
    }).then((res) => {
      if (!res.data.IsOk) {
        CNotification.openWarning(res.data.Msg);
        //重置查询条件
        searchForm.value = {};
        //左侧信息表单
        resultForm.value = {};
        //wafer图
        clearWafer();
        return;
      }
      //计算好品编码及数量
      let waferGoodCodeArr = res.data.waferGoodCode.split(",") || [];

      // let binlist = res.data.Dict.BIN_LIST.split("")
      // let goodDieArr1 = binlist.filter(v=>waferGoodCodeArr.includes(v))
      // console.log(goodDieArr1)
      let goodDieArr = res.data.Dict.BIN_LIST.split("").filter((v) =>
        waferGoodCodeArr.includes(v)
      );

      resultForm.value = {
        WAFER_ID: res.data.Dict.WAFER_ID ?? "",
        CUST_ID: res.data.Dict.CUST_ID ?? "",
        LOT_ID: res.data.Dict.LOT_ID ?? "",
        GOOD_DIE_NUM: goodDieArr.length,
        ROWCT: res.data.Dict.ROWCT ?? "",
        COLCT: res.data.Dict.COLCT ?? "",
        FNLOC: res.data.Dict.FNLOC ?? "",
        ORLOC: res.data.Dict.ORLOC ?? "3", //为了便于作业人员查看，起始点默认左下
        DO_X: "",
        DO_Y: "",
      };
      waferData.value = {
        waferid: res.data.Dict.WAFER_ID,
        row: res.data.Dict.ROWCT,
        column: res.data.Dict.COLCT,
        nullBin: res.data.waferNullCode.split(","),
        goodBin: waferGoodCodeArr,
        sourceText: res.data.Dict.BIN_LIST,
      };
      pickDies.value = [];
    });
    resolve();
  });
};
const reload = () => {
  //重置查询条件
  searchForm.value = {};
  //左侧信息表单
  resultForm.value = {};
  //wafer图
  clearWafer();
};
//清空wafer图
const clearWafer = () => {
  waferData.value = {
    waferid: "",
    row: 0,
    column: 0,
    nullBin: ["."],
    goodBin: [],
    sourceText: "",
  };
  waferMapView.value.resetWafer();
};
// 确认参考点
const confirmDie = (isConfirm) => {
  if (!isConfirm) {
    // 在组件中调用 resetHighDies
    waferMapView.value.resetHighDies(highDies.value, pickDies.value);
    highDies.value = [];
    return;
  }
  const loc = waferMapView.value.transformLoc(
    resultForm.value.SAMPLE_X + "," + resultForm.value.SAMPLE_Y
  );
  highDies.value.push(loc);
  waferMapView.value.lightUpDie(loc);
};
onActivated(() => {
  if (resultForm.value.DO_X && resultForm.value.DO_Y) {
    searchEvent(false);
  }
  signalRChannel.startServiceMonitorListener(
    groupName.value,
    "AllWaferInProcessWithDiePoints"
  );
});
onDeactivated(() => {
  signalRChannel.stopServiceMonitorListener(
    groupName.value,
    "AllWaferInProcessWithDiePoints"
  );
});
onUnmounted(() => {
  signalRChannel.stopServiceMonitorListener(
    groupName.value,
    "AllWaferInProcessWithDiePoints"
  );
});
</script>

<template>
  <!-- wafer实时作业展示  -->
  <el-container>
    <el-header style="height: 10%">
      <vxe-form style="height: auto" ref="searchFormRef" :data="searchForm">
        <vxe-form-item :title="t('FactoryId')" field="FAC_ID">
          <template v-slot>
            <fac-id
              v-model="searchForm.FAC_ID"
              clearable
              :placeholder="t('please_choose')"
            >
            </fac-id>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_eqp_type_kind')" field="EQP_TYPE">
          <template v-slot>
            <eqp-type
              v-model="searchForm.EQP_TYPE"
              clearable
              :placeholder="t('please_choose')"
              @change="initComboEqpModel"
            >
            </eqp-type>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_addeqp_modelid')" field="MODEL_ID">
          <template v-slot>
            <eqp-model
              ref="eqpModelRef"
              v-model="searchForm.MODEL_ID"
              clearable
              :placeholder="t('please_choose')"
              @change="modelIdChange"
            >
            </eqp-model>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item_eqpId')" field="EQP_ID">
          <template v-slot>
            <eqp-id
              ref="eqpIdRef"
              v-model="searchForm.EQP_ID"
              clearable
              :placeholder="t('please_choose')"
            >
            </eqp-id>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template v-slot>
            <vxe-button
              status="primary"
              @click="
                ANGLE = null;
                searchEvent(false);
              "
              >{{ t("frm_item_query") }}</vxe-button
            >
            <vxe-button @click="reload">{{ t("f_rest") }}</vxe-button>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-container class="container">
      <el-aside class="eqp-wafer-side">
        <el-form :model="resultForm" label-width="100px" :data="resultForm">
          <el-form-item :label="t('tb_wafer_history_waferId')">
            <el-input v-model="resultForm.WAFER_ID" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('cust_id')">
            <el-input v-model="resultForm.CUST_ID" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('tb_wafer_history_lotId')">
            <el-input v-model="resultForm.LOT_ID" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('tb_wafer_history_prdCt')">
            <el-input v-model="getGoodNum" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('tb_wafer_rows')">
            <el-input v-model="resultForm.ROWCT" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('tb_wafer_colct')">
            <el-input v-model="resultForm.COLCT" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('tb_wafer_map_angle')">
            <el-input v-model="resultForm.FNLOC" disabled></el-input>
          </el-form-item>
          <el-form-item :label="t('start_point')">
            <el-select
              v-model="resultForm.ORLOC"
              :placeholder="t('please_choose')"
              disabled
            >
              <el-option
                v-for="item in orlocList"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item :label="t('reference_point_coordinate')">
            <el-row
              :gutter="12"
              type="flex"
              style="justify-content: space-between"
            >
              <el-col :span="12">
                <el-input v-model="resultForm.SAMPLE_X" placeholder="X">
                </el-input>
              </el-col>
              <el-col :span="12">
                <el-input v-model="resultForm.SAMPLE_Y" placeholder="Y">
                </el-input>
              </el-col>
            </el-row>
          </el-form-item>
          <el-form-item>
            <el-button
              type="primary"
              @click="confirmDie(true)"
              :disabled="
                !/^\d+$/.test(resultForm.SAMPLE_X) ||
                !/^\d+$/.test(resultForm.SAMPLE_Y)
              "
            >
              {{ t("login_button_confirm") }}
            </el-button>
            <el-button
              type="primary"
              @click="confirmDie(false)"
              :disabled="highDies.length === 0"
            >
              {{ t("tb_btn_cancel") }}
            </el-button>
          </el-form-item>
          <el-form-item :label="t('work_coordinate')">
            <el-row
              :gutter="12"
              type="flex"
              style="justify-content: space-between"
            >
              <el-col :span="12">
                <el-input v-model="resultForm.DO_X" disabled placeholder="X">
                </el-input>
              </el-col>
              <el-col :span="12">
                <el-input v-model="resultForm.DO_Y" disabled placeholder="Y">
                </el-input>
              </el-col>
            </el-row>
          </el-form-item>
          <el-form-item :label="t('btn_Rotate')">
            <el-select v-model="ANGLE" style="width: 118px; margin-right: 10px">
              <el-option
                v-for="(item, index) in angleList"
                :key="index"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </el-form-item>
        </el-form>
      </el-aside>
      <el-main style="padding: 20px">
        <CWafer
          ref="waferMapView"
          id="waferMapViewInProcess"
          :isCross="true"
          :isTrace="true"
          :isMove="true"
          :waferAngle="ANGLE"
          :waferMapData="waferData"
        >
        </CWafer>
      </el-main>
    </el-container>
  </el-container>
</template>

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
.eqp-wafer-side {
  width: 320px !important;
  padding: 15px 15px 0 0;
  // border-top: 1px solid;
  overflow: auto;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.container {
  overflow: hidden;
}
html {
  scroll-behavior: smooth;
}
</style>
