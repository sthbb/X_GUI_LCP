<script setup>
import { ref } from "vue";
import { components } from "@lcp/xwidgets";

const { CWafer } = { ...components };

import CNotification from "@/widgets/__notification";
import {
  GetWaferMapTopnew,
  GetBinColorbyroule_id,
  GetAllBinColorInfo,
} from "./api";
import { Hooks, Utils } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { request } = Utils;
const { t } = I18n.useTranslate();

let MapAppRotate = null;
const SearchFomrRef = ref(null);
const FormattedDateTime = ref(null);
const waferMap = ref();
const colorList = ref([]); //颜色规则的List
//Map图数据
const WaferMapData = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
  badColor: null,
  goodColor: null,
  borderWidth: null,
});
const MyFormData = ref({}); //展示数据
//搜索表单
const SearchFormData = ref({
  WAFER_ID: "WGRYN011ESE3",
  CUST_ID: "S0001",
});
const ToolsFormData = ref({
  Size: 6,
  hasGap: true,
  ROULE_ID: "", //颜色的规则
});
const RotateForm = ref({
  angle: 0,
});
const AngleList = ref([
  //组件限制传0，会不旋转
  { value: 0, label: "0" },
  { value: 90, label: "90" },
  { value: 180, label: "180" },
  { value: 270, label: "270" },
]);
const rotateAngle = ref(0);

const exportModalFlg = ref(false);

const SearchRules = ref({
  WAFER_ID: [{ required: true, message: t("waferid_must") }],
  CUST_ID: [{ required: true, message: t("custid_must") }],
});

const app = ref(null);
const textResult = ref(""); //显示wafermap的原始输出

// destroyed() {
//   if (MapAppRotate !== null) {
//     MapAppRotate.destroy({
//       children: true,
//       texture: true,
//       baseTexture: true,
//     });
//     MapAppRotate = null;
//   }
// },

const initList = () => {
  request({
    method: "get",
    url: GetAllBinColorInfo,
    reqData: {
      roule_id: "",
      bin_key: "",
    },
  }).then((res) => {
    console.log(res);
    colorList.value = res.data.records.map((item) => {
      return {
        id: item.ROULE_ID,
        value: item.ROULE_ID,
        label: item.ROULE_ID,
      };
    });
    console.log(colorList.value);
  });
};
initList();

const getData = () => {
  request({
    method: "get",
    url: GetWaferMapTopnew,
    reqData: {
      waferId: SearchFormData.value.WAFER_ID,
      custId: SearchFormData.value.CUST_ID,
    },
  }).then((res) => {
    if (res.data.list.length === 0) {
      WaferMapData.value = {
        BAD_BIN: [],
        GOOD_BIN: [],
        NULL_BIN: [],
        rightColor: 0x00cc00,
        faultColor: 0xff0000,
        defaultColor: 0xffffff,
        row: 0,
        column: 0,
        BIN_LIST: [],
      };
      MyFormData.value = {};
      CNotification.openWarning(t("tb_no_data"));
      waferMap.value.resetWafer();
      return;
    }
    WaferMapData.value = {
      waferid: res.data.list[0].WAFER_ID,
      row: res.data.list[0].ROWCT,
      column: res.data.list[0].COLCT,
      sourceText: res.data.list[0].BIN_LIST,
      goodBin: res.data.waferGoodCode.split(""),
      isShowLoacation: true, //显示坐标
      badColor: null,
      goodColor: null,
      borderWidth: 1,
    };
    ToolsFormData.value = {
      hasGap: true,
      ROULE_ID: "", //颜色的规则
    };
    //去掉过大的数据
    // delete res.list.BIN_LIST;
    MyFormData.value = res.data.list[0];
  });
};

const handleSearch = () => {
  getData();
};

const handleReset = () => {
  DestoryApp(MapAppRotate);
  MapAppRotate = null;
  MyFormData.value = [];
  (WaferMapData.value = {
    BAD_BIN: [],
    GOOD_BIN: [],
    NULL_BIN: [],
    rightColor: 0x00cc00,
    faultColor: 0xff0000,
    defaultColor: 0xffffff,
    row: 0,
    column: 0,
    BIN_LIST: [],
  }),
    (RotateForm.value = {
      angle: 0,
    });
  ToolsFormData.value = {
    Size: 6,
    hasGap: true,
    ROULE_ID: "", //颜色的规则
  };
  SearchFormData.value = {};
  handleChangeWaferMap();
  waferMap.value.resetWafer();
};

