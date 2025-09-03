<script setup>
import { ref } from "vue";
import { components } from "@lcp/xwidgets";

const { CWafer } = { ...components };
import { Hooks, Utils } from "@lcp/xrenderer";
import CNotification from "@/widgets/__notification";
import {
  GetWaferMapTopTwo,
  GetWaferMapPointInfo,
  GetBinColorbyroule_id,
  GetAllBinColorInfo,
  SaveWAFERMAP,
} from "./api";

const { I18n } = Hooks;
const { request } = Utils;
const { t } = I18n.useTranslate();

const SearchFomrRef = ref(null);
const xTable = ref(null);
const waferMap1 = ref(null);
const waferMap2 = ref(null);
const waferMap3 = ref(null);
const colorList = ref([]); //颜色规则的List
const tableData = ref([]);
const mapPoints = ref([]); //点位的信息 原始的
const mapPoints_now = ref([]); //点位信息 可能会做更改
const OptRecord = ref([]); //操作记录
//搜索表单
const SearchFormData = ref({
  WAFER_ID: "Test003",
  CUST_ID: "LSN",
});
const ToolsFormData = ref({
  ROULE_ID: "", //颜色的规则
});
const PointEditForm = ref({
  //点位编辑的表单
  checked: "0", //默认选第0个
});
const PointEditList = ref([
  //编辑表单 点位信息的来源
]);
// 当前两个版本的数据
const WaferMapData1 = ref({
  waferid: "",
  VERSION: null,
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
  isShowLoacation: true, //显示坐标
  goodColor: null,
  badColor: null,
});
const WaferMapData2 = ref({
  waferid: "",
  VERSION: null,
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
  isShowLoacation: true, //显示坐标
  goodColor: null,
  badColor: null,
});
// 合并后的主数据
const WaferMapData_Main = ref({
  waferid: "",
  VERSION: null,
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
  isShowLoacation: true, //显示坐标
  goodColor: null,
  badColor: null,
});
// 规则
const SearchRules = ref({
  WAFER_ID: [{ required: true, message: t("waferid_must") }],
  CUST_ID: [{ required: true, message: t("custid_must") }],
});
// 状态控制
const PointEditFlg = ref(false);

//初始化下拉框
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

//获取主数据
const getData = () => {
  //1 获取最新版本的两个图
  request({
    method: "get",
    url: GetWaferMapTopTwo,
    reqData: {
      waferId: SearchFormData.value.WAFER_ID,
      custId: SearchFormData.value.CUST_ID,
    },
  }).then((res) => {
    //这里要判断 没有获取到数据的问题
    if (res.data.IsOk === false) {
      //没有获取到数据
      OptRecord.value = [];
      clerWafers();
      //MyFormData.value = {};
      tableData.value = [];
      CNotification.openWarning(t("tb_no_wafer")); //此wafer不存在,或不存在多个版本,无法合并
      waferMap1.value.resetWafer();
      waferMap2.value.resetWafer();
      waferMap3.value.resetWafer();
      return;
    }
    let VERSION = res.data.list[0].VERSION + "," + res.data.list[1].VERSION;
    //获取点位信息
    request({
      method: "get",
      url: GetWaferMapPointInfo,
      reqData: {
        waferId: SearchFormData.value.WAFER_ID,
        CUST_ID: SearchFormData.value.CUST_ID,
        VERSION: VERSION,
      },
    }).then((resultP) => {
      // let Points = resultP
      mapPoints.value = resultP.data.list;
      mapPoints_now.value = resultP.data.list;
    });
    tableData.value = res.data.list;
    console.log(res.data.list);
    //合并A和B
    WaferMapData1.value = {
      waferid: res.data.list[1].WAFER_ID,
      VERSION: res.data.list[1].VERSION,
      row: res.data.list[1].ROWCT,
      column: res.data.list[1].COLCT,
      sourceText: res.data.list[1].BIN_LIST,
      goodBin: res.data.waferGoodCode2.split(""),
      isShowLoacation: true, //显示坐标
      goodColor: null,
      badColor: null,
    };
    WaferMapData2.value = {
      waferid: res.data.list[0].WAFER_ID,
      VERSION: res.data.list[0].VERSION,
      row: res.data.list[0].ROWCT,
      column: res.data.list[0].COLCT,
      sourceText: res.data.list[0].BIN_LIST,
      goodBin: res.data.waferGoodCode1.split(""),
      isShowLoacation: true, //显示坐标
      goodColor: null,
      badColor: null,
    };
    OptRecord.value = [];
    WaferMapData_Main.value = {
      waferid: res.data.list[0].WAFER_ID,
      row: res.data.list[0].ROWCT,
      column: res.data.list[0].COLCT,
      sourceText: MergeWafer(WaferMapData1.value, WaferMapData2.value),
      goodBin: res.data.waferGoodCode1.split(""),
      isShowLoacation: true, //显示坐标
      goodColor: null,
      badColor: null,
    };
  });
};

