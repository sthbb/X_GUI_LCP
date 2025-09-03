<script setup>
import fac from "../select/facId/index.vue";
import VChart from "../echarts.vue";
import { ref, onMounted, watch } from "vue";
import CNotification from "@/widgets/__notification/index.js";
import { request, Auth } from "@lcp/xrenderer/utils/index.js";
import {
  GetEqpType,
  GetEqpModelByTypeByFacId,
  GetAlarmReportList,
  GetAlarmReportRequest,
  GetELReportRequest,
} from "../api";
import { EptAlarmReport_FAC_ID, EptAlarmReport_EQP_TYPE } from "../global";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
const { t } = I18n.useTranslate();

let searchForm = ref({
  EQP_TYPE: EptAlarmReport_EQP_TYPE,
  EQP_ID: "",
  FAC_ID: EptAlarmReport_FAC_ID,
});
let eqpTypeList = ref([]);
let eqpModelList = ref([]);

let currentYear = new Date().getFullYear();
let date_range = ref([new Date(currentYear - 1, 0, 1, 10, 10), new Date()]);
let endtime = ref("");
let facId = ref("");
let area = ref("");
let mctype = ref("");
let eqpList = ref([]);
let facList = ref([]);
let xTable = ref([]);
let tGrid = ref([]);
let searchType = ref("alarm");
let searchRes = ref("alarm");
let allSearchType = ref([
  {
    label: t("tb_menu_eqpalarm"),
    value: "alarm",
  },
  {
    label: t("tb_menu_Equipment efficiency"),
    value: "el",
  },
]);
let eqtypes = ref([]);
let models = ref([]);
let alarmchartdata = ref({
  color: ["#FF0000"],
  grid: {
    left: "3%",
    right: 0,
  },
  xAxis: {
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
  yAxis: {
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
  series: [
    {
      data: [],
      type: "bar",
      barGap: "-100%",
      barCategoryGap: "40%",
      smooth: true,
      label: {
        show: true,
        position: "top",
      },
      animation: false,
      backgroundStyle: {
        color: "rgba(220, 220, 220, 0.8)",
      },
    },
  ],
});
let eqpalarmchartdata = ref({
  color: ["#FF0000"],
  grid: {
    left: "3%",
    right: 0,
  },
  xAxis: {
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
  yAxis: {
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
  series: [
    {
      data: [],
      type: "bar",
      barGap: "-100%",
      barCategoryGap: "40%",
      smooth: true,
      label: {
        show: true,
        position: "top",
      },
      animation: false,
      backgroundStyle: {
        color: "rgba(220, 220, 220, 0.8)",
      },
    },
  ],
});
let rcpalarmchartdata = ref({
  color: ["#FF0000"],
  grid: {
    left: "2%",
    right: 0,
  },
  xAxis: {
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
  yAxis: {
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
  series: [
    {
      data: [],
      type: "bar",
      barGap: "-100%",
      barCategoryGap: "40%",
      smooth: true,
      label: {
        show: true,
        position: "top",
      },
      animation: false,
      backgroundStyle: {
        color: "rgba(220, 220, 220, 0.8)",
      },
    },
  ],
});
let self_vxeBtn = ref({
  height: "33px",
});
let alarmdata = ref([]);
let eqpalarmdata = ref([]);
let rcpalarmdata = ref([]);
let mtbaInfo = ref([]);
let mtbfInfo = ref([]);
let oeeInfo = ref([]);
const emits = defineEmits([
  "pick",
]);
let pickerOptions = ref({
  shortcuts: [
    {
      text: "tb_menu_Lastweek",
      onClick(picker) {
        const end = new Date();
        const start = new Date();
        end.setTime(end.getTime());
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
        emits("pick",picker, [start, end]);
      },
    },
    {
      text: "tb_menu_Lastmonth",
      onClick(picker) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
        emits("pick",picker, [start, end]);
        // picker.emits("pick", [start, end]);
      },
    },
    {
      text: "tb_menu_Lastthreemonths",
      onClick(picker) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
        emits("pick",picker, [start, end]);
        // picker.emits("pick", [start, end]);
      },
    },
  ],
});

// created() {
//   this.initComboEqpType();
// },

const initComboEqpType = () => {
  request({
    method: "get",
    url: GetEqpType,
  }).then((res) => {
    eqpTypeList.value = res.data.list;
  });
  searchForm.value.EQP_ID = "";
};
initComboEqpType();
const initComboEqpModel = () => {
  let facId = searchForm.value.FAC_ID;
  let eqpType = searchForm.value.EQP_TYPE;

  let reqData = { facId, eqpType };
  request({
    method: "get",
    url: GetEqpModelByTypeByFacId,
    reqData,
  }).then((res) => {
    if (res.data.list == "") {
      eqpList.value = "";
      searchForm.value.EQP_ID = "";
      CNotification.openWarning(t("tb_menu_nofoundmachine"));
      return;
    }
    eqpList.value = res.data.list;
    if (eqpList.value && eqpList.value.length > 0) {
      // this.$set(searchForm, "EQP_ID", "");
      searchForm.value.EQP_ID=""
    }
  });
};
function initModelWithRelated() {
  initComboEqpModel();
}
function ReportSearch() {
  console.log('1',date_range.value)
  if (
    searchForm.value.EQP_TYPE == null ||
    searchForm.value.EQP_TYPE == undefined ||
    searchForm.value.EQP_TYPE == ""
  ) {
    CNotification.openWarning(t("tb_menu_pe_station"));
    return;
  }
  if (date_range.value == null) {
    CNotification.openWarning(t("tb_menu_pe_setime"));
    return;
  }

  if (searchType.value == "alarm") {
    AlarmReportSearch();
  } else {
    ELReportSearch();
  }
}
function getNowFormatDate(a) {
    var day = new Date(a);
    var Year = 0;
    var Month = 0;
    var Day = 0;
    var CurrentDate = "";
    Year = day.getFullYear();
    Month = day.getMonth() + 1;
    Day = day.getDate();
    CurrentDate += Year + "-";
    if (Month >= 10) {
      CurrentDate += Month + "-";
    } else {
      CurrentDate += "0" + Month + "-";
    }
    if (Day >= 10) {
      CurrentDate += Day;
    } else {
      CurrentDate += "0" + Day;
    }
    return CurrentDate;
  };
function exportData() {
  if (searchType.value == "alarm") {
    let reqData = {
      starttime: getNowFormatDate(date_range.value[0].toLocaleDateString().split("/").join("-")),
      endtime: getNowFormatDate(date_range.value[1].toLocaleDateString().split("/").join("-")),
      facId: searchForm.value.FAC_ID,
      step: searchForm.value.EQP_TYPE,
      mctype: searchForm.value.EQP_ID,
    };
    request({
      method: "get",
      url: GetAlarmReportList,
      reqData,
    }).then((res) => {
      tGrid.value.exportData({
        type: "csv",
        data: res.data.ALARMCOUNTDATA,
      });
    });
  }
}

const AlarmReportSearch = () => {
  console.log("11111111111111");
  let reqData = {
    
    facId: searchForm.value.FAC_ID,
    step: searchForm.value.EQP_TYPE,
    mctype: searchForm.value.EQP_ID,
    // starttime: date_range[0].toLocaleString().split("/").join("-"),
    // endtime: date_range[1].toLocaleString().split("/").join("-"),
    starttime: getNowFormatDate(date_range.value[0].toLocaleDateString().split("/").join("-")),
    endtime: getNowFormatDate(date_range.value[1].toLocaleDateString().split("/").join("-")),
  };
  request({
    method: "get",
    url: GetAlarmReportRequest,
    reqData,
  }).then((res) => {
    if (
      res.data.ALARMCOUNTDATA.length == 0 &&
      res.data.ALARMCOUNTXAXIS.length == 0 &&
      res.data.ALARMCOUNTYAXIS.length == 0 &&
      res.data.EQPALARMDATA.length == 0 &&
      res.data.EQPALARMXAXIS.length == 0 &&
      res.data.EQPALARMYAXIS.length == 0 &&
      res.data.RECIPEPARACHECKNGDATA.length == 0 &&
      res.data.RECIPEPARACHECKNGXAXIS.length == 0 &&
      res.data.RECIPEPARACHECKNGYAXIS.length == 0
    ) {
      CNotification.openWarning(t("Not_Find_Data"));
    }
    alarmchartdata.value.series[0].data = [];
    alarmchartdata.value.xAxis.data = [];
    searchRes.value = searchType.value;
    alarmdata.value = res.data.ALARMCOUNTDATA;
    alarmchartdata.value.xAxis.data = res.data.ALARMCOUNTXAXIS;
    alarmchartdata.value.series[0].data = res.data.ALARMCOUNTYAXIS;
    eqpalarmdata.value = res.data.EQPALARMDATA;
    eqpalarmchartdata.value.xAxis.data = res.data.EQPALARMXAXIS;
    eqpalarmchartdata.value.series[0].data = res.data.EQPALARMYAXIS;
    rcpalarmdata.value = res.data.RECIPEPARACHECKNGDATA;
    rcpalarmchartdata.value.xAxis.data = res.data.RECIPEPARACHECKNGXAXIS;
    rcpalarmchartdata.value.series[0].data = res.data.RECIPEPARACHECKNGYAXIS;

    xTable.value.recalculate();
  });
};
const ELReportSearch = () => {
  let reqData = {
    // starttime: date_range[0].toLocaleDateString().split("/").join("-"),
    // endtime: date_range[1].toLocaleDateString().split("/").join("-"),
    starttime: getNowFormatDate(date_range.value[0].toLocaleDateString().split("/").join("-")),
    endtime: getNowFormatDate(date_range.value[1].toLocaleDateString().split("/").join("-")),
    facId: searchForm.value.FAC_ID,
    step: searchForm.value.EQP_TYPE,
    mctype: searchForm.value.EQP_ID,
  };
  request({
    method: "get",
    url: GetELReportRequest,
    reqData,
  }).then((res) => {
    searchRes.value = searchType.value;
    mtbaInfo.value = res.data.mtbaInfo;
    mtbfInfo.value = res.data.mtbfInfo;
    oeeInfo.value = res.data.oeeInfo;
    alarmchartdata.value.series[0].data = [];
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP1)
        ? ""
        : mtbaInfo.value[1].TOP1
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP2)
        ? ""
        : mtbaInfo.value[1].TOP2
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP3)
        ? ""
        : mtbaInfo.value[1].TOP3
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP4)
        ? ""
        : mtbaInfo.value[1].TOP4
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP5)
        ? ""
        : mtbaInfo.value[1].TOP5
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP6)
        ? ""
        : mtbaInfo.value[1].TOP6
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP7)
        ? ""
        : mtbaInfo.value[1].TOP7
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP8)
        ? ""
        : mtbaInfo.value[1].TOP8
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP9)
        ? ""
        : mtbaInfo.value[1].TOP9
    );
    alarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP10)
        ? ""
        : mtbaInfo.value[1].TOP10
    );
    alarmchartdata.value.xAxis.data = [];
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP1)
        ? ""
        : mtbaInfo.value[0].TOP1
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP2)
        ? ""
        : mtbaInfo.value[0].TOP2
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP3)
        ? ""
        : mtbaInfo.value[0].TOP3
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP4)
        ? ""
        : mtbaInfo.value[0].TOP4
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP5)
        ? ""
        : mtbaInfo.value[0].TOP5
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP6)
        ? ""
        : mtbaInfo.value[0].TOP6
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP7)
        ? ""
        : mtbaInfo.value[0].TOP7
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP8)
        ? ""
        : mtbaInfo.value[0].TOP8
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP9)
        ? ""
        : mtbaInfo.value[0].TOP9
    );
    alarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbaInfo.value[1].TOP10)
        ? ""
        : mtbaInfo.value[0].TOP10
    );

    eqpalarmchartdata.value.series[0].data = [];
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP1)
        ? ""
        : mtbfInfo.value[1].TOP1
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP2)
        ? ""
        : mtbfInfo.value[1].TOP2
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP3)
        ? ""
        : mtbfInfo.value[1].TOP3
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP4)
        ? ""
        : mtbfInfo.value[1].TOP4
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP5)
        ? ""
        : mtbfInfo.value[1].TOP5
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP6)
        ? ""
        : mtbfInfo.value[1].TOP6
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP7)
        ? ""
        : mtbfInfo.value[1].TOP7
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP8)
        ? ""
        : mtbfInfo.value[1].TOP8
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP9)
        ? ""
        : mtbfInfo.value[1].TOP9
    );
    eqpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[1].TOP10)
        ? ""
        : mtbfInfo.value[1].TOP10
    );
    eqpalarmchartdata.value.xAxis.data = [];
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP1)
        ? ""
        : mtbfInfo.value[0].TOP1
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP2)
        ? ""
        : mtbfInfo.value[0].TOP2
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP3)
        ? ""
        : mtbfInfo.value[0].TOP3
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP4)
        ? ""
        : mtbfInfo.value[0].TOP4
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP5)
        ? ""
        : mtbfInfo.value[0].TOP5
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP6)
        ? ""
        : mtbfInfo.value[0].TOP6
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP7)
        ? ""
        : mtbfInfo.value[0].TOP7
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP8)
        ? ""
        : mtbfInfo.value[0].TOP8
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP9)
        ? ""
        : mtbfInfo.value[0].TOP9
    );
    eqpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(mtbfInfo.value[0].TOP10)
        ? ""
        : mtbfInfo.value[0].TOP10
    );

    rcpalarmchartdata.value.series[0].data = [];
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP1)
        ? ""
        : oeeInfo.value[1].TOP1
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP2)
        ? ""
        : oeeInfo.value[1].TOP2
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP3)
        ? ""
        : oeeInfo.value[1].TOP3
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP4)
        ? ""
        : oeeInfo.value[1].TOP4
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP5)
        ? ""
        : oeeInfo.value[1].TOP5
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP6)
        ? ""
        : oeeInfo.value[1].TOP6
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP7)
        ? ""
        : oeeInfo.value[1].TOP7
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP8)
        ? ""
        : oeeInfo.value[1].TOP8
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP9)
        ? ""
        : oeeInfo.value[1].TOP9
    );
    rcpalarmchartdata.value.series[0].data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[1].TOP10)
        ? ""
        : oeeInfo.value[1].TOP10
    );
    rcpalarmchartdata.value.xAxis.data = [];
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP1)
        ? ""
        : oeeInfo.value[0].TOP1 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP2)
        ? ""
        : oeeInfo.value[0].TOP2 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP3)
        ? ""
        : oeeInfo.value[0].TOP3 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP4)
        ? ""
        : oeeInfo.value[0].TOP4 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP5)
        ? ""
        : oeeInfo.value[0].TOP5 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP6)
        ? ""
        : oeeInfo.value[0].TOP6 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP7)
        ? ""
        : oeeInfo.value[0].TOP7 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP8)
        ? ""
        : oeeInfo.value[0].TOP8 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP9)
        ? ""
        : oeeInfo.value[0].TOP9 + ""
    );
    rcpalarmchartdata.value.xAxis.data.push(
      this.$StringUtils.isEmptyOrNull(oeeInfo.value[0].TOP10)
        ? ""
        : oeeInfo.value[0].TOP10 + ""
    );
    xTable.value.recalculate();
  });
};
function time(date) {
  var y = date.getFullYear();
  var m = date.getMonth() + 1;
  m = m < 10 ? "0" + m : m;
  var d = date.getDate();
  d = d < 10 ? "0" + d : d;
  return y + "-" + m + "-" + d + " " + "00" + ":" + "00" + ":" + "00" + ".000";
}

