<script setup>
import fac from "./select/facID/index.vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import VChart from "./echarts.vue";
import { ref, onMounted } from "vue";
import CNotification from "@/widgets/__notification/index.js";

import {
  GetEqpType,
  GetEqpModelByTypeByFacId,
  GetEqpOeeInfo,
  GetEqpTypeByFacId,
} from "./api";
import {
  EptEqpOeeReport_STRAT_TIME,
  EptAlarmReport_FAC_ID,
  EptAlarmReport_EQP_TYPE,
} from "./global";

const { I18n } = Hooks;
const { request, Auth } = Utils;

const emits = defineEmits(["pick"]);
const { t } = I18n.useTranslate();
let eqp_hist = ref([]);
let OeeWindowSize = ref(0);
// facId:this.facId,
let xTable = ref([]);
let facId = ref(EptAlarmReport_FAC_ID); //'',
let resize_table = false;
let allFacId = ref([]);
let allEqpType = ref([]);
let allModelId = ref([]);
let allEqpId = ref([]);
let eqpType = ref(EptAlarmReport_EQP_TYPE); // '',
// eqpType:'',
let modelId = ref("");
let eqpId = ref("");
let oee_table = ref([]);
let oee_header = ref([]);
let elDateType = ref("date");
let chart_value = ref({
  dataType: 1,
  dataMode: 1,
  report_size: 24,
  report_week_show: false,
  report_month_show: false,
  report_day_show: false,
  chart_xAxis_day: [
    "2020-01-01",
    "2020-01-02",
    "2020-01-03",
    "2020-01-04",
    "2020-01-05",
    "2020-01-06",
    "2020-01-07",
  ],
});
let report_day_data = ref({
  tooltip: {
    trigger: "axis",
    axisPointer: {
      // 坐标轴指示器，坐标轴触发有效
      type: "line", // 默认为直线，可选为：'line' | 'shadow'
    },
  },
  color: [
    "#B65708",
    "#276A7C",
    "#4D3B62",
    "#EF310B",
    "#006400",
    "#F97009",
    "#F4CCCC",
  ],

  backgroundColor: "transparent",
  legend: {
    data: ["IDLE", "SETUP", "DOWNSETUP", "DOWNALARM", "OEE", "GOAL", "MTBA"],
    show: true,
    itemWidth: 20,
    itemHeight: 10,
    textStyle: {
      fontSize: 12,
    },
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
  series: [
    {
      name: "IDLE",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "SETUP",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWNSETUP",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWNALARM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "OEE",
      type: "line",
      stack: "OEE",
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
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
  ],
});
let report_week_data = ref({
  tooltip: {
    trigger: "axis",
    axisPointer: {
      // 坐标轴指示器，坐标轴触发有效
      type: "line", // 默认为直线，可选为：'line' | 'shadow'
    },
  },
  color: [
    "#B65708",
    "#276A7C",
    "#4D3B62",
    "#f98c37",
    "#6FBDD1",
    "#FFFFFF",
    "#990000",
    "#006400",
    "#4D3B62",
    "#f97009",
  ],
  backgroundColor: "transparent",
  legend: {
    data: ["IDLE", "SETUP", "DOWNSETUP", "DOWNALARM", "COEE", "OEE", "GOAL"],
    show: true,
    itemWidth: 20,
    itemHeight: 10,
    textStyle: {
      fontSize: 12,
    },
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
  series: [
    {
      name: "IDLE",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWNSETUP",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "SETUP",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "PM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "EM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWN",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWNALARM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "COEE",
      type: "line",
      stack: "COEE",
      label: {
        show: true,
        position: "bottom",
      },
      data: [],
    },
    {
      name: "OEE",
      type: "line",
      stack: "OEE",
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
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
  ],
});
let report_month_data = ref({
  tooltip: {
    trigger: "axis",
    axisPointer: {
      // 坐标轴指示器，坐标轴触发有效
      type: "line", // 默认为直线，可选为：'line' | 'shadow'
    },
  },
  color: [
    "#B65708",
    "#276A7C",
    "#4D3B62",
    "#f98c37",
    "#6FBDD1",
    "#FFFFFF",
    "#990000",
    "#006400",
    "#4D3B62",
    "#f97009",
  ],
  backgroundColor: "transparent",
  legend: {
    data: ["IDLE", "SETUP", "DOWNSETUP", "DOWNALARM", "COEE", "OEE", "GOAL"],
    show: true,
    itemWidth: 20,
    itemHeight: 10,
    textStyle: {
      fontSize: 12,
    },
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
  series: [
    {
      name: "IDLE",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWNSETUP",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "SETUP",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "PM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "EM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWN",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "DOWNALARM",
      type: "bar",
      stack: "state",
      barWidth: 35,
      label: {
        show: false,
        position: "top",
      },
      data: [],
    },
    {
      name: "COEE",
      type: "line",
      stack: "COEE",
      label: {
        show: true,
        position: "bottom",
      },
      data: [],
    },
    {
      name: "OEE",
      type: "line",
      stack: "OEE",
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
      label: {
        show: true,
        position: "top",
      },
      data: [],
    },
  ],
});
let pickerOptions = ref({
  disabledDate(time) {
    return time.getTime() > Date.now();
  },
  shortcuts: [
    {
      text: t("tb_menu_today"),
      onClick(picker) {
        emits("pick", picker, new Date());
      },
    },
    {
      text: t("tb_menu_yesterday"),
      onClick(picker) {
        const date = new Date();
        date.setTime(date.getTime() - 3600 * 1000 * 24);
        emits("pick", picker, new Date());
        // picker.emits("pick", date);
      },
    },
    {
      text: t("tb_menu_Aweekago"),
      onClick(picker) {
        const date = new Date();
        date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
        emits("pick", picker, new Date());
        // picker.emits("pick", date);
      },
    },
  ],
});
let endTime = ref(EptEqpOeeReport_STRAT_TIME); //new Date(),
let oeeDate = ref({
  DAY: {
    DATE_TYPE: "",
    INFO: [
      {
        DATA_TYPE: "",
        DATE_TIME: "",
        BASE_DATA: 0,
      },
    ],
  },
  WEEK: {
    DATE_TYPE: "",
    INFO: [
      {
        DATA_TYPE: "",
        DATE_TIME: "",
        BASE_DATA: 0,
      },
    ],
  },
  MONTH: {
    DATE_TYPE: "",
    INFO: [
      {
        DATA_TYPE: "",
        DATE_TIME: "",
        BASE_DATA: 0,
      },
    ],
  },
  TABLE: [],
});
let self_vxeBtn = ref({
  height: "33px",
});

onMounted(() => {
  OeeWindowSize = window.onresize;
  getEqpType();
});

const GetEqpOeeInfo1 = () => {
  if (eqpType.value == "") {
    CNotification.openWarning(t("tb_menu_pe_eqptype1"));
    return;
  }
  if (endTime.value == null) {
    CNotification.openWarning(t("tb_menu_pe_time"));
    return;
  }
  clearOee();
  if (chart_value.value.dataMode == 1) {
    let reqData = {
      facId: facId.value,
      eqpType: eqpType.value,
      modelId: modelId.value,
      dataType: chart_value.value.dataType,
      endTime: endTime.value.toLocaleDateString().split("/").join("-"),
    };

    request({
      method: "get",
      url: GetEqpOeeInfo,
      reqData,
    }).then((res) => {
      oeeDate.value = {};
      oeeDate.value = res.data;
      let list = null;
      switch (chart_value.value.dataType) {
        case 3:
          list = oeeDate.value.MONTH;
          break;
        case 2:
          list = oeeDate.value.WEEK;
          break;
        case 1:
          list = oeeDate.value.DAY;
          break;
      }
      if (list) {
        updateOeeChart(list);
        updateOeeTable();
        recalculate();
        return;
      }
      oee_table.value = [];
      CNotification.openWarning(t("Not_Find_Data"));
    });
  }
};
const recalculate = () => {
  xTable.value.refreshScroll();
  xTable.value.recalculate();
  resize_table = !resize_table;
};
const clearOee = () => {
  for (let i = 0; i < report_day_data.value.series.length; i++) {
    report_day_data.value.series[i].data = [];
  }
};
const updateOeeChart = (list) => {
  report_day_data.value.xAxis[0].data = [];
  for (let i = 0; list.length > 0 && i < list[0].INFO.length; i++) {
    report_day_data.value.xAxis[0].data.push(list[0].INFO[i].DATE_TIME);
  }
  for (let i = 0; i < list.length; i++) {
    const state = list[i].DATE_TYPE;
    const info = list[i].INFO; //时间
    for (let z = 0; z < list[i].INFO.length; z++) {
      for (let j = 0; j < report_day_data.value.series.length; j++) {
        if (
          report_day_data.value.series[j].name == state ||
          (report_day_data.value.series[j].name === "OEE" && state === "PROD")
        ) {
          report_day_data.value.series[j].data.push(info[z].BASE_DATA);
        }
      }
    }
  }
};
const updateOeeTable = () => {
  oee_header.value = [];
  oee_header.value.push("STATE");
  switch (chart_value.value.dataType) {
    case 3:
      oee_header.value = oee_header.value.concat(
        report_day_data.value.xAxis[0].data
      );
      break;
    case 2:
      oee_header.value = oee_header.value.concat(
        report_day_data.value.xAxis[0].data
      );
      break;
    case 1:
      oee_header.value = oee_header.value.concat(
        report_day_data.value.xAxis[0].data
      );
      break;
  }
  oee_table.value = oeeDate.value.TABLE;
};
const exportData = () => {
  xTable.value.exportData({
    type: "csv",
    data: oee_table.value,
  });
};
const getEqpType = () => {
  request({
    method: "get",
    url: GetEqpType,
  }).then((res) => {
    allEqpType.value.push([]);
    allEqpType.value = res.data.list;
  });
};
//查询OEE
const GetUtilizationChartByEqpTime = () => {
  GetEqpOeeInfo1();
  switch (chart_value.value.dataType) {
    case 3:
      chart_value.value.report_size = 8;
      report_day_data.value.legend.itemHeight =
        report_week_data.value.legend.itemHeight =
        report_month_data.value.legend.itemHeight =
          8;
      report_day_data.value.legend.itemWidth =
        report_week_data.value.legend.itemWidth =
        report_month_data.value.legend.itemWidth =
          15;
      report_day_data.value.legend.textStyle.fontSize =
        report_week_data.value.legend.textStyle.fontSize =
        report_month_data.value.legend.textStyle.fontSize =
          10;
      break;
    case 2:
      chart_value.value.report_size = 12;
      report_day_data.value.legend.itemHeight =
        report_week_data.value.legend.itemHeight =
        report_month_data.value.legend.itemHeight =
          10;
      report_day_data.value.legend.itemWidth =
        report_week_data.value.legend.itemWidth =
        report_month_data.value.legend.itemWidth =
          20;
      report_day_data.value.legend.textStyle.fontSize =
        report_week_data.value.legend.textStyle.fontSize =
        report_month_data.value.legend.textStyle.fontSize =
          12;
      break;
    case 1:
      chart_value.value.report_size = 24;
      report_day_data.value.legend.itemHeight =
        report_week_data.value.legend.itemHeight =
        report_month_data.value.legend.itemHeight =
          10;
      report_day_data.value.legend.itemWidth =
        report_week_data.value.legend.itemWidth =
        report_month_data.value.legend.itemWidth =
          20;
      report_day_data.value.legend.textStyle.fontSize =
        report_week_data.value.legend.textStyle.fontSize =
        report_month_data.value.legend.textStyle.fontSize =
          12;
      break;
  }
};
const elDataTypeChange = () => {
  switch (chart_value.value.dataType) {
    case 3:
    case 2:
      elDateType.value = "month";
      break;
    case 1:
      elDateType.value = "date";
      break;
  }
};
const initComboEqpType = () => {
  let reqData = { facId: facId.value };
  request({
    method: "get",
    url: GetEqpTypeByFacId,
    reqData,
  }).then((res) => {
    // this.$utils.toArray(res).forEach(item =>{
    //   this.allEqpType = res;
    // });
    allEqpType.value = res.data.list;
    // if(this.allEqpType && this.allEqpType.length>0){
    //   this.allEqpType = this.allEqpType.reverse();
    // }
  });
};
const initComboEqpModel = () => {
  let reqData = { facId: facId.value, eqpType: eqpType.value };
  request({
    method: "get",
    url: GetEqpModelByTypeByFacId,
    reqData,
  }).then((res) => {
    allModelId.value = res.data.list;
    modelId.value = "";
  });
};
</script>

<template>
  <!-- OEE报表 -->
  <div class="oee-container">
    <div class="oee-cont-search">
      <el-row :gutter="10">
        <el-col :span="24">
          <div class="grid-content">
            <div
              style="display: inline-block; width: 300px; margin-bottom: 10px"
            >
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                t("tb_menu_eqpfactory:")
              }}</el-link>

              <fac
                v-model="facId"
                clearable
                @change="initComboEqpType"
                :placeholder="t('please_choose')"
              >
              </fac>
            </div>
            <div
              style="display: inline-block; width: 300px; margin-bottom: 10px"
            >
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                t("tb_menu_eqpstation")
              }}</el-link>

              <el-select
                v-model="eqpType"
                clearable
                @change="initComboEqpModel"
                :placeholder="t('please_choose')"
              >
                <el-option
                  v-for="(item, index) in allEqpType"
                  :key="index"
                  :label="item"
                  :value="item"
                >
                </el-option>
              </el-select>
            </div>
            <div
              style="display: inline-block; width: 300px; margin-bottom: 10px"
            >
              <el-link :underline="false" style="margin: 0 10px">{{
                t("tb_menu_eqpmodel:")
              }}</el-link>

              <el-select
                v-model="modelId"
                clearable
                :placeholder="t('please_choose')"
              >
                <el-option
                  v-for="item in allModelId"
                  :key="item"
                  :label="item"
                  :value="item"
                >
                </el-option>
              </el-select>
            </div>
            <div
              style="display: inline-block; width: 290px; margin-bottom: 10px"
            >
              <el-link :underline="false" style="margin: 0 10px">{{
                t("tb_menu_Querydate1")
              }}</el-link>
              <el-date-picker
                v-model="endTime"
                align="right"
                :type="elDateType"
                :placeholder="t('tg_choose_date')"
                :picker-options="pickerOptions"
                style="width: 180px"
              >
              </el-date-picker>
            </div>

            <div
              style="display: inline-block; width: 290px; margin-bottom: 10px"
            >
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                t("tb_menu_Datetype")
              }}</el-link>

              <el-radio-group
                v-model="chart_value.dataType"
                @change="elDataTypeChange"
                style="margin: 0 0px"
              >
                <el-radio :label="1" size="small">{{
                  t("tb_menu_day")
                }}</el-radio>
                <el-radio :label="2" size="small">{{
                  t("tb_menu_week")
                }}</el-radio>
                <el-radio :label="3" size="small">{{
                  t("tb_menu_month")
                }}</el-radio>
              </el-radio-group>
            </div>
            <div
              style="display: inline-block; width: 400px; margin-bottom: 10px"
            >
              <vxe-button
                status="success"
                size="small"
                :style="self_vxeBtn"
                style="margin-left: 10px"
                @click="GetUtilizationChartByEqpTime"
                >{{ t("btn_strip_original_query") }}</vxe-button
              >
              <vxe-button
                status="warning"
                size="small"
                :style="self_vxeBtn"
                style="margin-left: 10px"
                @click="exportData"
                >{{ t("tb_menu_dataexport") }}
              </vxe-button>
            </div>
          </div>
        </el-col>
      </el-row>
      <el-row :gutter="10">
        <el-col :span="24"> </el-col>
      </el-row>
    </div>
    <div>
      <el-row :gutter="10">
        <el-col
          :span="chart_value.report_size"
          v-show="chart_value.report_month_show"
        >
          <VChart
            class="echarts"
            :autoresize="true"
            :options="report_month_data"
            style="padding: 0; height: 300px !important"
          />
        </el-col>
        <el-col
          :span="chart_value.report_size"
          v-show="chart_value.report_week_show"
        >
          <VChart
            class="echarts"
            :autoresize="true"
            :options="report_week_data"
            style="height: 300px !important"
          />
        </el-col>
        <el-col :span="chart_value.report_size">
          <VChart
            class="echarts"
            :autoresize="true"
            :options="report_day_data"
            id="main"
            style="height: 300px !important"
          />
        </el-col>
      </el-row>
    </div>
    <div>
      <vxe-table
        border
        stripe
        resizable
        keep-source
        :sync-resize="resize_table"
        ref="xTable"
        :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }"
        :data="oee_table"
      >
        <vxe-table-column
          align="center"
          v-for="(item, pos) in oee_header"
          :key="pos"
          :minWidth="pos == 0 ? '100px' : '80px'"
          v-bind:field="item"
          v-bind:title="item"
        ></vxe-table-column>
      </vxe-table>
    </div>
    <el-col :span="24" style="border-radius: 4px"> </el-col>
    <!--ConfigUpdate-->
    <el-row style="margin-bottom: 30px" :gutter="20"> </el-row>
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table
        ref="tGrid"
        style="display: none"
        :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }"
        :data="eqp_hist"
      >
        <vxe-table-column
          field="EQP_ID"
          minWidth="200px"
          align="center"
          :title="t('frm_item_eqpId')"
        ></vxe-table-column>
        <vxe-table-column
          field="MODEL_ID"
          minWidth="200px"
          align="center"
          :title="t('tb_addeqp_modelid')"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_TYPE"
          minWidth="500px"
          align="left"
          :title="t('b_eqp_type_kind')"
        ></vxe-table-column>
        <vxe-table-column
          field="MES_STATE"
          minWidth="500px"
          align="left"
          :title="t('tb_eqp_state')"
        ></vxe-table-column>
        <vxe-table-column
          field="SHIFT_ITEM"
          minWidth="500px"
          align="left"
          :title="t('tb_menu_Shift')"
        ></vxe-table-column>
        <vxe-table-column
          field="SUM_HOUR"
          minWidth="500px"
          align="left"
          :title="t('tb_menu_Totaltime')"
        ></vxe-table-column>
        <vxe-table-column
          field="SUM_START_TIME"
          minWidth="500px"
          align="left"
          :title="t('frm_item_strip_original_startTime')"
        ></vxe-table-column>
        <vxe-table-column
          field="SUM_END_TIME"
          minWidth="500px"
          align="left"
          :title="t('frm_item_strip_original_endTime')"
        ></vxe-table-column>
        <vxe-table-column
          field="SUM_COUNT"
          minWidth="500px"
          align="left"
          :title="t('tb_menu_Calculationtimes')"
        ></vxe-table-column>
        <vxe-table-column
          field="SUM_TIME"
          minWidth="200px"
          align="center"
          :title="t('tb_menu_Calculationdate')"
        ></vxe-table-column> </vxe-table
      ><!--用于导出数据用，不参与页面显示-->
    </el-col>
  </div>
