<script setup>
// import Edc_table from "../../component/edc_table";
// import messageBox from "../../service/messageBox";
//  import QuaggaQRCode from '../temp/QuaggaQRCode'
import EptEqpOeeChartModel from "./eptEqpOeeChartModel.vue";
import { request, Auth } from "@lcp/xrenderer/utils/index.js";
import fac from "../select/facId/index.vue";
import CNotification from "@/widgets/__notification/index.js";
import { ref, onMounted,reactive } from "vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import {
  EptAlarmReport_FAC_ID,
  EptAlarmReport_EQP_TYPE,
  EptEqpAlarmReport_START_TIME,
} from "../global";
import {
  GetEqpModelByTypeByFacId,
  GetEqpTypeByFacId,
  GetEqpFacId,
  GetOeeEqpStateHist,
  GetEqpHist,
  GetEqpGlrChartInfo,
  GetEqpOeeChartInfo,
} from "../api";
const { t } = I18n.useTranslate();

let eqpTypeList = ref([]);
let eqpModelList = ref([]);
let qrStr = ref("");
let screenWidth = 1080;
let resize_table = false;
let facId = ref(EptAlarmReport_FAC_ID); //'',
let facName = ref("AAAA");
let facName4 = ref("");
let facName1 = ref("");
let facName2 = ref("");
let facName3 = ref("");
let GTable = ref([]);
let xTable = ref([]);
let searchType = ref("fac");
let allSearchMode = ref(["OEE"]);
let searchMode = ref("OEE");
let allFacId = ref([]);
let chart_size = 24;
let table_size = 24;
let chart1_size = 0;
let table1_size = 0;
let chart2_size = 0;
let table2_size = 0;
let chart3_size = 0;
let table3_size = 0;
let chart4_size = 0;
let table4_size = 0;
let allEqpType = ref([]);
let allModelId = ref([]);
let allEqpId = ref([]);
let eqpType = ref(EptAlarmReport_EQP_TYPE); // '';
let modelId = ref("");
let date_range = ref([]);
let startTime = ref(EptEqpAlarmReport_START_TIME); // null;
let endTime = ref(new Date());
let EqpInfo = ref([]);
let Count = ref([]);
let CountDet = ref([]);
let RunCount = ref([]);
let IdleCount = ref([]);
let DTCount = ref([]);
let STCount = ref([]);
let PMCount = ref([]);
let EMCount = ref([]);
let oee_table = ref([]);
let oee1_table = ref([]);
let oee2_table = ref([]);
let oee3_table = ref([]);
let oee4_table = ref([]);
let oee_state_hist = ref([]);
let oee_header = ref([]);
let oee1_header = ref([]);
let oee2_header = ref([]);
let oee3_header = ref([]);
let oee4_header = ref([]);
let glr_header = ref([
  { p: "MES_STATE", l: "STATE", w: "120px" },
  { p: "EQP_COUNT", l: "COUNT", w: "120px" },
  {
    p: "RATIO",
    l: "RATIO",
    w: "120px",
  },
]);
let oee_state_header = ref([
  { key: "Location", value: "POSITION", width: "75px" },
  {
    key: "tb_addeqp_modelid",
    value: "MODEL_ID",
    width: "125px",
  },
  {
    key: "tb_strip_trace_eqpId",
    value: "EQP_ID",
    width: "155px",
  },
  { key: "tb_menu_AREAID1", value: "AREA_ID", width: "125px" },
  {
    key: "frm_item_strip_original_startTime",
    value: "START_TIME",
    width: "105px",
  },
  {
    key: "frm_item_strip_original_endTime",
    value: "END_TIME",
    width: "105px",
  },
  { key: "OEE", value: "OEE", width: "85px" },
  { key: "COEE", value: "COEE", width: "85px" },
  { key: "IDLE", value: "IDLE", width: "85px" },
  { key: "SETUP", value: "SETUP", width: "85px" },
  { key: "DOWNALARM", value: "DOWNALARM", width: "100px" },
  { key: "DOWNSETUP", value: "DOWNSETUP", width: "100px" },
]);
let eqp_hist = ref([]);
let eqpId = ref("");
let dialogFormVisible = false;
let dialogQrVisible = false;
let fac_id = ref("");
let data_type = 1;
let report_size = 8;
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
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
        emits("pick",picker, [start, end]);
        // picker.emits("pick", [start, end]);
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
let report = ref([
  {
    title: {
      //text: 'Equipment OEE Summary',
      left: "center",
    },
    color: [
      "#008000",
      "#ffac04",
      "#FF0000",
      "#276A7C",
      "#4D3B62",
      "#F9AB6B",
      "#6FBDD1",
      "#000000",
    ],
    //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b} : {c} ({d}%)",
    },
    legend: {
      orient: "vertical",
      top: 30,
      left: "left",
      // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
      data: [],
      show: true,
    },
    series: [
      {
        name: "",
        type: "pie",
        radius: "75%",
        center: ["50%", "50%"],
        data: [],
        minAngle: 1,
        emphasis: {
          itemStyle: {
            shadowBlur: 10,
            shadowOffsetX: 0,
            shadowColor: "rgba(0, 0, 0, 0.5)",
          },
        },

        avoidLabelOverlap: true,
        label: {
          normal: {
            show: true,
            position: "outside",
            textStyle: {
              fontWeight: 200,
              fontSize: 20,
            },
            formatter: "{d}%",
          },
          emphasis: {
            show: false,
          },
        },
      },
    ],
  },
  {
    title: {
      //text: 'Equipment OEE Summary',
      left: "center",
    },
    color: [
      "#008000",
      "#ffac04",
      "#FF0000",
      "#276A7C",
      "#4D3B62",
      "#F9AB6B",
      "#6FBDD1",
      "#000000",
    ],
    //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b} : {c} ({d}%)",
    },
    legend: {
      orient: "vertical",
      top: 30,
      left: "left",
      // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
      data: [],
      show: true,
    },
    series: [
      {
        name: "",
        type: "pie",
        radius: "75%",
        center: ["50%", "50%"],
        data: [],
        minAngle: 1,
        emphasis: {
          itemStyle: {
            shadowBlur: 10,
            shadowOffsetX: 0,
            shadowColor: "rgba(0, 0, 0, 0.5)",
          },
        },

        avoidLabelOverlap: true,
        label: {
          normal: {
            show: true,
            position: "outside",
            textStyle: {
              fontWeight: 200,
              fontSize: 20,
            },
            formatter: "{d}%",
          },
          emphasis: {
            show: false,
          },
        },
      },
    ],
  },
  {
    title: {
      //text: 'Equipment OEE Summary',
      left: "center",
    },
    color: [
      "#008000",
      "#ffac04",
      "#FF0000",
      "#276A7C",
      "#4D3B62",
      "#F9AB6B",
      "#6FBDD1",
      "#000000",
    ],
    //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b} : {c} ({d}%)",
    },
    legend: {
      orient: "vertical",
      top: 30,
      left: "left",
      // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
      data: [],
      show: true,
    },
    series: [
      {
        name: "",
        type: "pie",
        radius: "75%",
        center: ["50%", "50%"],
        data: [],
        minAngle: 1,
        emphasis: {
          itemStyle: {
            shadowBlur: 10,
            shadowOffsetX: 0,
            shadowColor: "rgba(0, 0, 0, 0.5)",
          },
        },

        avoidLabelOverlap: true,
        label: {
          normal: {
            show: true,
            position: "outside",
            textStyle: {
              fontWeight: 200,
              fontSize: 20,
            },
            formatter: "{d}%",
          },
          emphasis: {
            show: false,
          },
        },
      },
    ],
  },
  {
    title: {
      //text: 'Equipment OEE Summary',
      left: "center",
    },
    color: [
      "#008000",
      "#ffac04",
      "#FF0000",
      "#276A7C",
      "#4D3B62",
      "#F9AB6B",
      "#6FBDD1",
      "#000000",
    ],
    //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b} : {c} ({d}%)",
    },
    legend: {
      orient: "vertical",
      top: 30,
      left: "left",
      // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
      data: [],
      show: true,
    },
    series: [
      {
        name: "",
        type: "pie",
        radius: "75%",
        center: ["50%", "50%"],
        data: [],
        minAngle: 1,
        emphasis: {
          itemStyle: {
            shadowBlur: 10,
            shadowOffsetX: 0,
            shadowColor: "rgba(0, 0, 0, 0.5)",
          },
        },

        avoidLabelOverlap: true,
        label: {
          normal: {
            show: true,
            position: "outside",
            textStyle: {
              fontWeight: 200,
              fontSize: 20,
            },
            formatter: "{d}%",
          },
          emphasis: {
            show: false,
          },
        },
      },
    ],
  },
  {
    title: {
      //text: 'Equipment OEE Summary',
      left: "center",
    },
    color: [
      "#008000",
      "#ffac04",
      "#FF0000",
      "#276A7C",
      "#4D3B62",
      "#F9AB6B",
      "#6FBDD1",
      "#000000",
    ],
    //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b} : {c} ({d}%)",
    },
    legend: {
      orient: "vertical",
      top: 30,
      left: "left",
      // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
      data: [],
      show: true,
    },
    series: [
      {
        name: "",
        type: "pie",
        radius: "75%",
        center: ["50%", "50%"],
        data: [],
        minAngle: 1,
        emphasis: {
          itemStyle: {
            shadowBlur: 10,
            shadowOffsetX: 0,
            shadowColor: "rgba(0, 0, 0, 0.5)",
          },
        },

        avoidLabelOverlap: true,
        label: {
          normal: {
            show: true,
            position: "outside",
            textStyle: {
              fontWeight: 200,
              fontSize: 20,
            },
            formatter: "{d}%",
          },
          emphasis: {
            show: false,
          },
        },
      },
    ],
  },
]);
let oeeReportInChart = ref([
  {
    facName: "",
    eqpType:"",
    modelId:"",
    startTime:"",
    endTime:"",
    oee_table: [],
    resize_table: false,
    oee_header: [],
    oee_chart_data: [],
    oee_chart_color: [],
    selected: false,
  },
]);
let self_vxeBtn = ref({
  height: "33px",
});

