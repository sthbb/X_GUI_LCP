<template>
  <div class="efficiency-cont">
    <el-header style="background: #e2e1e6"
      >{{ oeeReportData.facName }} EQP OEE SUMMARY</el-header
    >
    <div class="efficiency-cont-chart" style="min-width: 200px">
      <el-row :gutter="6" style="margin-top: 20px; margin-left: 10px">
        <VChart
          :autoresize="true"
          :options="oeeReport"
          id="eff_chart"
          style="height: 300px"
        />
      </el-row>
    </div>
    <div style="margin-bottom: 5px">
      <template style="display: inline-block">
        <el-button
          type="primary"
          style="margin-left: 10px"
          @click.native.prevent="
            (dialogFormVisible = true), (fac_id = 'FAC_1_1')
          "
          >{{ this.t("tg_eqp_list") }}
        </el-button>
      </template>
    </div>
    <el-dialog
      :title="this.t('tb_menu_Statusdetails')"
      v-model="dialogFormVisible"
      width="80%"
      @opened="openDetailDialog"
    >
      <vxe-button
        status="warning"
        size="small"
        :style="self_vxeBtn"
        style="margin-bottom: 20px"
        @click="GetEqpHist"
        >{{ this.t("tb_menu_dataexport") }}
      </vxe-button>
      <vxe-table
        border
        stripe
        resizable
        keep-source
        auto-resize
        class="vxetable"
        :sync-resize="resize_table"
        ref="eqp_info_table"
        height="500px"
        :data="oee_state_hist"
      >
        <vxe-table-column
          class="vxetablecol"
          align="center"
          v-for="(item, index) in oee_state_header"
          v-bind:minWidth="item.width"
          v-bind:field="item.value"
          v-bind:title="item.key"
          sortable
          :key="index"
        ></vxe-table-column>
      </vxe-table>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">{{
          this.t("btn_close")
        }}</el-button>
        <!-- <el-button type="primary" @click="dialogFormVisible = false">{{ this.t("btn_ok") }}</el-button> -->
      </div>
    </el-dialog>
    <div class="oee-cont-table">
      <!--            <vxe-toolbar refresh export/>-->
      <vxe-table
        border
        stripe
        resizable
        class="vxetable"
        keep-source
        :sync-resize="oeeReportData.resize_table"
        ref="xTable"
        :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }"
        :data="oeeReportData.oee_table"
      >
        <vxe-table-column
          class="vxetablecol"
          align="center"
          v-for="(item, pos) in oeeReportData.oee_header"
          :minWidth="pos == 0 ? '100px' : '80px'"
          :field="item.field"
          :title="item.title"
        ></vxe-table-column>
      </vxe-table>
    </div>
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table ref="GTable" style="display: none" :data="eqp_hist"
        ><!--用于导出数据用，不参与页面显示-->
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
          field="AREA_ID"
          :title="t('tb_menu_AREAID1')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="START_TIME"
          :title="t('frm_item_strip_original_startTime')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="END_TIME"
          :title="t('frm_item_strip_original_endTime')"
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
          field="IDLE"
          title="IDLE"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="SETUP"
          title="SETUP"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="DOWNALARM"
          title="DOWNALARM"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="DOWNSETUP"
          title="DOWNSETUP"
          :minWidth="200"
        ></vxe-table-column>
      </vxe-table>
    </el-col>
  </div>
</template>

<script>
import VChart from "../echarts.vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import { GetOeeEqpStateHist } from "../api";

const { I18n } = Hooks;
const { request, Auth } = Utils;