</template>

<style lang="scss" scoped>
.oee {
  &-container {
    /*margin: 30px;*/
    min-width: 1080px;
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }

  /*&-cont-search{*/
  /*    height: 80px;*/
  /*}*/
  &-cont-chart {
    margin: 10px 0;
    min-height: 100%;
  }

  &-cont-table {
    height: 100%;
  }
}

grid-content,
el-radio-group {
  line-height: 40px;
  height: 40px;
}

.el-date-editor {
  height: 36px !important;
}

.block {
  display: inline;
  float: left;
}

.echarts {
  width: 100% !important;
  min-height: 200px !important;
}

/*.el-date-editor{*/
/*    width: 180px;*/
/*}*/
.el-row {
  width: 100%;

  &:last-child {
    margin-bottom: 0;
  }
}

.el-col {
  border-radius: 4px;
}

.grid-content {
  border-radius: 4px;
  min-height: 36px;
}

.row-bg {
  padding: 10px 0;
  background-color: #f9fafc;
}

.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: var(--el-text-color-regular);
  // color: #333;
  text-align: left;
  height: 40px !important;
  line-height: 40px;
}

.el-aside {
  background-color: #d3dce6;
  color: var(--el-text-color-regular);
  // color: #333;
  text-align: center;
  line-height: 200px;
}

.el-main {
  background-color: var(--el-bg-color);
  color: var(--el-text-color-regular);
  text-align: center;
  line-height: 160px;
}
body > .el-container {
  height: 260px;
  /*margin-bottom: 40px;*/
}
.oee-container {
  background-color: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.oee-cont-chart {
  background-color: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.oee-cont-table {
  background-color: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

/*.el-container:nth-child(5) .el-aside,*/
/*.el-container:nth-child(6) .el-aside {*/
/*    line-height: 260px;*/
/*}*/

/*.el-container:nth-child(7) .el-aside {*/
/*    line-height: 320px;*/
/*}*/
</style>