const initComboEqpType = () => {
  eqpType.value=''
  let reqData = { facId: facId.value};
  request({
    method: "get",
    url: GetEqpTypeByFacId,
    reqData,
  }).then((res) => {
    eqpTypeList.value = res.data.list;
    console.log(eqpTypeList.value);
    modelId.value = "";
    eqpModelList.value = [];
  });
};
const initComboEqpModel = () => {
  
  modelId.value = "";
  let reqData = { facId:facId.value, eqpType:eqpType.value };
  request({
    method: "get",
    url: GetEqpModelByTypeByFacId,
    reqData,
  }).then((res) => {
    if (res.data.list.length > 0) {
      eqpModelList.value = res.data.list;
    }
  });
};

const testT = (value) => {
  console.log("tb_menu_Scanningresults", value);
  qrStr.value = value;
  CNotification.openWarning(qrStr.value);
  dialogQrVisible = false;
};
const cmbEqpType_RowSelected = (key1, key2) => {
  // this.getEqpEfficiencyStateByModel()
};
const GetChartInfo = () => {
  startTime.value = new Date(startTime.value).toLocaleDateString().split("/").join("-");
  endTime.value = new Date(endTime.value).toLocaleDateString().split("/").join("-");
  GetEqpFacId1();
};
const GetEqpFacIdOld = () => {
  if (startTime.value == null || endTime.value == null) {
    CNotification.openWarning(t("tb_menu_pe_setime"));
    return;
  }
  let reqData = {
    eqpType: eqpType.value,
    modelId: modelId.value,
    facId: facId.value,
  };
  request({
    method: "get",
    url: GetEqpFacId,
    reqData,
  }).then((res) => {
    console.log(res);
    chart_size = 0;
    table_size = 0;
    chart1_size = 0;
    table1_size = 0;
    chart2_size = 0;
    table2_size = 0;
    chart3_size = 0;
    table3_size = 0;
    chart4_size = 0;
    table4_size = 0;
    let fac = [];
    for (let i = 0; i < res.data.list.length; i++) {
      if (searchType.value == "area") {
        switch (res.data.list[i]) {
          case "FAC_1_1":
            chart_size = 24 / res.data.list.length;
            table_size = 24 / res.data.list.length;
            break;
          case "FAC_1_2":
            chart4_size = 24 / res.data.list.length;
            table4_size = 24 / res.data.list.length;
            break;
          case "FAC_2_1":
            chart1_size = 24 / res.data.list.length;
            table1_size = 24 / res.data.list.length;
            break;
          case "FAC_2_2":
            chart2_size = 24 / res.data.list.length;
            table2_size = 24 / res.data.list.length;
            break;
          case "FAC_2_3":
            table3_size = 24 / res.data.list.length;
            table3_size = 24 / res.data.list.length;
            break;
        }
      } else {
        if (res.data.list[i].indexOf("CZHY-A") != -1 && fac.indexOf("CZHY-A") == -1) {
          fac.push("CZHY-A");
        }
        if (res.data.list[i].indexOf("CZHY-B") != -1 && fac.indexOf("CZHY-B") == -1) {
          fac.push("CZHY-B");
        }
        if (res.data.list[i].indexOf("CZHY-C") != -1 && fac.indexOf("CZHY-C") == -1) {
          fac.push("CZHY-C");
        }
      }
    }
    if (searchType.value == "area") {
      facName.value = "A1-1";
      facName4.value = "A1-2";
      facName1.value = "A2-1";
      facName2.value = "A2-2";
      facName3.value = "A2-3";
      for (let i = 0; i < res.data.list.length; i++) {
        switch (res.data.list[i]) {
          case "FAC_1_1":
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(0, res.data.list[i]);
            } else {
              GetEqpGlrChartInfo1(0, res.data.list[i]);
            }
            break;
          case "FAC_1_2":
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(4, res.data.list[i]);
            } else {
              GetEqpGlrChartInfo1(4, res.data.list[i]);
            }
            break;
          case "FAC_2_1":
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(1, res.data.list[i]);
            } else {
              GetEqpGlrChartInfo1(1, res.data.list[i]);
            }
            break;
          case "FAC_2_2":
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(2, res.data.list[i]);
            } else {
              GetEqpGlrChartInfo1(2, res.data.list[i]);
            }
            break;
          case "FAC_2_3":
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(3, res.data.list[i]);
            } else {
              GetEqpGlrChartInfo1(3, res.data.list[i]);
            }
            break;
        }
      }
    } else {
      if (fac.length == 2) {
        fac = [""].concat(fac);
      }
      for (let i = 0; i < fac.length; i++) {
        console.log(fac[i]);
        switch (fac[i]) {
          case "":
            facName.value = "ALL";
            chart_size = 24 / fac.length;
            table_size = 24 / fac.length;
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(0, "");
            } else {
              GetEqpGlrChartInfo1(0, "");
            }
            break;
          case "CZHY-A":
            facName1.value = "CZHY-A";
            chart1_size = 24 / fac.length;
            table1_size = 24 / fac.length;
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(1, fac[i]);
            } else {
              GetEqpGlrChartInfo1(1, fac[i]);
            }
            break;
          case "CZHY-B":
            facName1.value = "CZHY-B";
            chart1_size = 24 / fac.length;
            table1_size = 24 / fac.length;
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(2, fac[i]);
            } else {
              GetEqpGlrChartInfo1(2, fac[i]);
            }
            break;
          case "CZHY-C":
            facName1.value = "CZHY-C";
            chart1_size = 24 / fac.length;
            table1_size = 24 / fac.length;
            if (searchMode.value == "OEE") {
              GetEqpOeeChartInfo1(2, fac[i]);
            } else {
              GetEqpGlrChartInfo1(2, fac[i]);
            }
            break;
        }
      }
    }
    recalculate();
  });
};
const GetEqpFacId1 = () => {
  if (startTime.value == null || endTime.value == null) {
    CNotification.openWarning(t("tb_menu_pe_setime"));
    return;
  }
  if(facId.value == '' || facId.value==null){
    CNotification.openWarning(t("eqpfactory_not_null"));
    return;
  }
  let reqData = {
    eqpType: eqpType.value,
    modelId: modelId.value,
    facId: facId.value,
  };
  request({
    method: "get",
    url: GetEqpFacId,
    reqData,
  }).then((res) => {
    // console.log(res);
    chart_size = 0;
    table_size = 0;
    chart1_size = 0;
    table1_size = 0;
    chart2_size = 0;
    table2_size = 0;
    table3_size = 0;
    table3_size = 0;
    chart4_size = 0;
    table4_size = 0;
    let fac = [];
    if(!res.data){
      CNotification.openWarning(t("tb_enter_eqp_workstation"));
      return
    }
    for (let i = 0; i < res.data.list.length; i++) {
      if (res.data.list[i].indexOf("CZHY-A") != -1 && fac.indexOf("CZHY-A") == -1) {
        fac.push("CZHY-A");
      }
      if (res.data.list[i].indexOf("CZHY-B") != -1 && fac.indexOf("CZHY-B") == -1) {
        fac.push("CZHY-B");
      }
      if (res.data.list[i].indexOf("CZHY-C") != -1 && fac.indexOf("CZHY-C") == -1) {
        fac.push("CZHY-C");
      }
      else{
      //  oeeReportInChart.value.oee_charts = [];
        CNotification.openWarning(t("tb_menu_noqu_data"));
        // return
      }
    }
    oeeReportInChart.value = [];
    //根据厂别将数据放到CHART中
    for (let i = 0; i < fac.length; i++) {
      // console.log(fac[i]);
      oeeReportInChart.value.push({
        facName: fac[i],
        eqpType: eqpType.value,
        modelId: modelId.value,
        startTime: startTime.value,
        endTime: endTime.value,
        oee_table: [],
        resize_table: false,
        oee_header: [],
        oee_chart_data: [10, 20, 30, 40, 50, 60],
      });

       GetEqpOeeChartInfo1(i, fac[i]);
    }
    console.log("oeeReportInChart",oeeReportInChart.value);
    if (oeeReportInChart.value.length == 0) {
      oeeReportInChart.value = [
        {
          facName: "",
          eqpType:"",
          modelId:"",
          startTime:"",
          endTime:"",
          oee_table: [],
          resize_table: false,
          oee_header: [],
          oee_chart_data: [],
          oee_chart_color: [],
          selected: false,
        },
      ];
    }
    recalculate();
  });
};
const GetEqpOeeChartInfo1 = (index, fac_id) => {
   if(eqpType.value==""){
    CNotification.openWarning(t("tb_enter_eqp_workstation"));
    return;
  }
  //放置数据
  let reqData = {
    eqpType: eqpType.value,
    modelId: modelId.value,
    startTime: startTime.value,
    endTime: endTime.value,
    facId: fac_id,
  };
  request({
    method: "get",
    url: GetEqpOeeChartInfo,
    reqData,
  }).then((res) => {
    //this.report.title.text = "Equipment OEE Summary";
    //this.report.legend.data = ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"];
    //this.report.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    //chart值
    //插入chart值
    // oeeReportInChart.value[index];
    report.value[index].series[0].data = [];
    report.value[index].color = [];
    let seriesData = ref([]);
    let chartColor = ref([]);
    if(!res.data){
      CNotification.openWarning(t("tb_menu_noqu_data"));
    return;
    }
    if (res.data.DAY.length > 0) {
      let a = 0;
      let dateTime = 0;
      for (let i = 0; i < res.data.DAY[0].INFO.length; i++) {
        let mesState = res.data.DAY[0].INFO[i].DATA_TYPE;
        if (mesState != "EQP_QTY") {
          if (mesState == "DOWNSETUP") {
            // mesState = "DT";
            chartColor.value.push("#276A7C");
          } else if (mesState == "DOWNALARM") {
            // mesState = "EL";
            chartColor.value.push("#FF0000");
          } else if (mesState == "SETUP") {
            // mesState = "ST";
            chartColor.value.push("#4D3B62");
          } else if (mesState == "PROD") {
            mesState = "OEE";
            chartColor.value.push("#008000");
          } else if (mesState == "IDLE") {
            chartColor.value.push("#ffac04");
          }
          let tempData = ref({
            name: mesState,
            value: res.data.DAY[0].INFO[i].BASE_DATA,
            selected: false,
          });
          seriesData.value.push(tempData.value);
        }
      }
      oeeReportInChart.value[index].oee_chart_data = seriesData.value;
      oeeReportInChart.value[index].oee_chart_color = chartColor.value;
      // report.value[index].series[0].data[a].selected = true;
    }
    let oeeTableTemp = ref([]);
    let oeeHeaderTemp = ref([]);
    oeeTableTemp.value = res.data.TABLE;
    for (let i = 0; i < res.data.HEADER.length; i++) {
      let headerData = {
        field: res.data.HEADER[i],
        title: res.data.HEADER[i],
        w: "120px",
      };
      oeeHeaderTemp.value.push(headerData);
    }
    oeeReportInChart.value[index].oee_header = oeeHeaderTemp.value;
    oeeReportInChart.value[index].oee_table = oeeTableTemp.value;
    // console.log('11111111111111',oeeReportInChart.value[index].oee_table)
    console.log("1111111111",oeeReportInChart.value)
  });
};
const GetEqpOeeChartInfoOld = (index, fac_id) => {
  let reqData = {
    eqpType: eqpType.value,
    modelId: modelId.value,
    startTime: startTime.value,
    endTime: endTime.value,
    facId: fac_id,
  };
  request({
    method: "get",
    url: GetEqpOeeChartInfo,
    reqData,
  }).then((res) => {
    //this.report.title.text = "Equipment OEE Summary";
    //this.report.legend.data = ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"];
    //this.report.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
    report.value[index].series[0].data = [];
    report.value[index].color = [];
    if (res.data.DAY.length > 0) {
      let a = 0;
      let dateTime = 0;
      for (let i = 0; i < res.data.DAY[0].INFO.length; i++) {
        let mesState = res.data.DAY[0].INFO[i].DATA_TYPE;

        // color:['#08C623','#fff000','#276A7C','#4D3B62','#F9AB6B','#6FBDD1','#FFFFFF','#FF0000'],
        //data: ['OEE',"IDLE","DT","ST","PM","EB","WP","ALARM"],
        if (mesState != "EQP_QTY") {
          if (mesState == "DOWNSETUP") {
            // mesState = "DT";
            report.value[index].color.push("#276A7C");
          } else if (mesState == "DOWNALARM") {
            // mesState = "EL";
            report.value[index].color.push("#FF0000");
          } else if (mesState == "SETUP") {
            // mesState = "ST";
            report.value[index].color.push("#4D3B62");
          } else if (mesState == "PROD") {
            mesState = "OEE";
            report.value[index].color.push("#008000");
          } else if (mesState == "IDLE") {
            report.value[index].color.push("#ffac04");
          }
          report.value[index].series[0].data.push({
            name: mesState,
            value: res.data.DAY[0].INFO[i].BASE_DATA,
            selected: false,
          });

          if (res.data.DAY[0].INFO[i].BASE_DATA > dateTime) {
            a = report.value[index].series[0].data.length - 1;
            dateTime = res.data.DAY[0].INFO[i].BASE_DATA;
          }
        }
      }
      report.value[index].series[0].data[a].selected = true;
    }
    if (index == 0) {
      oee_table.value = res.data.TABLE;
      oee_header.value = [];
      for (let i = 0; i < res.data.HEADER.length; i++) {
        oee_header.value.push({
          p: res.data.HEADER[i],
          l: res.data.HEADER[i],
          w: "120px",
        });
      }
    }
    if (index == 1) {
      oee1_table.value = res.data.TABLE;
      oee1_header.value = [];
      for (let i = 0; i < res.data.HEADER.length; i++) {
        oee1_header.value.push({
          p: res.data.HEADER[i],
          l: res.data.HEADER[i],
          w: "120px",
        });
      }
    }
    if (index == 2) {
      oee2_table.value = res.data.TABLE;
      oee2_header.value = [];
      for (let i = 0; i < res.data.HEADER.length; i++) {
        oee2_header.value.push({
          p: res.data.HEADER[i],
          l: res.data.HEADER[i],
          w: "120px",
        });
      }
    }
    if (index == 3) {
      oee3_table.value = res.data.TABLE;
      oee3_header.value = [];
      for (let i = 0; i < res.data.HEADER.length; i++) {
        oee3_header.value.push({
          p: res.data.HEADER[i],
          l: res.data.HEADER[i],
          w: "120px",
        });
      }
    }
    if (index == 4) {
      oee4_table.value = res.data.TABLE;
      oee4_header.value = [];
      for (let i = 0; i < res.data.HEADER.length; i++) {
        oee4_header.value.push({
          p: res.data.HEADER[i],
          l: res.data.HEADER[i],
          w: "120px",
        });
      }
    }
  });
};

