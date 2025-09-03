<template>
  <!-- 异常卡控报表 -->
  <div class="dashboard-container">
    <div>
      <vxe-form class="dashboard-container" :data="searchForm">
        <vxe-form-item :title="t('factory')" field="FAC_ID">
          <template v-slot>
            <fac v-model="searchForm.facId" :placeholder="t('please_choose')">
            </fac>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_eqp_type_kind')" field="EQP_TYPE">
          <template v-slot>
            <eqp-type
                v-model="searchForm.eqpType"
                :placeholder="t('please_choose')"
                @change="initComboEqpModel"
                clearable
            >
            </eqp-type>
<!--            <vxe-select-->
<!--                v-model="searchForm.eqpType"-->
<!--                :placeholder="t('please_choose')"-->
<!--                clearable-->
<!--                @change="initComboEqpModel"-->
<!--                @clear="eqpTypeClear"-->
<!--            >-->
<!--              <vxe-option-->
<!--                  v-for="(item, index) in allEqpType"-->
<!--                  :key="index"-->
<!--                  :value="item"-->
<!--                  :label="item"-->
<!--              ></vxe-option>-->
<!--            </vxe-select>-->
            <!--            <eqp-type-->
            <!--                v-model="searchForm.eqpType"-->
            <!--                :placeholder="'请选择'"-->
            <!--                clearable-->
            <!--                @change="initComboEqpModel"-->
            <!--            ></eqp-type>-->
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_model_id')" field="MODEL_ID">
          <template v-slot>
            <eqp-model
                ref="eqpModel"
                v-model="searchForm.modelId"
                :placeholder="t('please_choose')"
                clearable
            ></eqp-model>
          </template>
        </vxe-form-item>

        <vxe-form-item :title="t('frm_item_strip_original_dateRange')">
          <el-date-picker
              v-model="date_range"
              size="small"
              type="daterange"
              :picker-options="pickerOptions"
              :title="t('date_picker_to')"
              :start-placeholder="t('tb_menu_startandendtime')"
              :end-placeholder="t('tb_menu_enddate')"
              align="right"
          >
          </el-date-picker>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button
              status="success"
              size="small"
              :style="self_vxeBtn"
              style="margin-left: 10px"
              v-on:click="CheckReportSearch()"
          >{{ t('frm_item_query') }}
          </vxe-button>
          <vxe-button
              status="warning"
              size="small"
              :style="self_vxeBtn"
              style="margin-left: 10px"
              @click="exportData"
          >{{ "数据导出" }}
          </vxe-button>
        </vxe-form-item>
      </vxe-form>
    </div>

    <el-container>
      <el-main style="padding: 0; height: 100%">
        <VChart
            class="VChart"
            :autoresize="true"
            :options="report"
            id="main"
            style="height: 250px"
        />
        <vxe-table
            border
            stripe
            resizable
            auto-resize
            sync-resize
            keep-source
            ref="xTable"
            size="mini"
            height="110"
            :toolbar="{
            id: 'toolbarMenu',
            refresh: true,
            export: true,
            zoom: true,
          }"
            :data="ERROR_TABLE"
        >
          <vxe-table-column
              align="center"
              v-bind:field="item"
              v-bind:title="item"
              :key="item"
              v-for="item in NAMEABNORMALNAMEXAXIS"
              :minWidth="200"
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>
    <el-container>
      <el-main style="padding: 0; height: 100%">
        <VChart
            class="VChart"
            :autoresize="true"
            :options="report1"
            id="mai1"
            style="height: 250px"
        />
        <vxe-table
            border
            resizable
            tree-config
            keep-source
            ref="xGrid"
            :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
            :data="TYPE_TABLE"
        >
          <vxe-table-column
              align="center"
              :key="item"
              v-bind:field="item"
              v-bind:title="item"
              v-for="item in CHECKFAILTYPEXAXIS"
              :min-width="100"
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table
          ref="GTable"
          style="display: none"
          :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }"
      >
        <vxe-table-column
            align="center"
            field="EQP_ID"
            :title="t('tb_strip_sum_eqpId')"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="MODEL_ID"
            :title="t('tb_model_id')"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="EQP_TYPE"
            :title="t('tb_eqp_type_kind')"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="ABNORMAL_DESC"
            :title="t('tb_menu_alarmpara1')"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="ABNORMAL_MSG"
            :title="t('tb_alarm_text')"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="ABNORMAL_ID"
            :title="t('tb_alarm_id')"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="LOT_ID"
            title="LOT_ID"
            :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
            align="center"
            field="EVENT_TIME"
            :title="t('tb_wafer_history_eventTime')"
            :minWidth="200"
        ></vxe-table-column> </vxe-table
      ><!--用于导出数据用，不参与页面显示-->
    </el-col>
    <!--ConfigUpdate-->
    <el-row style="margin-bottom: 30px" :gutter="20"> </el-row>
  </div>