// 主表格相关事件
const handleSearch = () => {
  getData();
};
//重置表单
const handleReset = () => {
  OptRecord.value = [];
  SearchFormData.value.WAFER_ID = "";
  SearchFormData.value.CUST_ID = "";
  ToolsFormData.value.ROULE_ID = ""; //颜色的规则
  handleChangeWaferMap();
  //清空表格
  tableData.value = [];
  clerWafers();
  SearchFomrRef.value.reset();
  waferMap1.value.resetWafer();
  waferMap2.value.resetWafer();
  waferMap3.value.resetWafer();
};

// map图相关事件 -- 提交颜色修改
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
          CNotification.openSuccess(t("btn_change_success"));
          WaferMapData1.value.badColor = item.COLOR;
          WaferMapData2.value.badColor = item.COLOR;
          WaferMapData_Main.value.badColor = item.COLOR;
        }
        if (
          item.BIN_KEY === "BIN2" &&
          item.ROULE_ID === ToolsFormData.value.ROULE_ID
        ) {
          CNotification.openSuccess(t("btn_change_success"));
          WaferMapData1.value.goodColor = item.COLOR;
          WaferMapData2.value.goodColor = item.COLOR;
          WaferMapData_Main.value.goodColor = item.COLOR;
        }
      });
    }
  });
};

//点位的点击事件
const dieclick = (data) => {
  const { dieX, dieY } = data.dieOriginPos;
  console.log(mapPoints.value);
  //找到要编辑的点的信息
  PointEditList.value = mapPoints.value.filter((item) => {
    if (item.X_COORD * 1 === dieX * 1 && item.Y_COORD * 1 === dieY * 1) {
      return true;
    } else {
      return false;
    }
  });
  console.log(PointEditList.value);
  //如果>=2说明该点需要选择
  if (PointEditList.value.length >= 2) {
    //找操作记录是否有该点
    const findIndex = OptRecord.value.find(
      (item) => item.X_COORD * 1 === dieX * 1 && item.Y_COORD * 1 === dieY * 1
    );
    if (findIndex !== undefined) {
      PointEditForm.value = { checked: "1" };
    } else {
      PointEditForm.value = { checked: "0" };
    }
    PointEditFlg.value = true;
  }
};

// 点位相关事件
const PointEditSubmit = () => {
  let checkVersionIndex = PointEditForm.value.checked * 1;
  const OptObj = PointEditList.value[checkVersionIndex];
  if (checkVersionIndex === 1) {
    OptRecord.value.push(OptObj);
  } else {
    OptRecord.value = OptRecord.value.filter(
      (item) =>
        item.X_COORD !== OptObj.X_COORD || item.Y_COORD !== OptObj.Y_COORD
    );
  }
  PointEditFlg.value = false;
  CNotification.openSuccess(t("tb_operation_success"));
};