export default {
  name: "EptEqpOeeChartModel",
  components: {
    VChart,
  },
  props: {
    oeeReportData: {
      facName: String,
      eqpType: String,
      modelId: String,
      startTime: String,
      endTime: String,
      oee_table: Array,
      resize_table: Boolean,
      oee_header: Array,
      oee_chart_data: Array,
      oee_chart_color: Array,
      selected: Boolean,
    },
  },
  data() {
    return {
      oeeReport: {
        title: {
          text: "Equipment OEE Summary",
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
          data: ["OEE", "IDLE", "SETUP", "DOWNSETUP", "DOWNALARM"],
          // data: [],
          show: true,
        },
        series: [
          {
            name: "",
            type: "pie",
            radius: "70%",
            center: ["50%", "65%"],
            // data: [10, 30, 50, 60, 70, 90],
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
      resize_table: false,
      oee_state_hist: [],
      dialogFormVisible: false,
      eqp_hist: [],
      self_vxeBtn: {
        height: "33px",
        left: "94%",
      },
      oee_state_header: [
        { key: this.t("Location"), value: "POSITION", width: "75px" },
        { key: this.t("tb_addeqp_modelid"), value: "MODEL_ID", width: "125px" },
        {
          key: this.t("tb_strip_trace_eqpId"),
          value: "EQP_ID",
          width: "155px",
        },
        { key: this.t("tb_menu_AREAID1"), value: "AREA_ID", width: "125px" },
        {
          key: this.t("frm_item_strip_original_startTime"),
          value: "START_TIME",
          width: "105px",
        },
        {
          key: this.t("frm_item_strip_original_endTime"),
          value: "END_TIME",
          width: "105px",
        },
        { key: "OEE", value: "OEE", width: "85px" },
        { key: "IDLE", value: "IDLE", width: "85px" },
        { key: "SETUP", value: "SETUP", width: "85px" },
        { key: "DOWNALARM", value: "DOWNALARM", width: "100px" },
        { key: "DOWNSETUP", value: "DOWNSETUP", width: "100px" },
      ],
    };
  },
  created() {},
  watch: {
    oeeReportData: {
      handler(val, oldVal) {
        console.log("val=" + val);
        console.log("oldVal=" + oldVal);
        this.init();
      },
      deep: true, //true 深度监听
    },
  },
  setup() {
    const { t } = I18n.useTranslate();
    // let a=t("Location")
    return { t };
  },
  methods: {
    openDetailDialog() {
      console.log("openDetailDialog");
      this.GetOeeEqpStateHist();
    },
    //设备列表
    GetOeeEqpStateHist() {
      console.log("GetOeeEqpStateHist");
      this.oee_state_hist = [];
      let reqData = {
        eqpType: this.oeeReportData.eqpType,
        startTime: this.oeeReportData.startTime,
        endTime: this.oeeReportData.endTime,
        facId: this.oeeReportData.facName,
        modelId: this.oeeReportData.modelId,
      };

      request({
        method: "get",
        url: GetOeeEqpStateHist,
        reqData,
      }).then((res) => {
        console.log(res);
        this.oee_state_hist = res.data;
      });
    },
    //导出
    GetEqpHist() {
      let reqData = {
        eqpType: this.oeeReportData.eqpType,
        startTime: this.oeeReportData.startTime,
        endTime: this.oeeReportData.endTime,
        facId: this.oeeReportData.facName,
        modelId: this.oeeReportData.modelId,
      };

      request({
        method: "get",
        url: GetOeeEqpStateHist,
        reqData,
      }).then((res) => {
        this.eqp_hist = res.data;
        this.$refs.GTable.exportData({
          type: "csv",
          data: res.data,
        });
      });
    },
    StartIntentStateBoard() {},
    init() {
      console.log("init");
      console.log(this.oeeReportData.facName);
      console.log(this.oeeReportData.oee_chart_data);
      this.$nextTick(() => {
        this.oeeReport.series[0].data = [];
        this.oeeReportData.oee_chart_data.forEach((item) => {
          this.oeeReport.series[0].data.push({
            name: item.name,
            value: item.value,
            selected: item.selected,
          });

          // this.oeeReport.series[0].data.push(item.value);
        });
        this.oeeReport.color = this.oeeReportData.oee_chart_color;
        // this.oeeReport.series[0].data=this.oee_chart_data;
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.efficiency-cont {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.vxetable {
  /* background-color: var(--el-bg-color) ; */
  /* color: var(--theme-table-header-color) !important; */
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
/* ::v-deep .vxe-table .vxe-table--header-wrapper{
  color:var(--theme-table-header-color);
}
::v-deep .vxe-table--render-default.border--full .vxe-table--header-wrapper{
  background-color:var(--theme-table-header-bg);
}
.vxe-table{
  color: var(--el-text-color-regular);
  background-color:var(--el-bg-color);
}
::v-deep .vxe-table--render-default .vxe-table--body-wrapper{
  background-color: var(--el-bg-color);
}
::v-deep .vxe-table .vxe-body--column:not(.col--ellipsis), .vxe-table .vxe-footer--column:not(.col--ellipsis), .vxe-table .vxe-header--column:not(.col--ellipsis) {
    padding:calc(var(--table-column-padding) * 1px) 0 !important;
} */
</style>