const GetEqpGlrChartInfo1 = (index, fac_id) => {
  let reqData = {
    eqpType: eqpType.value,
    modelId: modelId.value,
    facId: fac_id,
    dateTime: new Date().toLocaleDateString().split("/").join("-"),
  };
  request({
    method: "get",
    url: GetEqpGlrChartInfo,
    reqData,
  }).then((res) => {
    report.value[index].series[0].data = [];
    report.value[index].color = [];
    if (res.data.DAY.length > 0) {
      let a = 0;
      let dateTime = 0;
      for (let i = 0; i < res.data.DAY.length; i++) {
        let mesState = res.data.DAY[i].MES_STATE;
        if (mesState != "EQP_QTY") {
          if (mesState == "DT") {
            report.value[index].color.push("#276A7C");
          } else if (mesState == "EL") {
            report.value[index].color.push("#000000");
          } else if (mesState == "ST") {
            report.value[index].color.push("#4D3B62");
          } else if (mesState == "GLR") {
            report.value[index].color.push("#008000");
          } else if (mesState == "EB") {
            report.value[index].color.push("#6FBDD1");
          } else if (mesState == "WP" || mesState == "DOWN") {
            report.value[index].color.push("#FF0000");
          } else if (mesState == "IDLE") {
            report.value[index].color.push("#ffac04");
          } else if (mesState == "PM") {
            report.value[index].color.push("#f97480");
          }
          if (res.data.DAY[i].TOTAL_TIME > dateTime) {
            a = i;
            dateTime = res.data.DAY[i].TOTAL_TIME;
          }
          report.value[index].series[0].data.push({
            name: mesState,
            value: res.data.DAY[i].TOTAL_TIME,
            selected: false,
          });
        }
      }
      report.value[index].series[0].data[a].selected = true;
    }
    if (
      res.data.TABLE.length > 0 &&
      res.data.TABLE[res.data.TABLE.length - 1].MES_STATE == "OEE"
    ) {
      res.data.TABLE.pop();
    }
    if (index == 0) {
      oee_table.value = res.data.TABLE;
      oee_header.value = glr_header.value;
    }
    if (index == 1) {
      oee1_table.value = res.data.TABLE;
      oee1_header.value = glr_header.value;
    }
    if (index == 2) {
      oee2_table.value = res.data.TABLE;
      oee2_header.value = glr_header.value;
    }
    if (index == 3) {
      oee3_table.value = res.TABLE;
      oee3_header.value = glr_header.value;
    }
    if (index == 4) {
      oee4_table.value = res.data.TABLE;
      oee4_header.value = glr_header.value;
    }
  });
};
//导出
const GetEqpHist1 = () => {
  let reqData = {
    eqpType: eqpType.value,
    modelId: modelId.value,
    startTime: startTime.value,
    endTime: endTime.value,
    facId: facId.value,
  };
  request({
    method: "get",
    url: GetEqpHist,
    reqData,
  }).then((res) => {
    eqp_hist.value = res.data;
    GTable.value.setCurrentRow(res.data[0]);
    GTable.value.exportData({
      type: "csv",
      data: res.data,
    });
  });
};
const recalculate = () => {};
const IntentActivity = () => {};
const openDetailDialog = () => {
  GetOeeEqpStateHist1();
};
//设备列表
const GetOeeEqpStateHist1 = () => {
  console.log(modelId.value);
  oee_state_hist.value = [];
  let reqData = {
    eqpType: eqpType.value,
    startTime: startTime.value,
    endTime: endTime.value,
    facId: fac_id.value,
    modelId: modelId.value,
  };
  request({
    method: "get",
    url: GetOeeEqpStateHist,
    reqData,
  }).then((res) => {
    oee_state_hist.value = res.data;
  });
};
// const StartIntentStateBoard = (fac_id) => {
//   this.route.push({
//     path: "/EptEqpStateBoard",
//     query: { eqpType: eqpType.value, modelId: modelId.value, facId: fac_id.value },
//   });
// };
const exportData = () => {
  xTable.value.exportData({
    type: "csv",
    data: oee_state_hist.value,
  });
};
</script>
  