//合并Wafer图 返回Wafer数据
const MergeWafer = () => {
  //做合并操作
  const DataLength = WaferMapData1.value.sourceText.length;
  const new_BIN_LIST = new Array(DataLength);
  const firstBin = WaferMapData1.value.goodBin;
  const secondBin = WaferMapData2.value.goodBin;
  for (let index = 0; index < DataLength; index++) {
    const firstCode = WaferMapData1.value.sourceText[index]; //第一个晶粒
    const secondCode = WaferMapData2.value.sourceText[index]; //第二个晶粒

    let newCode = "";
    //.的情况
    if (firstCode == "." && secondCode == ".") {
      newCode = ".";
    }
    //好品情况
    if (firstBin.includes(firstCode) && secondBin.includes(secondCode)) {
      newCode = secondCode;
    }
    //坏品情况
    if (!firstBin.includes(firstCode) && firstCode != ".") {
      newCode = firstCode;
    }
    if (!secondBin.includes(secondCode) && secondCode != ".") {
      newCode = secondCode;
    }
    new_BIN_LIST[index] = newCode;
  }
  let newWafer = new_BIN_LIST.join("");
  return newWafer;
};

const clerWafers = () => {
  WaferMapData1.value = {
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
    isShowLoacation: true, //显示坐标
    goodColor: null,
    badColor: null,
    VERSION: null,
  };
  WaferMapData2.value = {
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
    isShowLoacation: true, //显示坐标
    goodColor: null,
    badColor: null,
    VERSION: null,
  };
  WaferMapData_Main.value = {
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
    isShowLoacation: true, //显示坐标
    goodColor: null,
    badColor: null,
    VERSION: null,
  };
};
</script>