//切换map图的颜色
const handleChangeWaferMap = () => {
  request({
    method: "get",
    url: GetBinColorbyroule_id,
    reqData: {
      roule_id: ToolsFormData.value.ROULE_ID,
    },
  }).then((res) => {
    console.log(res);
    if (!res.data.IsOk) {
      CNotification.openWarning(t("color_error"));
      return;
    }
    const ALLcolorList = res.data.list;
    if (ToolsFormData.value.ROULE_ID != "") {
      ALLcolorList.forEach((item) => {
        if (
          item.BIN_KEY === "BIN1" &&
          item.ROULE_ID === ToolsFormData.value.ROULE_ID
        ) {
          WaferMapData.value.badColor = item.COLOR;
        }
        if (
          item.BIN_KEY === "BIN2" &&
          item.ROULE_ID === ToolsFormData.value.ROULE_ID
        ) {
          WaferMapData.value.goodColor = item.COLOR;
        }
      });
    }
  });
};

//处理Wafer图的转角度问题
const handleRotate = () => {
  rotateAngle.value = RotateForm.value.angle;
};

// 和子组件交互
const setApp = (target) => {
  MapAppRotate = target;
};
const getApp = () => {
  return MapAppRotate;
};
const DestoryApp = (target) => {
  if (target !== null) {
    target.destroy({ children: true, texture: true, baseTexture: true });
  }
};

// 处理导出的方法
//handleExportHide
const handleExportHide = () => {
  exportModalFlg.value = false;
};

//导出
const handleExport = () => {
  // 获取当前时间 ---- 打开预览图的时间
  console.log("=====++++", FormattedDateTime.value);
  var export_blob = new Blob([textResult.value]);
  var save_link = document.createElement("a");
  save_link.href = window.URL.createObjectURL(export_blob);
  save_link.download =
    MyFormData.value.WAFER_ID + "_" + FormattedDateTime.value + ".txt";
  var ev = document.createEvent("MouseEvents");
  ev.initMouseEvent(
    "click",
    true,
    false,
    window,
    0,
    0,
    0,
    0,
    0,
    false,
    false,
    false,
    false,
    0,
    null
  );
  save_link.dispatchEvent(ev);
  exportModalFlg.value = false;
};

const handleRotateDataOut = () => {
  // this.$refs.waferMap.exportWaferData();
  waferMap.value.exportWaferData();
};
//显示出导出当前的数据 并且预览
const handleRotateOutShow = (data) => {
  let { LOT_ID, CUST_ID, WAFER_ID, EQP_ID, PRDCT, DEVICE_ID } =
    MyFormData.value;
  console.log(data);

  // 获取当前时间并修改为 "yyyy-MM-dd hh:mm:ss" 格式  -----  Format()函数不可用
  // 获取当前时间
  let currentTime = new Date();
  // 获取年份
  let year = currentTime.getFullYear();
  // 获取月份（注意月份是从0开始计数的，所以需要加1）
  let month = currentTime.getMonth() + 1;
  // 获取日期
  let day = currentTime.getDate();
  // 获取小时
  let hours = currentTime.getHours();
  // 获取分钟
  let minutes = currentTime.getMinutes();
  // 获取秒数
  let seconds = currentTime.getSeconds();
  // // 获取毫秒数
  // let milliseconds = currentTime.getMilliseconds();
  // 格式化时间为 YYYY-MM-DD
  let formattedDate = `${year}-${month.toString().padStart(2, "0")}-${day
    .toString()
    .padStart(2, "0")}`;
  // 格式化时间为 HH:MM:SS
  let formattedTime = `${hours.toString().padStart(2, "0")}:${minutes
    .toString()
    .padStart(2, "0")}:${seconds.toString().padStart(2, "0")}`;
  // 格式化时间为 YYYY-MM-DD HH:MM:SS
  let formattedDateTime = `${formattedDate} ${formattedTime}`;
  // 给导出的文件命名用
  FormattedDateTime.value = formattedDateTime;

  textResult.value = `TIME:${formattedDateTime}
WAFER_ID:${WAFER_ID ?? ""}
CUST_ID:${CUST_ID ?? ""}
EQP_ID:${EQP_ID ?? ""}
LOT_ID:${LOT_ID ?? ""}
DEVICE_ID:${DEVICE_ID ?? ""}
COLCT:${data.column ?? 0} 
ROWCT:${data.row ?? 0}
FNLOC:${data.fnloc ?? 0}
PRDCT:${PRDCT ?? 0}
GoodBinCode:${WaferMapData.value.goodBin ?? ["1"]}

${data.BIN_LIST}`;

  exportModalFlg.value = true;
};

//将图的数据包装成导出的数据 加换行
const getExportMapData = (BIN_LIST, Row, Col) => {
  //在每行的结尾加入\r\n
  let newBIN_LIST = "";
  for (let i = 0; i < Row * Col; i++) {
    newBIN_LIST += BIN_LIST[i];
    if ((i + 1) % Col === 0) {
      newBIN_LIST += "\n";
    }
  }
  return newBIN_LIST;
};
</script>

