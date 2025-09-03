<!-- 产出报表分析 -->
<template>
  <el-container
      style="height: 100%; display: flex; padding: 0" class="elContainer"
  >
    <el-header
        style="
        height: 90px;
        background-color: #f0f0f0;
        float: left;
        padding: 0;
        text-align: left;
        line-height: normal;
      "
    >
      <vxe-form class="dashboard-container" ref="searchForm" :data="searchForm">
          <vxe-form-item :title="t('tb_menu_Statisticstype')">
            <el-select
                size="small"
                v-model="TypeList.reportType"
                clearable
                :placeholder="t('please_choose')"
            >
              <el-option
                  v-for="(item, index) in reportTypeList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
              >
              </el-option>
            </el-select>
          </vxe-form-item>
          <vxe-form-item
              :title="t('tb_eqp_type_kind')"
              field="EQP_TYPE"
          >
            <template v-slot>
              <eqp-type
                  v-model="eqpType"
                  :placeholder="t('please_choose')"
                  clearable
              >
              </eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="t('tb_menu_Shift:')">
            <el-select
                size="small"
                v-model="TypeList.shiftType"
                clearable
                :placeholder="t('please_choose')"
                style="width: 100px"
                :disabled="isShowShift"
            >
              <el-option
                  v-for="(item, index) in shiftTypeList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
              >
              </el-option>
            </el-select>
          </vxe-form-item>
          <vxe-form-item :title="t('tb_menu_startandendtime')">
            <el-date-picker
                v-model="date_range"
                size="small"
                type="daterange"
                :range-separator="'至'"
                :start-placeholder="t('tb_menu_startdate')"
                :end-placeholder="t('tb_menu_enddate')"
                align="right"
            >
            </el-date-picker>
          </vxe-form-item>
          <vxe-form-item :title="t('tb_menu_Datetype')">
            <el-radio-group
                v-model="cycle"
                @change="elDataTypeChange"
                style="margin: 0px 10px 0px 10px"
            >
              <el-radio :label="1" size="mini">{{ "日" }}</el-radio>
              <el-radio :label="2" size="mini">{{ "周" }}</el-radio>
              <el-radio :label="3" size="mini">{{
                  "月"
                }}</el-radio>
              <el-radio :label="4" size="mini"> {{ "年" }}</el-radio>
            </el-radio-group></vxe-form-item
          >

          <vxe-form-item>
            <vxe-button
                status="success"
                size="small"
                :style="self_vxeBtn"
                style="margin: 10px"
                @click="getOutData"
            >{{ "查询" }}</vxe-button
            >
            <vxe-button
                status="warning"
                size="small"
                :style="self_vxeBtn"
                style="margin: 10px"
                @click="exportData"
            >{{ "数据导出" }}
            </vxe-button>
          </vxe-form-item>
      </vxe-form>
    </el-header>
<!--    <el-main style="padding: 4">-->
      <el-container style="height: 100%">
        <el-header
            style="
            height: 50px;
            font-size: 30px;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 0;
          "
        >{{ "产出图" }}</el-header
        >
        <el-main style="padding: 0">
          <el-container style="height: 100%" >
            <el-header
                style="height: 250px; background-color: #f0f0f0; padding: 0"
            >
              <VChart
                  class="VChart"
                  style="
                  width: 100% !important;
                  height: 300px;
                  margin: -30px 0 -20px -30px;
                "
                  :autoresize="true"
                  :options="outchartdata"
              ></VChart
              ></el-header>
            <el-main
                style="height: 100%; background-color: #f0f0f0; padding: 0"
            >
              <vxe-table
                  border
                  stripe
                  resizable
                  keep-source
                  height="100%"
                  ref="xTable"
                  :toolbar="{
                  id: 'toolbarMenu',
                  refresh: true,
                  export: true,
                  zoom: true,
                }"
                  :data="out_table"
              >
                <vxe-table-column
                    align="center"
                    v-for="(item, pos) in out_header"
                    :minWidth="pos == 0 ? '100px' : '80px'"
                    :field="item.value"
                    :title="item.i18n"
                    :key="pos"
                ></vxe-table-column> </vxe-table
              ></el-main>
            <el-footer
                style="background-color: #f0f0f0; padding: 0; height: 50px"
            >
              <vxe-pager
                  style="height: 40px"
                  :current-page="tablePage.Page"
                  :page-size="tablePage.Size"
                  :total="tablePage.totalResult"
                  @page-change="handlePageChange"
                  :layouts="[
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'FullJump',
                  'Sizes',
                  'Total',
                ]"
              >
              </vxe-pager
              ></el-footer>
          </el-container>
        </el-main>
      </el-container>