</template>

<script setup>
import Fac from "../../select/facId/index.vue";
import EqpType from "../../select/eqpType/index.vue";
import EqpModel from "../../select/eqpModel/index.vue";
import {onMounted, ref} from "vue";
import {
  GetAllEqpType,
  GetCheckFailNameInfoList,
  GetCheckFailReport,
  GetEqpCountReport,
  GetEqpType,
  GetOutPutData
} from "../../api.js";
import { request, Auth } from "@lcp/xrenderer/utils/index.js";
import VChart from "../../echarts.vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
const { t } = I18n.useTranslate();

const searchForm = ref({
  facId: "",
  eqpType: "",
  modelId: "",
});
const allEqpType = ref([]);
const NAMEABNORMALNAMEXAXIS = ref([]);
const NAMEABNORMALIDYAXIS = ref([]);
const CHECKFAILTYPEXAXIS = ref([]);
const CHECKFAILTYPEYAXIS = ref([]);
const ERROR_TABLE = ref([]);
const TYPE_TABLE = ref([]);
const GTable = ref([]);
const report = ref({
  color: ["#FF0000"],
  // backgroundColor: '#E2F6FF',
  grid: {
    left: "3%",
    right: "1%",
    top: 20,
    bottom: 30,
    // bottom:110
  },
  xAxis: [
    {
      type: "category",
      data: [],
      splitLine: {
        show: true,
        lineStyle: {
          color: "#DDD",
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
          color: "#DDD",
          width: 1,
          type: "dashed", //soliddashed
        },
      },
    },
  ],
  series: [
    {
      data: [],
      type: "bar",
      barWidth: 25,
      label: {
        show: true,
        position: "top",
      },
      // itemStyle: {
      //     normal: {
      //         //这里是重点
      //         color: function(params) {
      //             //注意，如果颜色太少的话，后面颜色不会自动循环，最好多定义几个颜色
      //             var colorList = ['#FF0000','#FF9900','#FFFF00','#00FF00','#00FF66','#0000FF','#CC00FF','#996666','#66FFFF','#FF0066','#FFAC14','#32FFC9','#c23531','#2f4554', '#61a0a8', '#d48265', '#91c7ae','#749f83', '#ca8622'];
      //             return colorList[params.dataIndex]
      //         }
      //     }
      // }
    },
  ],
});
const report1 = ref({
  color: ["#FF0000"],
  // backgroundColor: '#ffffff',
  grid: {
    left: "3%",
    right: "1%",
    top: 20,
    bottom: 30,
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
      data: [],
      type: "bar",
      barWidth: 25,
      label: {
        show: true,
        position: "top",
      },
    },
  ],
});
const eqpModel=ref("");
const eqpType=ref("");
const fac=ref("");
const pickerOptions = ref({  shortcuts: [
    {
      text: "最近一周",
      onClick(picker) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
        picker.$emit("pick", [start, end]);
      },
    },
    {
      text: "最近一个月",
      onClick(picker) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
        picker.$emit("pick", [start, end]);
      },
    },
    {
      text: "最近三个月",
      onClick(picker) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
        picker.$emit("pick", [start, end]);
      },
    },
  ],});
const self_vxeBtn = ref({height: "33px",});
const currentYear = new Date().getFullYear();
const date_range = ref([new Date(currentYear - 1, 0, 1, 10, 10), new Date()]);
// const components = ref({fac,
//   eqpType,
//   eqpModel,
//   VChart,});

onMounted (() => {
  CheckReportSearch();

}) ;
// //初始化设备工站
// const initComboEqpType = () => {
//   request({
//     method: "get",
//     url: GetEqpType,
//   }).then((res) => {
//     allEqpType.value = res;
//   });
// };
//
// initComboEqpType();