function reload() {
  return this.getEqpTypeData();
}
</script>

<template xmlns:el-col="https://www.w3.org/1999/html">
  <div class="dashboard-container">
    <!-- Top10报警记录 -->
    <el-row style="margin-bottom: 10px" :gutter="20">
      <el-col :span="24">
        <vxe-form class="dashboard-container"  :data="searchForm">
          <vxe-form-item   :title="t('tb_eqplv_facid')" field="FAC_ID">
            <template v-slot>
              <fac
                v-model="searchForm.FAC_ID"
                :placeholder="t('please_choose')"
                @change="initModelWithRelated"
                clearable="true"
              >
              </fac>
            </template>
          </vxe-form-item>
          <vxe-form-item
            
            :title="t('tb_menu_station')"
            field="EQP_TYPE"
          >
            <template v-slot>
              <el-select
              clearable
                v-model="searchForm.EQP_TYPE"
                :placeholder="t('tg_placeholder')"
                @change="initModelWithRelated"
              >
                <el-option
                  v-for="(item, index) in eqpTypeList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item
            
            :title="t('frm_item_recipe_download_modelId')"
            field="MODEL_ID"
          >
            <template v-slot>
              <el-select
                v-model="searchForm.EQP_ID"
                :placeholder="t('tg_placeholder')"
                clearable
              >
                <el-option
                  v-for="(item, index) in eqpList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></el-option>
              </el-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
    </el-row>
    <el-row  style="margin-bottom: 10px" :gutter="20">
      <el-col :span="24">
        <div class="block">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            t("tb_menu_querytype")
          }}</el-link>

          <el-radio-group v-model="searchType" style="margin: 0 20px 0 0">
            <el-radio label="alarm">{{ t("tb_menu_eqpalarm") }}</el-radio>
          </el-radio-group>

          <el-link :underline="false" style="margin: 0 10px">{{
            t("tb_menu_startandendtime")
          }}</el-link>
          <el-date-picker
            v-model="date_range"
            type="daterange"
            :picker-options="pickerOptions"
            :range-separator="t('tg_till')"
            :start-placeholder="t('tb_menu_startdate')"
            :end-placeholder="t('tb_menu_enddate')"
            style="margin: 0 10px"
            align="right"
          >
          </el-date-picker>
          <vxe-button
            status="success"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="ReportSearch()"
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
      </el-col>
    </el-row>

    <el-container>
      <el-header v-show="searchRes == 'alarm'">{{
        t("tb_menu_top10alarms")
      }}</el-header>
      <el-header v-show="searchRes == 'el'">{{
        t("tb_menu_mtbaloweqp")
      }}</el-header>
      <el-main>
        <VChart
          class="v-chart"
          style="width: 100% !important; height: 400px"
          :autoresize="true"
          :options="alarmchartdata"
        ></VChart>
        <vxe-table
          border
          resizable
          auto-resize
          v-show="searchRes == 'alarm'"
          sync-resize
          tree-config
          keep-source
          ref="xTable"
          size="mini"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
          :data="alarmdata"
        >
          <vxe-table-column
            field="ALARM_ID"
            minWidth="200px"
            align="center"
            :title="t('tb_alarm_id')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="ALARM_TEXT"
            minWidth="500px"
            align="left"
            headerAlign="center"
            :title="t('tb_menu_Alarmdetails')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="ALARM_COUNT"
            minWidth="200px"
            align="center"
            :title="t('tb_menu_alarms')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
        </vxe-table>
        <vxe-table
          border
          resizable
          auto-resize
          v-show="searchRes == 'el'"
          sync-resize
          tree-config
          keep-source
          ref="xTable"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
          :data="mtbaInfo"
        >
          <vxe-table-column
            field="TYPE"
            align="center"
            :title="t('tb_menu_Project')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP1"
            align="center"
            title="TOP1"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP2"
            align="center"
            title="TOP2"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP3"
            align="center"
            title="TOP3"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP4"
            align="center"
            title="TOP4"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP5"
            align="center"
            title="TOP5"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP6"
            align="center"
            title="TOP6"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP7"
            align="center"
            title="TOP7"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP8"
            align="center"
            title="TOP8"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP9"
            align="center"
            title="TOP9"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP10"
            align="center"
            title="TOP10"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>

    <el-container>
      <el-header v-show="searchRes == 'alarm'">{{
        t("tb_menu_top10eqpalarms")
      }}</el-header>
      <el-header v-show="searchRes == 'el'">{{
        t("tb_menu_mtbaloweqp")
      }}</el-header>
      <el-main>
        <VChart
          class="v-chart"
          style="width: 100% !important; height: 400px"
          :options="eqpalarmchartdata"
          autoresize
        ></VChart>
        <vxe-table
          border
          resizable
          auto-resize
          sync-resize
          tree-config
          keep-source
          ref="xTable"
          v-show="searchRes == 'alarm'"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
          :data="eqpalarmdata"
        >
          <vxe-table-column
            align="center"
            field="MODEL_ID"
            :title="t('tb_addeqp_modelid')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            align="center"
            field="EQP_ID"
            :title="t('frm_item_eqpId')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            align="center"
            field="ALARM_COUNT"
            :title="t('tb_menu_alarms')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
        </vxe-table>
        <vxe-table
          border
          resizable
          auto-resize
          v-show="searchRes == 'el'"
          sync-resize
          tree-config
          keep-source
          ref="xTable"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
          :data="mtbfInfo"
        >
          <vxe-table-column
            field="TYPE"
            align="center"
            :title="t('tb_menu_Project')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP1"
            align="center"
            title="TOP1"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP2"
            align="center"
            title="TOP2"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP3"
            align="center"
            title="TOP3"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP4"
            align="center"
            title="TOP4"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP5"
            align="center"
            title="TOP5"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP6"
            align="center"
            title="TOP6"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP7"
            align="center"
            title="TOP7"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP8"
            align="center"
            title="TOP8"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP9"
            align="center"
            title="TOP9"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP10"
            align="center"
            title="TOP10"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>

    <el-container>
      <el-header v-show="searchRes == 'alarm'">{{
        t("tb_menu_top10ngtimes")
      }}</el-header>
      <el-header v-show="searchRes == 'el'">{{
        t("tb_menu_oeeloweqp")
      }}</el-header>
      <el-main>
        <VChart
          class="v-chart"
          style="width: 100% !important; height: 400px"
          :options="rcpalarmchartdata"
          autoresize
        ></VChart>
        <vxe-table
          border
          resizable
          auto-resize
          tree-config
          keep-source
          v-show="searchRes == 'alarm'"
          ref="xTable"
          size="mini"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
          :data="rcpalarmdata"
        >
          <vxe-table-column
            align="left"
            field="RECIPE_ID"
            :title="t('tb_menu_ProgramName')"
            :edit-render="{ name: 'input' }"
          ></vxe-table-column>
          <vxe-table-column
            align="center"
            field="MODEL_ID"
            :title="t('tb_addeqp_modelid')"
            :edit-render="{ name: 'input' }"
          ></vxe-table-column>
          <vxe-table-column
            align="center"
            field="ALARM_COUNT"
            :title="t('tb_menu_alarms')"
            :edit-render="{ name: 'input' }"
          ></vxe-table-column>
        </vxe-table>
        <vxe-table
          border
          resizable
          auto-resize
          tree-config
          keep-source
          v-show="searchRes == 'el'"
          ref="xTable"
          size="mini"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
          :data="oeeInfo"
        >
          <vxe-table-column
            field="TYPE"
            align="center"
            :title="t('tb_menu_Project')"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP1"
            align="center"
            title="TOP1"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP2"
            align="center"
            title="TOP2"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP3"
            align="center"
            title="TOP3"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP4"
            align="center"
            title="TOP4"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP5"
            align="center"
            title="TOP5"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP6"
            align="center"
            title="TOP6"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP7"
            align="center"
            title="TOP7"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP8"
            align="center"
            title="TOP8"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP9"
            align="center"
            title="TOP9"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
          <vxe-table-column
            field="TOP10"
            align="center"
            title="TOP10"
            :edit-render="{ name: 'input' }"
            sortable
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>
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
      >
        <vxe-table-column
          field="EQP_TYPE"
          minWidth="200px"
          align="center"
          :title="t('tb_eqp_type_kind')"
        ></vxe-table-column>
        <vxe-table-column
          field="MODEL_ID"
          minWidth="200px"
          align="center"
          :title="t('tb_addeqp_modelid')"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_ID"
          minWidth="200px"
          align="center"
          :title="t('frm_item_eqpId')"
        ></vxe-table-column>
        <vxe-table-column
          field="ALARM_ID"
          minWidth="200px"
          align="center"
          :title="t('tb_alarm_id')"
        ></vxe-table-column>
        <vxe-table-column
          field="ALARM_TEXT"
          minWidth="500px"
          align="left"
          headerAlign="center"
          :title="t('tb_menu_Alarmdetails')"
        ></vxe-table-column>
        <vxe-table-column
          field="EVENT_TIME"
          minWidth="200px"
          align="center"
          :title="t('tb_event_time')"
        ></vxe-table-column> </vxe-table
      ><!--用于导出数据用，不参与页面显示-->
    </el-col>
  </div>
</template>

<style lang="scss" scoped>
.dashboard {
  &-container {
    min-width: 1080px;
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }
}
.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  line-height: 60px;
  block-size: auto;
  font-size: 30px;
}

.el-main {
  color: var(--el-text-color-regular);
  background: var(--el-bg-color);
  text-align: center;
  //line-height: 160px;
  height: auto;
}
.el-date-editor .el-range-separator {
  line-height: 28px;
}
.el-select,
.el-date-picker {
  width: 200px;
}
.dashboard-container{
  color: var(--el-text-color-regular);
  background: var(--el-bg-color);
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
</style>../echarts