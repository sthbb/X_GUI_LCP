<template>
  <!-- 时序图 -->
  <div class="dashboard-container">
    <!--ConfigUpdate-->
    <el-row :gutter="1" class="basic">
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            t("tb_menu_eqpfactory:")
          }}</el-link>
          <fac
            v-model="facId"
            clearable
            :placeholder="t('please_choose')"
            styleStr="width:150px"
            @change="initComboEqpModel"
          >
          </fac>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            t("tb_menu_eqpstation")
          }}</el-link>

          <el-select
            v-model="eqpType"
            @change="eqpTypeInit"
            clearable
            :placeholder="t('please_choose')"
          >
            <el-option
              v-for="(item, index) in eqpTypeList"
              :key="index"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            t("tb_menu_eqpmodel:")
          }}</el-link>

          <el-select
            v-model="modelId"
            @change="initModelWithRelated(modelId)"
            clearable
            :placeholder="t('please_choose')"
          >
            <el-option
              v-for="(item, index) in eqpModelList"
              :key="index"
              :label="item"
              :value="item"
            >
            </el-option>
          </el-select>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            t("tb_strip_trace_eqpId")
          }}</el-link>

          <el-select
            v-model="eqpId"
            clearable
            :placeholder="t('please_choose')"
          >
            <el-option
              v-for="(item, index) in eqpList"
              :key="index"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </div>
      </el-col>
    </el-row>
    <el-row :gutter="1" class="basic">
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px">{{
            t("tb_menu_Querydate1")
          }}</el-link>

          <el-date-picker
            style="width: 150px"
            v-model="beginTime"
            type="date"
            :placeholder="t('tg_choose_date')"
            :picker-options="pickerOptions"
          >
          </el-date-picker>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            t("tb_menu_querytype")
          }}</el-link>

          <el-select v-model="searchType" :placeholder="t('please_choose')">
            <el-option label="Day" value="Day">Day</el-option>
            <el-option label="Week" value="Week">Week</el-option>
            <el-option label="Month" value="Month">Month</el-option>
          </el-select>
        </div>
      </el-col>
      <el-col :span="6">
        <div
          class="grid-content"
          style="
            margin: 0 0px 0 10px;
            height: 36px;
            text-align: center;
            line-height: 36px;
            flex-direction: row;
            display: flex;
          "
        >
                             <!-- <el-link :underline="false" style="margin:0 10px 0 10px">{{t('tb_menu_Functiontype')}}</el-link> -->
          <!-- <template style="line-height: 40px; text-align: center"> -->
          <el-radio-group v-model="searchModes" @change="RadioChange">
            <el-radio label="0" style="line-height: 40px">OEE</el-radio>
            <el-radio label="1" style="line-height: 40px">MTBA</el-radio>
            <!--              <el-radio label="2" style="line-height: 40px">MTBF</el-radio>-->
          </el-radio-group>
          <!-- </template> -->
        </div>
      </el-col>
      <el-col :span="5" style="width: 110px">
        <div class="grid-content">
          <!--          <el-button type="primary" style="margin: 0  20px" v-on:click="getEqpDataInfo">{{$t('btn_strip_original_query')}}</el-button>-->
          <vxe-button
            status="success"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="getEqpDataInfo"
            >{{ t("btn_strip_dieTrace_query") }}</vxe-button
          >
        </div>
      </el-col>
      <el-col :span="5" style="width: 110px">
        <div class="grid-content">
          <!--          <el-button type="primary" style="margin: 0  20px" v-on:click="exportEqpDataInfo">{{$t('tb_menu_dataexport')}}</el-button>-->
          <vxe-button
            status="warning"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="exportEqpDataInfo"
            >{{ t("tb_menu_dataexport") }}
          </vxe-button>
        </div>
      </el-col>
    </el-row>
    <el-row>
      <el-container class="oee-cont-chart">
        <el-header>{{ title }}</el-header>
        <el-main>
          <VChart
            class="v-echart"
            :autoresize="true"
            :options="report"
            theme="light"
            style="height: 300px"
          />

          <vxe-table
            border
            stripe
            resizable
            keep-source
            ref="xTable"
            size="mini"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="tableData"
          >
            <vxe-table-column
              align="center"
              v-for="(item, pos) in run_header"
              v-bind:minWidth="pos == 0 ? '70px' : '60px'"
              :field="item"
              :title="item"
              :key="item"
            ></vxe-table-column>
          </vxe-table>

          <vxe-table
            ref="myTable"
            style="display: none"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="export_table"
          >
            <vxe-table-column
              align="center"
              field="EQP_ID"
              title="frm_item_eqpId"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="MODEL_ID"
              title="tb_addeqp_modelid"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EQP_TYPE"
              title="tb_eqp_type_kind"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="MES_STATE"
              title="tb_strip_sum_mesState"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="TOTAL_TIME"
              :title="tb_menu_Totaltimes"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="SUM_DATE"
              :title="tb_menu_date"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="SUM_HOUR"
              :title="tb_menu_Hours"
              :minWidth="200"
            ></vxe-table-column>
          </vxe-table>
        </el-main>
      </el-container>
    </el-row>
  </div>