const initComboEqpModel = () => {
  // searchForm.value.modelId = undefined;
  if (searchForm.value.eqpType) {
    // console.log("11111111111111111",eqpModel.value)
    eqpModel.value.initComboEqpModel(searchForm.value.eqpType);
  } else {
    eqpModel.value.eqpModelList = [];
  }
};
const eqpTypeClear = () => {
  eqpModel.value.eqpModelList = [];
  //searchForm.modelId = undefined;
};
const exportData = () => {
  request({
    method: "get",
    url: GetCheckFailNameInfoList,
    "reqData": {
      starttime: getNowFormatDate(date_range.value[0].toLocaleDateString().split("/").join("-")),
      endtime : getNowFormatDate(date_range.value[1].toLocaleDateString().split("/").join("-")),
      facId : searchForm.value.facId,
      eqpType : searchForm.value.eqpType,
      modelId : searchForm.value.modelId,
    },
  }).then((res) => {
    GTable.value.setCurrentRow(res.data[0]);
    GTable.value.exportData({
      type: "csv",
      data: res.data,
    });
  });
  // console.log(
  //     "时间",
  //     this.date_range[0].Format("yyyy-MM-dd"),
  //     this.date_range[1].Format("yyyy-MM-dd")
  // );
};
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
const CheckReportSearch = () => {
  if (date_range.value.length > 0) {
    request({
      method: "get",
      url: GetCheckFailReport,
      "reqData": {
        starttime: getNowFormatDate(date_range.value[0].toLocaleDateString().split("/").join("-")),
        endtime: getNowFormatDate(date_range.value[1].toLocaleDateString().split("/").join("-")),
        facId : searchForm.value.facId,
        eqpType : searchForm.value.eqpType,
        modelId : searchForm.value.modelId,
      },
    }).then((res) => {
      report.value.xAxis[0].data = res.data.NAMEABNORMALNAMEXAXIS;
      report.value.series[0].data = NAMEABNORMALIDYAXIS.value =
          res.data.NAMEABNORMALIDYAXIS;
      NAMEABNORMALNAMEXAXIS.value = res.data.ids;
      ERROR_TABLE.value = res.data.ERROR_TABLE;
      report1.value.xAxis[0].data = res.data.CHECKFAILTYPEXAXIS;
      report1.value.series[0].data = res.data.CHECKFAILTYPEYAXIS;
      CHECKFAILTYPEXAXIS.value = res.data.CHECKFAILTYPEXAXIS;
      TYPE_TABLE.value = res.data.CHECKFAILDATA;
    });
  }
};
</script>

<style lang="scss" scoped>
.oee {
  &-container {
    /*margin: 30px;*/
    min-width: 1080px;
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
    text-align: center;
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
.VChart {
  height: 160px;
}
.el-radio-group {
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

.dashboard-container{
  color: var(--el-text-color-regular);
  background: var(--el-bg-color);
}
.vxe-table{
  color: var(--el-text-color-regular);
  background-color:var(--el-bg-color);
}
.vxe-table--header-wrapper,.vxe-header--row,.vxe-table--header{
  background-color:var(--el-bg-color);
}
.vxe-table .vxe-body--column:not(.col--ellipsis), .vxe-table .vxe-footer--column:not(.col--ellipsis), .vxe-table .vxe-header--column:not(.col--ellipsis) {
  padding: var(--table-column-padding);
}
.vxe-table .vxe-table--body-wrapper, .vxe-table .vxe-table--footer-wrapper {
  background-color: var(--theme-table-header-bg);
}
.vxe-table .vxe-body--column, .vxe-table .vxe-footer--column, .vxe-table .vxe-header--column {
  color: var(--theme-table-header-color);
}

.el-row {
  margin-bottom: 20px;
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
  text-align: center;
  height: 40px !important;
  line-height: 40px;
}

.el-aside {
  background-color: #d3dce6;
  color: #333;
  text-align: center;
  line-height: 200px;
}

.el-main {
  color: var(--el-text-color-regular);
  background: var(--el-bg-color);
  text-align: center;
  line-height: 160px;
}

body > .el-container {
  height: 260px;
  *margin-bottom: 40px;
}

/*.el-container:nth-child(5) .el-aside,*/
/*.el-container:nth-child(6) .el-aside {*/
/*    line-height: 260px;*/
/*}*/

/*.el-container:nth-child(7) .el-aside {*/
/*    line-height: 320px;*/
/*}*/
</style>