<template>
  <!-- WaferMap旋转  -->
  <div class="wafer-rotate">
    <div>
      <!-- 查询表单 -->
      <vxe-form
        ref="SearchFomrRef"
        title-width="auto"
        title-align="left"
        :data="SearchFormData"
        :rules="SearchRules"
        @submit="handleSearch"
        class="vxeSearch"
        style="height: auto"
      >
        <vxe-form-item
          :title="t('tb_strip_trace_waferId')"
          field="WAFER_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.WAFER_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.CUST_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button type="submit" status="primary">{{
            t("btn_enum_query")
          }}</vxe-button>
          <vxe-button @click="handleReset" status="primary">{{
            t("f_rest")
          }}</vxe-button>
        </vxe-form-item>
      </vxe-form>
    </div>

    <div>
      <vxe-form :data="MyFormData" :custom-layout="true" class="vxeFormData">
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_waferId')"
          field="WAFER_ID"
        >
          <vxe-input
            disabled
            v-model="MyFormData.WAFER_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
        >
          <vxe-input
            disabled
            v-model="MyFormData.CUST_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item_eqpId')" field="EQP_ID">
          <vxe-input
            disabled
            v-model="MyFormData.EQP_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item_strip_generate_rows')" field="ROWCT">
          <vxe-input
            disabled
            v-model="MyFormData.ROWCT"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_strip_generate_columns')"
          field="COLCT"
        >
          <vxe-input
            disabled
            v-model="MyFormData.COLCT"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_recipe_download_lotId')"
          field="LOT_ID"
        >
          <vxe-input
            disabled
            v-model="MyFormData.LOT_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item__devuceId')" field="DEVICE_ID">
          <vxe-input
            disabled
            v-model="MyFormData.DEVICE_ID"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_fnLoc')"
          field="FNLOC"
        >
          <vxe-input
            disabled
            v-model="MyFormData.FNLOC"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_wafer_lotLinkWafer_prdCt')" field="PRDCT">
          <vxe-input
            disabled
            v-model="MyFormData.PRDCT"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_eventTime')"
          field="EVENT_TIME"
        >
          <vxe-input
            disabled
            v-model="MyFormData.EVENT_TIME"
            style="width: 150px"
          ></vxe-input>
        </vxe-form-item>
      </vxe-form>
    </div>

    <div>
      <el-row v-if="WaferMapData.sourceText != ''">
        <div style="width: 100%">
          <vxe-form
            title-align="left"
            title-width="auto"
            title-colon
            :data="RotateForm"
            class="vxeRotateForm"
          >
            <vxe-form-item field="ROULE_ID" :title="t('frm_item_rouleid')">
              <vxe-select
                v-model="ToolsFormData.ROULE_ID"
                style="width: 120px; min-width: 120px; margin-right: 10px"
                size="middle"
              >
                <vxe-option label="默认" value=""></vxe-option>
                <vxe-option
                  v-for="item in colorList"
                  :key="item.id"
                  :label="item.label"
                  :value="item.value"
                ></vxe-option>
              </vxe-select>
              <vxe-button
                type="button"
                status="success"
                @click="handleChangeWaferMap"
                >{{ t("tg_cubmit_color") }}</vxe-button
              >
            </vxe-form-item>
            <vxe-form-item>
              <vxe-select v-model="RotateForm.angle">
                <vxe-option
                  v-for="(item, index) in AngleList"
                  :key="index"
                  :label="item.label"
                  :value="item.value"
                >
                </vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-button @click="handleRotate" status="primary">{{
                t("btn_Rotate")
              }}</vxe-button>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-button @click="handleRotateDataOut" status="success">{{
                t("btn_export")
              }}</vxe-button>
            </vxe-form-item>
          </vxe-form>
        </div>
      </el-row>
    </div>

    <div>
      <CWafer
        :isCross="true"
        ref="waferMap"
        id="waferMap"
        :waferMapData="WaferMapData"
        :isTrace="true"
        :interactive="true"
        :waferAngle="rotateAngle"
        :isShowLocation="true"
        @handleRotateOutShow="handleRotateOutShow"
      />
    </div>

    <vxe-modal
      :title="t('tb_wafer_export')"
      show-zoom
      width="60%"
      height="90%"
      resize
      position="center"
      :fullscreen="false"
      :destroy-on-close="true"
      v-model="exportModalFlg"
    >
      <div>
        <div style="display: flex; justify-content: flex-end; padding: 20px 0">
          <vxe-button @click="handleExportHide">{{
            t("tb_close_window")
          }}</vxe-button>
          <vxe-button @click="handleExport">{{
            t("tb_data_download")
          }}</vxe-button>
        </div>
        <div>
          <vxe-textarea v-model="textResult" rows="50"></vxe-textarea>
        </div>
      </div>
    </vxe-modal>
  </div>
</template>

<style scoped>
.wafer-rotate {
  padding: 10px;
  background: #fff;
}
.vxeSearch {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.vxeFormData {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.vxeRotateForm {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
</style>