</template>
  
<script setup>
import fac from "./select/facId/index.vue";
import VChart from "./echarts.vue";
import { ref, onMounted } from "vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import { request, Auth } from "@lcp/xrenderer/utils/index.js";
import { ElMessageBox } from "element-plus";
import CNotification from "@/widgets/__notification/index.js";
import {
  EptAlarmReport_FAC_ID,
  EptAlarmReport_EQP_TYPE,
  EptEqpOeeReport_STRAT_TIME,
} from "./global";
import {
  GetEqpId,
  GetEqpModelByTypeByFacId,
  GetAllEqpType,
  GetEqpModelByType,
  GetEqpRunTimePercentageInfo,
  GetEqpType,
  GetEqpIdByModel,
} from "./api";

const { t } = I18n.useTranslate();
let eqpTypeList = ref([]);
let eqpModelList = ref([]);
let eqpList = ref([]);
let showHeader = false;
let title = ref(t("tb_menu_productioneqp"));
let facId = ref(EptAlarmReport_FAC_ID); //'';
let allArea = ref([]);
let allDate = ref([]);
let allEqpType = ref([]);
let allModelId = ref([]);
let allEqpId = ref([]);
let allSearchType = ["Day", "Week", "Month"];
let allSearchMode = ["GLR", "MTBA", "MTBF"];
let searchType1 = ref("Day");
let searchType=ref("");
let searchModes1 = ref("0");
let searchModes=ref("")
let eqpType = ref(EptAlarmReport_EQP_TYPE); // '';
let modelId = ref("");
let eqpId = ref("");
let Start_Time = "";
let End_Time = "";
let icon = ref("");
let tableData = ref([]);
let export_table = ref([]);
let run_header = ref([
  "STATE",
  "09:00",
  "10:00",
  "11:00",
  "12:00",
  "13:00",
  "14:00",
  "15:00",
  "16:00",
  "17:00",
  "18:00",
  "19:00",
  "20:00",
  "21:00",
  "22:00",
  "23:00",
  "00:00",
  "01:00",
  "02:00",
  "03:00",
  "04:00",
  "05:00",
  "06:00",
  "07:00",
  "08:00",
]);
// run_header: ["STATE", "09:30", "10:30", "11:30", "12:30", "13:30", "14:30", "15:30", "16:30", "17:30",
//   "18:30", "19:30", "20:30", "21:30", "22:30", "23:30", "01:30", "02:30", "03:30", "094:30", "05:30", "06:30", "07:30", "08:30"],
let report = ref({
  tooltip: {
    trigger: "axis",
    axisPointer: {
      // 坐标轴指示器，坐标轴触发有效
      type: "line", // 默认为直线，可选为：'line' | 'shadow'
    },
  },
  color: ["#4D3B62", "#f97009", "#512C96", "#FF0000"],
  // backgroundColor: '',
  legend: {
    data: ["PROD", "GOAL", "MTBA", "MTBF"],
    show: true,
    selected: { MTBA: true, MTBF: true },
  },
  grid: {
    left: "0%",
    right: "0%",
    bottom: "3%",
    containLabel: true,
  },
  xAxis: [
    {
      type: "category",
      data: [],
      splitLine: {
        show: true,
        lineStyle: {
          color: "#B3C0D1",
          width: 1,
          type: "dashed",
        },
      },
    },
  ],
  yAxis: [
    {
      type: "value",
      max: 100,
      min: 0,
      minInterVal: 20,
      name: "%",
      splitLine: {
        show: true,
        lineStyle: {
          color: "#B3C0D1",
          width: 1,
          type: "dashed",
        },
      },
    },
    {
      type: "value",
      scale: true,
      name: "",
      // max: 10,
      min: 0,
      splitLine: {
        show: false,
      },
    },
  ],
  series: [
    {
      name: "PROD",
      type: "line",
      stack: "PROD",
      xAxisIndex: 0,
      yAxisIndex: 0,
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
    {
      name: "GOAL",
      type: "line",
      stack: "GOAL",
      xAxisIndex: 0,
      yAxisIndex: 0,
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
    {
      name: "MTBA",
      type: "line",
      stack: "MTBA",
      xAxisIndex: 0,
      yAxisIndex: 1,
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
    {
      name: "MTBF",
      type: "line",
      stack: "MTBF",
      xAxisIndex: 0,
      yAxisIndex: 1,
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
  ],
});
let self_vxeBtn = ref({
  height: "33px",
});
let pickerOptions = ref({
  disabledDate(time) {
    return time.getTime() > Date.now();
  },
});
let beginTime = ref(EptEqpOeeReport_STRAT_TIME); // new Date(),
let endTime = ref(new Date());
let date_range = "";
let xTable=ref([]);
let runDate = ref({
  CHART: {
    DATE_TYPE: "",
    INFO: [],
  },
  TABLE: [],
});
onMounted(() => {
  getEqpType();
  searchModes.value=searchModes1.value
  searchType.value=searchType1.value
});

const initComboEqpType = () => {
  request({
    method: "get",
    url: GetAllEqpType,
  }).then((res) => {
    eqpTypeList.value = res.data.map((item) => {
      return {
        id: item.ENUM_VAL,
        value: item.ENUM_VAL,
        label: item.ENUM_VAL,
      };
    });
  });
};
initComboEqpType();
const initComboEqpModel = () => {
  request({
    method: "get",
    url: GetEqpModelByTypeByFacId,
    reqData:{
      eqpType: eqpType.value,
      facId : facId.value
    }
  }).then((res) => {
    eqpModelList.value = res.data.list;
    modelId.value = "";
  });
};
const initComboEqpId = (modelId) => {
  request({
    method: "get",
    url: GetEqpId,
    reqData:{
      facId : facId.value ?? "",
      eqpType :eqpType.value ?? "",
      modelId:modelId,
    },
  }).then((res) => {
    eqpList.value = res.data.list.map((item) => {
      return { id: item, value: item, label: item };
    });
  });
};
const initModelWithRelated = (elem) => {
  let modelId = elem.value;
  initComboEqpId(modelId);
};
const getEqpDataInfo = () => {
  if (eqpType.value == "") {
    CNotification.openWarning(t('tb_menu_pe_eqptype1'));
    return;
  }
      return new Promise((resolve) => {
    report.value.series[0].data = [];
    report.value.series[1].data = [];
    report.value.series[2].data = [];
    report.value.series[3].data = [];
    report.value.legend.data = [];
    runDate.value = {};
    tableData.value = [];
    if (searchModes.value.indexOf("0") != -1) {
      report.value.legend.data.push("PROD");
      report.value.legend.data.push("GOAL");
    }
    if (searchModes.value.indexOf("1") != -1) {
      report.value.legend.data.push("MTBA");
    }

    if (eqpType.value != "WireBond") {
      if (searchModes.value.indexOf("2") != -1) {
        report.value.legend.data.push("MTBF");
      }
    }
    if (searchModes.value.indexOf("0") != -1) {
      // this.$ept.Report.GetEqpOeeInfo(facId.value, eqpType.value, modelId.value, this.chart_value.dataType, this.endTime.Format('yyyy-MM-dd')).then(res => {
      //
      //   runDate.value = res.data;
      //   this.updateRunByDay();
      //   this.updateRunTable();
      // })
      if(beginTime.value==null){
        CNotification.openWarning(t('tb_menu_pe_time')); 
        return;
      }
      let reqData = {
        facId: facId.value,
        eqpType: eqpType.value,
        modelId: modelId.value,
        eqpId: eqpId.value,
        dateTime: beginTime.value.toLocaleDateString().split("/").join("-"),
        dateType: searchType.value,
      };

      request({
        method: "get",
        url: GetEqpRunTimePercentageInfo,
        reqData,
      }).then((res) => {
        if (JSON.stringify(res.data) == "{}") {
          CNotification.openWarning(t('Not_Find_Data')); 
          return;
        }
          runDate.value = res.data;
          updateRunByDay();
          updateRunTable();
              });
    }
    if (
      searchModes.value.indexOf("1") != -1 ||
      searchModes.value.indexOf("2") != -1
    ) {
      if(beginTime.value==null){
        CNotification.openWarning(t('tb_menu_pe_time')); 
        return;
      }
      let reqData = {
        facId: facId.value,
        eqpType: eqpType.value,
        modelId: modelId.value,
        eqpId: eqpId.value,
        dateTime: beginTime.value.toLocaleDateString().split("/").join("-"),
        dateType: searchType.value,
      };

      request({
        method: "get",
        url: GetEqpRunTimePercentageInfo,
        reqData,
      }).then((res) => {
        runDate.value = res.data;
        if (JSON.stringify(res.data) == "{}") {
          CNotification.openWarning(t('Not_Find_Data')); 
          return;
        }
        updateRunByDay();
        updateRunTable();
        if (searchModes.value.indexOf("1") != -1) {
          report.value.legend.selected.MTBA = true;
        } else {
          report.value.legend.selected.MTBA = false;
        }
        if (searchModes.value.indexOf("2") != -1) {
          report.value.legend.selected.MTBF = true;
        } else {
          report.value.legend.selected.MTBF = false;
        }
      });
    }
  });
  };
const exportEqpDataInfo = () => {
  if (eqpType.value === "") {
    CNotification.openWarning(t('tb_menu_pe_eqptype1')); 
    return;
  }
    ElMessageBox.confirm(t("tb_menu_pe_excelfile"), "notice", {
    confirmButtonText: t("login_button_confirm"),
    cancelButtonText: t("btn_cancel"),
    type: "warning",
  })
    .then(() => {
      xTable.value.exportData({
        type: "csv",
        data: tableData.value,
      });
    })
    .catch(() => {});
  };
// const cmbEqpType_RowSelected = (key1, key2) => {};
// const cmbModelId_RowSelected = (key1, key2) => {};
const eqpTypeInit=()=>{
  initComboEqpModel(eqpType.value);
  initComboEqpId(modelId.value);
};
const updateRunByDay = () => {
  report.value.xAxis[0].data = [];
  for (
    let i = 0;
    runDate.value.CHART.length > 0 && i < runDate.value.CHART[0].INFO.length;
    i++
  ) {
    report.value.xAxis[0].data.push(runDate.value.CHART[0].INFO[i].DATE_TIME);
  }
  for (let i = 0; i < runDate.value.CHART.length; i++) {
    const state = runDate.value.CHART[i].DATE_TYPE;
    const info = runDate.value.CHART[i].INFO; //时间
    for (let z = 0; z < runDate.value.CHART[i].INFO.length; z++) {
      if (searchModes.value.indexOf("0") != -1) {
        if (state === "PROD") {
          report.value.series[0].data.push(info[z].BASE_DATA);
        } else if (state === "GOAL") {
          report.value.series[1].data.push(info[z].BASE_DATA);
        }
      } else if (searchModes.value.indexOf("1") != -1) {
        if (state === "MTBA") {
          report.value.series[2].data.push(info[z].BASE_DATA);
        }
      } else if (searchModes.value.indexOf("2") != -1) {
        if (state === "MTBF") {
          report.value.series[3].data.push(info[z].BASE_DATA);
        }
      }
    }
  }
};

const RadioChange=()=> {
console.log('radioradio',searchModes.value)
};
const updateRunTable = () => {
  run_header.value = [];
  run_header.value.push("STATE");
  run_header.value = run_header.value.concat(report.value.xAxis[0].data);
  tableData.value = tableData.value.concat(runDate.value.TABLE);
};
const getEqpType = () => {
  request({
    method: "get",
    url: GetEqpType,
  }).then((res) => {
    allEqpType.value = res.data.list;
    eqpType.value = "";
    modelId.value = "";
    eqpId.value = "";
  });
};
const getEqpModelByType = () => {
  let reqData = {
    eqp_type: eqpType.value,
  };

  request({
    method: "get",
    url: GetEqpModelByType,
    reqData,
  }).then((res) => {
    allModelId.value = res.data;
    modelId.value = "";
    eqpId.value = "";
  });
};
const getEqpIdByModel = () => {
  let reqData = {
    model_id: modelId.value,
  };
  request({
    method: "get",
    url: GetEqpIdByModel,
    reqData,
  }).then((res) => {
    allEqpId.value = res.data;
    eqpId.value = "";
  });
};
</script>
  
  <style lang="scss" scoped>
.dashboard {
  &-container {
    min-width: 1080px;
    /*border:2px solid #000;*/
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }
}

.oee-cont-chart {
  margin-top: 10px;
}

.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  line-height: 60px;
  font-size: 30px;
  block-size: auto;
}

.el-main {
  // background-color: #e9eef3;
  color: #333;
  text-align: center;
  line-height: 160px;
  padding: 0;
}

.el-row .el-col {
  margin-top: 10px;
  max-width: 268px;
}

.basic {
  min-width: 500px;
}

.el-select {
  width: 150px;
}

.el-select .el-input {
  .el-input {
    min-width: 150px;

    .el-input__inner {
      min-width: 130px;
    }
  }
}

.el-link {
  width: 75px;
}

.echarts {
  width: 100% !important;
}
.dashboard-container{
  background-color:var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.v-echart{
  background-color:var(--el-bg-color);
  color: var(--el-text-color-regular);
}
// ::v-deep .vxe-table .vxe-table--header-wrapper{
//   color:var(--theme-table-header-color);
// }
// ::v-deep .vxe-table--render-default.border--full .vxe-table--header-wrapper{
//   background-color:var(--theme-table-header-bg);
// }
// .vxe-table{
//   color: var(--el-text-color-regular);
//   background-color:var(--el-bg-color);
// }
// ::v-deep .vxe-table--render-default .vxe-table--body-wrapper{
//   background-color: var(--el-bg-color);
// }
// ::v-deep .vxe-table .vxe-body--column:not(.col--ellipsis), .vxe-table .vxe-footer--column:not(.col--ellipsis), .vxe-table .vxe-header--column:not(.col--ellipsis) {
//     padding:calc(var(--table-column-padding) * 1px) 0 !important;
// }
</style>
  