<template>
  <!-- WaferMap合并 -->
  <div>
    <div>
      <vxe-form
        ref="SearchFomrRef"
        title-width="100"
        title-align="right"
        title-colon
        :data="SearchFormData"
        @submit="handleSearch"
        :valid-config="{ autoPos: true }"
        :rules="SearchRules"
        class="vxeSearch"
      >
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_waferId')"
          field="WAFER_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.WAFER_ID"
            style="width: 100px; min-width: 100px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.CUST_ID"
            style="width: 100px; min-width: 100px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item field="ROULE_ID" :title="t('frm_item_rouleid')">
          <vxe-select
            v-model="ToolsFormData.ROULE_ID"
            transfer
            style="width: 120px; min-width: 120px"
          >
            <vxe-option :label="t('colorset_default')" value=""></vxe-option>
            <vxe-option
              v-for="item in colorList"
              :key="item.id"
              :label="item.label"
              :value="item.value"
            ></vxe-option>
          </vxe-select>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button type="submit" status="primary">{{
            t("frm_item_query")
          }}</vxe-button>
          <vxe-button @click="handleReset" status="primary">{{
            t("f_rest")
          }}</vxe-button>
          <vxe-button @click="handleChangeWaferMap" status="success">{{
            t("tg_cubmit_color")
          }}</vxe-button>
        </vxe-form-item>
      </vxe-form>
    </div>

    <div>
      <vxe-table
        border
        show-overflow
        auto-resize
        resizable
        highlight-current-row
        highlight-hover-row
        keep-source
        align="center"
        ref="xTable"
        :data="tableData"
      >
        <vxe-column type="checkbox" width="60"></vxe-column>
        <vxe-column
          field="VERSION"
          :title="t('tb_wafer_versions')"
          width="80"
        ></vxe-column>
        <vxe-column
          field="WAFER_ID"
          :title="t('tb_strip_trace_waferId')"
        ></vxe-column>
        <vxe-column field="EQP_ID" :title="t('tb_eqp_id')"></vxe-column>
        <vxe-column
          field="DEVICE_ID"
          :title="t('frm_item__devuceId')"
        ></vxe-column>
        <vxe-column
          field="LOT_ID"
          :title="t('tb_wafer_lotLinkWafer_lotId')"
        ></vxe-column>
        <vxe-column
          field="FNLOC"
          :title="t('frm_item_wafer_lotLinkWafer_fnLoc')"
        ></vxe-column>
        <vxe-column
          field="ROWCT"
          :title="t('tb_wafer_lotLinkWafer_rowCt')"
        ></vxe-column>
        <vxe-column
          field="COLCT"
          :title="t('tb_wafer_lotLinkWafer_colCt')"
        ></vxe-column>
        <vxe-column
          field="PRDCT"
          :title="t('tb_wafer_lotLinkWafer_prdCt')"
        ></vxe-column>
      </vxe-table>
    </div>
    <!-- 表格区域 -->
    <div style="flex: auto; overflow: hidden; height: 80%">
      <div style="display: flex; flex-direction: column; height: 100%">
        <div class="wafer-container">
          <div class="wafer-container-item">
            <div>{{ t("tb_version:") }}{{ WaferMapData2.VERSION }}</div>
            <CWafer
              id="waferMap1"
              ref="waferMap1"
              :waferMapData="WaferMapData2"
              :isEdit="false"
              :isTrace="true"
              :interactive="true"
              :isCross="false"
              :isShowRuler="false"
            />
          </div>
          <div class="wafer-container-item">
            <div>{{ t("tb_version") }}:{{ WaferMapData1.VERSION }}</div>
            <CWafer
              id="waferMap2"
              ref="waferMap2"
              :waferMapData="WaferMapData1"
              :isEdit="false"
              :isTrace="true"
              :interactive="true"
              :isCross="false"
              :isShowRuler="false"
            />
          </div>
        </div>
        <div class="wafer-container">
          <div class="wafer-container-item">
            <div>{{ t("tb_after_merger") }}:</div>
            <CWafer
              id="waferMap3"
              ref="waferMap3"
              :isEdit="false"
              :isCross="false"
              @dieclick="dieclick"
              :waferMapData="WaferMapData_Main"
              :isTrace="true"
              :interactive="true"
              :isShowRuler="false"
            />
          </div>
        </div>
      </div>
    </div>

    <vxe-modal
      v-model="PointEditFlg"
      :title="t('tb_point_editing')"
      width="550"
      height="300"
      resize
      position="center"
      destroy-on-close
    >
      <vxe-form
        title-align="right"
        title-width="100"
        :data="PointEditForm"
        ref="PointForm"
      >
        <vxe-form-item :span="24" v-if="PointEditList.length > 0">
          <label
            >坐标：({{ PointEditList[0].X_COORD }},{{
              PointEditList[0].Y_COORD
            }})</label
          >
        </vxe-form-item>
        <vxe-form-item
          :span="24"
          v-for="(item, index) in PointEditList"
          :key="index"
        >
          <label>{{ "版本" + item.VERSION + " :   " }}</label>
          <vxe-radio-group v-model="PointEditForm.checked">
            <vxe-radio :label="index + ''"
              >{{ t("WAFER_DEFECT_REASON_CODE") }} : {{ item.REASON_CODE }} ,
              {{ t("WAFER_DEFECT_REASON_DESC") }} :
              {{ item.REASON_DESC }}
            </vxe-radio>
          </vxe-radio-group>
        </vxe-form-item>
        <vxe-form-item :span="24">
          <vxe-button @click="PointEditSubmit">{{
            t("tb_confirm_changes")
          }}</vxe-button>
        </vxe-form-item>
      </vxe-form>
    </vxe-modal>
  </div>
</template>

<style scoped lang="scss">
.wafer-container {
  display: flex;
  flex: 1;
  margin: 20px 0;
  gap: 10px;
  overflow: hidden;
  .wafer-container-item {
    flex: 1;
    display: flex;
    overflow: hidden;
    flex-direction: column;
    > div:last-child {
      flex: 1;
    }
  }
}
.vxeSearch {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.vxeFormData {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
</style>