<!--    </el-main>-->
  </el-container>
</template>

<script setup>
import EqpType from "../../select/eqpType/index.vue";
import { request, Auth } from "@lcp/xrenderer/utils/index.js";
import {GetCheckFailReport, GetEqpType, GetOutPutData, GetOutSumData} from "../../api.js";
import VChart from "../../echarts.vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
const { t } = I18n.useTranslate();
import {ref} from "vue";


const searchForm = ref({
  eqpType: "",
});
const EptOutPutReport_REPORT_TYPE =
    import.meta.env.MODE === "production"
        ? new Date()
        : new Date(2021, 1, 1, 10, 10);
const date_range = ref([EptOutPutReport_REPORT_TYPE, new Date()]);
const self_vxeBtn = ref({
  height: "30px",
});
const TypeList = ref({
  reportType: EptOutPutReport_REPORT_TYPE.value, //'',
  dateType: "",
  outdateType: "",
  shiftType: "",
});
const reportTypeList = ref([
  { label: "区域产出", value: "output" },
  { label: "出货量", value: "outcount" },
]);
const eqpType=ref("");
const eqpTypeList = ref([]);
const dateTypeList = ref([
  { label: "年出货量", value: "year" },
  { label: "月出货量", value: "month" },
  { label: "周出货量", value: "week" },
  { label: "日别出货量", value: "day" },
]);
const outdateTypeList = ref([
  { label: "年产出量", value: "year" },
  { label: "月产出量", value: "month" },
  { label: "周出货量", value: "week" },
  { label: "日产出量", value: "day" },
]);
const shiftTypeList = ref([
  {
    label: "白班",
    value: "白班",
  },
  {
    label: "夜班",
    value: "夜班",
  },
]);
const isShowType = ref(false);
const isShowDate = ref(false);
const isShowOutDate = ref(false);
const isShowShift = ref(false);
const outdata = ref("");
const cycle = ref(1);
const elDateType = ref("day");
const out_table = ref([]);
const out_header = ref([]);
const exportDatas = ref([]);
const out_x = ref([]);
const out_y = ref([]);
//echart产出图表
const outchartdata = ref({
  color: ["#FF0000"],
  grid: {
    right: 0,
    x: 100,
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
    axisLabel: {
      formatter: "{value}KK",
    },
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
const tablePage = ref({ //分页器
  Page: 1,
  Size: 10,
  totalResult: 0,
});

// const initComboEqpType = () => {
//   request({
//     method: "get",
//     url: GetEqpType,
//   }).then((res) => {
//     eqpTypeList.value = res;
//   });
// };
//
// initComboEqpType();

const elDataTypeChange = () => {
  switch (cycle.value) {
    case 4:
      elDateType.value = "year";
      break;
    case 3:
      elDateType.value = "month";
      break;
    case 2:
      elDateType.value = "week";
      break;
    case 1:
      elDateType.value = "day";
      break;
  }
};

const getOutData = () => {
  if (TypeList.value.reportType == "") {
    this.showTip("请选择统计类型");
    return;
  }

  if (datevalue.value == "") {
    this.showTip("请选择起止日期");
    return;
  }

  let type = TypeList.value.reportType;
  let cycle = elDateType.value;
  let eqptype = eqpType.value;
  let shift = TypeList.value.shiftType;
  let starttime = "2021-10-10"; //this.datevalue[0].Format("yyyy-MM-dd 00:00:00");
  let endtime = "2023-08-10"; //this.datevalue[1].Format("yyyy-MM-dd 00:00:00");

  out_x.value = [];
  out_y.value = [];
  let currentPage = tablePage.value.Page;
  let pageSize = tablePage.value.Size;
  let pageStart = (currentPage - 1) * pageSize;
  let pageEnd = pageStart + pageSize;
  if (type == "output") {
    if (TypeList.value.eqpType == "") {
      this.showTip("请选择设备工站");
      return;
    }
    request({
      method: "get",
      url: GetOutPutData,
      "reqData": {
        starttime: "2021-10-10", //this.date_range[0], //与后台方法参数名保持一致
        endtime : "2023-08-10", //this.date_range[1],
        cycle : elDateType.value,
        eqpType : searchForm.value.eqpType,
        shift : TypeList.value.shiftType,
      },
    }).then((res) => {
      // if (res.data.length === 0) {
      //   this.$show.not_find_data();
      // }
      exportDatas.value = res;
      out_table.value = res.slice(pageStart, pageEnd);
      tablePage.value.totalResult = res.length;
      out_header.value = [
        {
          value: "STEP",
          i18n: "工步",
        },
        { value: "EQP_TYPE", i18n: "设备工站" },
        { value: "DATES", i18n: "时间段" },
        { value: "SHIFT", i18n: "班次：" },
        { value: "QTY", i18n: "数量" },
      ];
      for (var i = 0; i < res.length; i++) {
        out_y.value.push((res[i]["QTY"] / 1000000).toFixed(2));
        out_x.value.push(res[i]["DATES"] + res[i]["SHIFT"]);
      }
      out_x.value = out_x.value.reverse().slice(0, 7).reverse();
      out_y.value = out_y.value.reverse().slice(0, 7).reverse();

      outchartdata.value.xAxis["res"] = out_x.value;
      outchartdata.value.series.forEach((item) => {
        item.data = out_y.value;
      });
    });
  }

  if (type == "outcount") {
    request({
      method: "get",
      url: GetOutSumData,
      "reqData": {
        starttime: "2021-10-10", //this.date_range[0], //与后台方法参数名保持一致
        endtime : "2023-08-10", //this.date_range[1],
        cycle : elDateType.value,
      },
    }).then((res) => {
      // if (res.data.length === 0) {
      //   this.$show.not_find_data();
      // }
      exportDatas.value = res;
      out_table.value = res.slice(pageStart, pageEnd);
      tablePage.value.totalResult = res.length;
      out_header.value = [
        { value: "QTY", i18n: "数量" },
        { value: "DATES", i18n: "时间段" },
      ];
      for (var i = 0; i < res.length; i++) {
        out_y.value.push((res[i]["QTY"] / 1000000).toFixed(2));
        out_x.value.push(res[i]["DATES"]);
      }
      out_x.value = out_x.value.reverse().slice(0, 7).reverse();
      out_y.value = out_y.value.reverse().slice(0, 7).reverse();
      outchartdata.value.xAxis["data"] = out_x.value;
      outchartdata.value.series.forEach((item) => {
        item.data = out_y.value;
      });
    });
  }
};

const exportData = () =>{
  if (exportDatas.value === []) {
    this.$show.openWarning("无数据，不可导出!");
    return;
  }
  this.$refs.xTable.exportData({
    type: "csv",
    data: exportDatas.value,
  });
};

const showTip = (msg) => {
  this.$message({
    message: msg,
    type: "warning",
  });
};

const handlePageChange = ({ currentPage, pageSize }) => {
  tablePage.value.Page = currentPage;
  tablePage.value.Size = pageSize;
  getOutData();
};

const datevalue = ref({
  handler(newVal, oldVal) {
    console.log(newVal[0].Format("yyyy-MM-dd 00：00：00"));
  },
});


  // watch: {
  //   "TypeList.reportType": {
  //     handler(newVal, oldVal) {
  //       if (newVal == "output") {
  //         this.isShowType = false;
  //         this.isShowDate = true;
  //         this.isShowOutDate = false;
  //         this.isShowShift = false;
  //       } else {
  //         this.isShowType = true;
  //         this.isShowDate = false;
  //         this.isShowOutDate = true;
  //         this.isShowShift = true;
  //       }
  //     },
  //   },
  //
  //   datevalue: {
  //     handler(newVal, oldVal) {
  //       console.log(newVal[0].Format("yyyy-MM-dd 00：00：00"));
  //     },
  //   },
  // },

</script>

<style lang="scss" scoped>
.elContainer {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.dashboard-container{
  color: var(--el-text-color-regular);
  background: var(--el-bg-color);
}

.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  block-size: auto;
  font-size: 30px;
}
.el-main {
  padding: 5px;
}
</style>