<template>
  <!-- 设备OEE查询 -->
  <div class="efficiency-container" style="min-height: 840px">
    <div class="efficiency-cont-search" style="margin-top: 10px">
      <el-row :gutter="10">
        <div
          class="grid-content"
          style="margin: 0px 0px 10px 0px; min-width: 350px"
        >
          <div style="min-width: 150px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_eqpfactory:")
            }}</el-link>
            <!--            <div style="margin:0 10px 0 10px">{{t('tb_menu_eqpfactory:')}}</div>-->

            <fac
              v-model="facId"
              clearable
              :placeholder="please_choose"
              @change="initComboEqpType"
            >
            </fac>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_eqpstation")
            }}</el-link>

            <el-select
              v-model="eqpType"
              @change="initComboEqpModel"
              style="margin-right: 10px"
              clearable
              :placeholder="t('please_choose')"
            >
              <el-option
                v-for="(item, index) in eqpTypeList"
                :key="index"
                :label="item"
                :value="item"
              >
              </el-option>
            </el-select>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_eqpmodel:")
            }}</el-link>

            <el-select
              v-model="modelId"
              :modelId="modelId"
              clearable
              :placeholder="t('please_choose')"
              style="margin-right: 10px"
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
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_Functiontype")
            }}</el-link>

            <el-select
              v-model="searchMode"
              :placeholder="t('please_choose')"
              style="margin-right: 10px"
            >
              <el-option
                v-for="item in allSearchMode"
                :key="item"
                :label="item"
                :value="item"
              >
              </el-option>
            </el-select>
          </div>

          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_Startdate1")
            }}</el-link>
            <el-date-picker
              v-model="startTime"
              type="date"
              style="width: 150px; margin-right: 10px"
              :picker-options="pickerOptions"
              :disabled="searchMode == 'GLR'"
              :placeholder="t('tg_choose_date')"
            >
            </el-date-picker>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_Enddate1")
            }}</el-link>
            <el-date-picker
              v-model="endTime"
              type="date"
              style="width: 150px; margin-right: 10px"
              :picker-options="pickerOptions"
              :disabled="searchMode == 'GLR'"
              :placeholder="t('tg_choose_date')"
            >
            </el-date-picker>
          </div>
          <div style="min-width: 180px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              t("tb_menu_querytype")
            }}</el-link>
            <el-radio-group v-model="searchType" style="margin: 0 20px 0 0">
              <!--                                <el-radio label="area" size="small">区域</el-radio>-->
              <el-radio label="fac" size="medium">{{
                t("tb_eqplv_facid")
              }}</el-radio>
            </el-radio-group>
          </div>
          <div
            style="
              min-width: 150px;
              display: inline-block;
              margin-right: 10px;
              margin-top: 10px;
            "
          >
            <vxe-button
              status="success"
              size="small"
              :style="self_vxeBtn"
              style="margin-left: 10px"
              @click="GetChartInfo"
              >{{ t("btn_strip_uploadFailHist_query") }}</vxe-button
            >
            <vxe-button
              status="warning"
              size="small"
              :style="self_vxeBtn"
              style="margin-left: 10px"
              @click="GetEqpHist1"
              >{{ t("tb_menu_dataexport") }}
            </vxe-button>
          </div>
          <div style="float: right; margin: 0 auto; line-height: 50px">
            <el-tag
              type="info"
              effect="dark"
              color="#008000"
              size="mini"
              :hit="false"
              style="
                margin-right: 10px;
                padding: 0 15px;
                height: 25px;
                line-height: 25px;
              "
              >OEE
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#ffac04"
              size="mini"
              :hit="false"
              style="
                margin-right: 10px;
                padding: 0 15px;
                height: 25px;
                line-height: 25px;
              "
              >IDLE
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#4d3b62"
              size="mini"
              :hit="false"
              style="
                margin-right: 10px;
                padding: 0 10px;
                height: 25px;
                line-height: 25px;
              "
              >SETUP
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#276a7c"
              size="mini"
              :hit="false"
              style="margin-right: 10px; height: 25px; line-height: 25px"
              >DOWNSETUP
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#ff0000"
              size="mini"
              :hit="false"
              style="height: 25px; line-height: 25px"
              >DOWNALARM
            </el-tag>
          </div>
        </div>
      </el-row>
    </div>
    <el-row ref="oee_charts">
      <el-col
        :gutter="6"
        class="c_body"
        :span="24"
        style="min-width: 350px"
        v-for="(item, index) in oeeReportInChart"
        :key="index"
      >
                     <!--              :span="chart_size" style="min-width:350px">-->
        <EptEqpOeeChartModel :oeeReportData="item"></EptEqpOeeChartModel>
                 </el-col>
               </el-row>
             
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table ref="GTable" style="display: none" :data="eqp_hist"
        ><!--用于导出数据用，不参与页面显示-->
        <vxe-table-column
          align="center"
          field="EQP_TYPE"
          :title="t('tb_eqp_type_kind')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="MODEL_ID"
          :title="t('tb_addeqp_modelid')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EQP_ID"
          :title="t('frm_item_eqpId')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="FAC_ID"
          :title="t('tb_menu_eqpfactory1')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="AREA_ID"
          :title="t('tb_menu_AREAID')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EQP_STATE"
          :title="t('tb_eqp_state')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="CONTROL_STATE"
          :title="t('tb_menu_CONTROLSTATE')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="RECIPE_ID"
          :title="t('tb_menu_recipeid1')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="PROD_TYPE"
          :title="t('tb_menu_producttype')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="LOT_ID"
          title="LOT"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="OEE"
          title="OEE"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EVENT_NAME"
          :title="t('tb_event_name')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EVENT_TIME"
          :title="t('tb_event_time')"
          :minWidth="200"
        ></vxe-table-column>
      </vxe-table>
    </el-col>
  </div>
</template>

  <style lang="scss" scoped>
.oee {
  &-container {
    min-width: 1080px;
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }

  &-cont-chart {
    margin: 10px 0;
    min-height: 100%;
  }

  &-cont-table {
    height: 100%;
  }
}

.c_body {
  border: 2px solid #b7b4e6;
  margin: 0px 0px 0px 0px;
}
.efficiency-container{
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.EQP-range {
  margin-right: 0px;
  margin-left: 0px;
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
  color: #333;
  height: 40px !important;
  line-height: 40px;
}

.EQPState {
  padding-bottom: 40px;
  border-top: 5px double #000;
  padding-top: 30px;

  .el-col .el-row {
    border: 1px solid #000;
    height: 30px;
  }

  .el-col {
    margin: 5px;
  }
}

.EQP-range {
  margin-right: 0px;
  margin-left: 0px;
}

.eqp-size {
  height: 100%;
  font-size: 15px;
}

/*.eqp-color{*/
/*    background: red;*/
/*}*/
body > .el-container {
  height: 260px;
}
</style>
  