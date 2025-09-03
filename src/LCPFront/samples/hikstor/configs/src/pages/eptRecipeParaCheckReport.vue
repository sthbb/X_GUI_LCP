<script setup>
import fac from "./select/facId/index.vue";
import VChart from "./echarts.vue";
import { request, Auth } from "@lcp/xrenderer/utils/index.js";
import EqpType from "./select/eqpType/index.vue";
import EqpModel from "./select/eqpModel/index.vue";
import EqpId from "./select/eqpId/index.vue";
import { components } from "@lcp/xwidgets";
import CNotification from "@/widgets/__notification/index.js";
import { ref ,onMounted} from "vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import {
  EptAlarmReport_FAC_ID,
  EptRecipeParaCheckReport_EQP_TYPE,
  EptEqpAlarmReport_START_TIME,
} from "./global";
import{
  getRecipeNgListByRecipeId,
  getRecipeNgListByRecipeIdModelId,
  getRecipeNgListQueryByCriteria,
  getRecipeNgListInfo
} from "./api";
var clickTimeCheck = null;


const emits = defineEmits([
  "pick",
]);
const { t } = I18n.useTranslate();
const  showHeader= false;
let  facId = ref(EptAlarmReport_FAC_ID); //'',
let  eqpType= ref(EptRecipeParaCheckReport_EQP_TYPE); //'',
let  modelId= ref("");
let  eqpModel= ref("");
let  eqpId=ref("");
let  eqpId1=ref("");
let  beginTime= ref(null);
let  endTime= ref(null);
let OeeWindowSize= ref(0);
let GTable=ref([]);
let eqpTypeList= ref([]);
let  eqpModelList= ref([]);
let  eqpList= ref([]);
let  top20_table= ref([{ RECIPE_ID: "", COUNT: "" }]);
let  failParaDetailByRecipeId_table= ref([
        { RECIPE_ID: "", MODEL_ID: "", PARA_NAME: "", PARA_ID: "", COUNT: "" },
      ]);
let  failParaDetailByRecipeIdModelId_table= ref([
        { RECIPE_ID: "", MODEL_ID: "", EQP_ID: "", COUNT: "" },
      ]);
let  pickerOptions= ref({
        shortcuts: [
          {
            text: t("tb_menu_Lastweek"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              emits("pick",picker, [start, end]);
            },
          },
          {
            text: t("tb_menu_Lastmonth"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              emits("pick",picker, [start, end]);
              // picker.emits("pick", [start, end]);
            },
          },
          {
            text: t("tb_menu_Lastthreemonths"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              emits("pick",picker, [start, end]);
              // picker.emits("pick", [start, end])
            },
          },
        ],
      });
let date_range= ref([EptEqpAlarmReport_START_TIME, new Date()]);

const  report_size= 12;
let report= ref({
        title: {
          /*show:true,*/
          text: "TOP20 RECIPE PARA CHECK FAIL CHART",
          left: "center",
          top: 0,
          textStyle: {
            fontSize: 20,
            // color:'#276A7C'
            color: "#666",
          },
        },
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: [
          "#B3C0D1",
          "#276A7C",
          "#4D3B62",
          "#F9AB6B",
          "#6FBDD1",
          "#F79646",
          "#4BACC6",
          "#FF0000",
        ],
        // backgroundColor: '#95B3D7',
        legend: {
          data: ["TOP20"],
          show: true,
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          containLabel: true,
        },
        yAxis: [
          {
            type: "category",
            // data: ['周一', '周二', '周三', '周四', '周五', '周六', '周日'],
            data: [],
            splitLine: {
              show: false,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#666",
              fontSize: 9,
              interval: 0,
            },
            axisLine: {
              show: false,
            },
            axisTick: {
              show: false,
              alignWithLabel: true,
            },
          },
        ],
        xAxis: [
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
            axisLabel: {
              color: "#666",
            },
            axisLine: {
              show: false,
            },
            axisTick: {
              show: false,
              alignWithLabel: true,
            },
          },
        ],
        series: [
          {
            name: "Count",
            type: "bar",
            stack: "state",

            label: {
              show: true,
              position: "right",
            },
            itemStyle: {
              normal: {
                color: "#A3C4EC",
                // barBorderColor: '#A3C4EC',
                // barBorderWidth:10,
                // barBorderRadius:0,
                // borderType:"dotted",
                // rotate: 40 //倾斜角度
              },
            },
            data: [],
            // data: [862, 1018, 964, 1026, 1679, 1600, 1570]
          },
        ],
      });
let  report2= ref({
        title: {
          /*show:true,*/
          text: t("tb_menu_failtimecount"),
          left: "center",
          top: 0,
          textStyle: {
            fontSize: 16,
            // color:'#276A7C'
            color: "#666",
          },
        },
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: [
          "#95B3D7",
          "#276A7C",
          "#4D3B62",
          "#F9AB6B",
          "#6FBDD1",
          "#F79646",
          "#4BACC6",
          "#FF0000",
        ],
        // backgroundColor: '#dbddd8',
        legend: {
          data: ["TOP20"],
          show: true,
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          containLabel: true,
        },
        xAxis: [
          {
            type: "category",
            // data: ['周一', '周二', '周三', '周四', '周五', '周六'],
            data: [""],
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#000",
              interval: 0,
              rotate: 90,
            },
            // axisLine:{
            //     show:false
            // },
            //axisTick:{show:false}
          },
        ],
        yAxis: [
          {
            type: "value",
            splitLine: {
              show: false,
              axisPointer: {
                type: "line",
                lineStyle: {
                  color: "#B3C0D1",
                  width: 1,
                  type: "dashed",
                },
              },
            },
            axisLabel: {
              color: "#000",
            },
            // axisLine:{
            //     show:false
            // },
            // axisTick:{show:false}
          },
        ],
        splitLine: {
          show: false,
          lineStyle: {
            color: "#B3C0D1",
            width: 1,
            type: "dashed",
          },
        },
        series: [
          {
            name: "Count",
            type: "bar",
            stack: "state",
            label: {
              show: true,
              position: "top",
            },
            // data: [862, 1018, 964, 1026, 1679, 1600]
            data: [],
          },
        ],
      });
let  report3= ref({
        title: {
          /*show:true,*/
          text: t("tb_menu_failtimecount"),
          left: "center",
          top: 0,
          textStyle: {
            fontSize: 16,
            // color:'#276A7C'
            color: "#666",
          },
        },
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: [
          "#95B3D7",
          "#276A7C",
          "#4D3B62",
          "#F9AB6B",
          "#6FBDD1",
          "#F79646",
          "#4BACC6",
          "#FF0000",
        ],
        // backgroundColor: '#dbddd8',
        legend: {
          data: ["TOP20"],
          show: true,
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          containLabel: true,
        },
        xAxis: [
          {
            type: "category",
            // data: ['周一', '周二', '周三', '周四', '周五', '周六'],
            data: [""],
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#000",
              interval: 0,
              rotate: 90,
            },
            // axisLine:{
            //     show:false
            // },
            //axisTick:{show:false}
          },
        ],
        yAxis: [
          {
            type: "value",
            splitLine: {
              show: false,
              axisPointer: {
                type: "line",
                lineStyle: {
                  color: "#B3C0D1",
                  width: 1,
                  type: "dashed",
                },
              },
            },
            axisLabel: {
              color: "#000",
            },
            // axisLine:{
            //     show:false
            // },
            // axisTick:{show:false}
          },
        ],
        splitLine: {
          show: false,
          lineStyle: {
            color: "#B3C0D1",
            width: 1,
            type: "dashed",
          },
        },
        series: [
          {
            name: "Count",
            type: "bar",
            stack: "state",
            label: {
              show: true,
              position: "top",
            },
            // data: [862, 1018, 964, 1026, 1679, 1600]
            data: [],
          },
        ],
      });
let self_vxeBtn= ref({
        height: "33px",
      });
let OUTData= ref(false);
let OUTData1= ref(true);



onMounted(() => {
  OeeWindowSize = window.onresize;
  // searchBtn();
  
})
function initComboEqpModel() {
      modelId.value = undefined;
      if (eqpType.value) {
        eqpModel.value.initComboEqpModel(eqpType.value);
      } else {
        eqpModel.value.eqpModelList = [];
      }
    };
function modelIdChange() {
      eqpId.value = undefined;
        // console.log('1234567890-',eqpId1.value)
      eqpId1.value.initComboEqpId(eqpType.value, modelId.value);
    };
function eqpTypeClear()  {
      eqpModel.value.eqpModelList = [];
      modelId.value = undefined;
    };
    function eqpModelClear() {
      // eqpId1.value.eqpList = [];
      eqpId1.value = [];
    };

function getRecipeNgListByRecipeId1(value){
      clearTimeout(clickTimeCheck);
      clickTimeCheck = setTimeout(() => {
        report2.value.series[0].data = [];
        report2.value.xAxis[0].data = [];
        report3.value.series[0].data = [];
        report3.value.xAxis[0].data = [];
        console.log(value.row.RECIPE_ID);
        console.log(value.row.COUNT);
        let recipeId = value.row.RECIPE_ID;
        let modelId = value.row.MODEL_ID ?? "";
        let reqData={
          recipeId:recipeId.value,
          facId:facId.value,
          beginTime:date_range.value[0].toLocaleDateString().split('/').join('-'),
          endTime:date_range.value[1].toLocaleDateString().split('/').join('-')
        }
        request({
          method: "get",
          url: getRecipeNgListByRecipeId,
          reqData
        }).then((res) => {
          console.log(res);
          failParaDetailByRecipeId_table.value = res.data.Data;
          for (let i in res.data.Data) {
            report2.value.series[0].data.push(res.data.Data[i].COUNT);
            report2.value.xAxis[0].data.push(res.data.Data[i].PARA_ID);
            report2.value.series[0].barWidth = 30 / res.data.Data + 2;
            if (res.data.Data.length <= 8) {
              report2.value.xAxis[0].axisLabel.rotate = 0;
            } else {
              report2.value.xAxis[0].axisLabel.rotate = 90;
            }
          }
        });
        
        request({
          method: "get",
          url: getRecipeNgListByRecipeIdModelId,
          reqData:{
            recipeId:value.row.RECIPE_ID,
            modelId:value.row.MODEL_ID,
            facId:facId.value,
            beginTime:date_range.value[0].toLocaleDateString().split('/').join('-'),
            endTime:date_range.value[1].toLocaleDateString().split('/').join('-')
          }
        }).then((res) => {
          failParaDetailByRecipeIdModelId_table.value = res.data.Data;
          console.log(res.Data, "getRecipeNgListByRecipeIdModelId");
          for (let i in res.data.Data) {
            report3.value.series[0].data.push(res.data.Data[i].COUNT);
            report3.value.xAxis[0].data.push(res.data.Data[i].EQP_ID);
            report3.value.series[0].barWidth = 30 / res.data.Data + 2;
            if (res.data.Data.length <= 5) {
              report3.value.xAxis[0].axisLabel.rotate = 0;
            } else {
              report3.value.xAxis[0].axisLabel.rotate = 90;
            }
          }
        });
      }, 600);
    };
const showDetailData=(event) =>{
      clearTimeout(clickTimeCheck);
      this.$router.push({
        name: "143",
        params: { recipeId: event.row.RECIPE_ID, modelId: event.row.MODEL_ID },
      });
      // this.$router.push({path:'RecipeParaNg',query:{recipeId:event.row.RECIPE_ID,modelId:event.row.MODEL_ID}})
    };
function searchBtn() {
      // if (date_range.value !== null) {
      //   console.log("3333333333333333",date_range.value);
      //   let dtb1 = date_range.value[0];
      //   let dte1 = date_range.value[1];
      //   beginTime = date_range.value[0].toLocaleDateString().split('/').join('-');
      //   endTime = date_range.value[1].toLocaleDateString().split('/').join('-');
      // } else {
      //   beginTime = null;
      //   endTime = null;
      // }
      if(date_range.value==null){
        CNotification.openWarning(t('tb_menu_pe_setime')); 
        return;
      }

      report.value.series[0].data = [];
      report.value.yAxis[0].data = [];
      report2.value.series[0].data = [];
      report2.value.xAxis[0].data = [];
      report3.value.series[0].data = [];
      report3.value.xAxis[0].data = [];
      failParaDetailByRecipeId_table.value = [];
      failParaDetailByRecipeIdModelId_table.value = [];
      let reqData={
          facId:facId.value,
          eqpType:eqpType.value,
          modelId:modelId.value ?? "",
          eqpId:eqpId.value ?? "",
          beginTime:date_range.value[0].toLocaleDateString().split('/').join('-'),
          endTime:date_range.value[1].toLocaleDateString().split('/').join('-')
        }
        request({
          method: "get",
          url: getRecipeNgListQueryByCriteria,
           reqData
        }).then((res) => {
        top20_table.value = res.data;
        console.log("11111111111111",top20_table)
        
        if (res.data.length != 0) {
          for (let i = res.data.length - 1; i >= 0; i--) {
            report.value.series[0].data.push(res.data[i].COUNT);
            report.value.yAxis[0].data.push(res.data[i].RECIPE_ID);
            report.value.series[0].barWidth = 150 / res.data.length;
          }
        } else {
          CNotification.openWarning(t('Not_Find_Data')); 
        }
         GTable.value.setCurrentRow(top20_table.value[0]);
      });
    };
function exportData(){
      OUTData.value = true;
      OUTData1.value = false;
      let reqData={
          facId:facId.value,
          eqpType:eqpType.value,
          modelId:modelId.value ?? "",
          eqpId:eqpId.value ?? "",
          beginTime:date_range.value[0].toLocaleDateString().split('/').join('-'),
          endTime:date_range.value[1].toLocaleDateString().split('/').join('-')
        }
        request({
          method: "get",
          url: getRecipeNgListInfo,
           reqData
        }).then((res) => {
          GTable.value.setCurrentRow(res.data[0]);
          console.log('1111111', OUTData)
          GTable.value.exportData({
          type: "csv",
          data: res.data,
        });
        OUTData.value = false;
        OUTData1.value = true;
      });
    };

</script>
<template>
  <div class="oee-container">
    <!-- 程序参数对比 -->
    <div>
      <vxe-form ref="searchForm" class="searchbar">
        <vxe-form-item :title="t('tb_eqplv_facid')" field="FAC_ID">
          <template v-slot>
            <fac v-model="facId" :placeholder="t('tg_placeholder')"> </fac>
          </template>
        </vxe-form-item>

        <vxe-form-item :title="t('tb_menu_eqpstation')" field="EQP_TYPE">
          <template v-slot>
            <EqpType
              v-model="eqpType"
              :placeholder="t('tg_placeholder')"
              clearable
              @change="initComboEqpModel"
              @clear="eqpTypeClear"
            >
              ></EqpType
            >
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('tg_eqp_model')" field="MODEL_ID">
          <template v-slot>
            <EqpModel
              ref="eqpModel"
              
              v-model="modelId"
              :placeholder="t('tg_placeholder')"
              clearable
              @change="modelIdChange"
              @clear="eqpModelClear"
            >
              ></EqpModel
            >
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item_eqpId')" field="EQP_ID">
          <template v-slot>
            <EqpId
              ref="eqpId1"
              v-model="eqpId"
              :placeholder="t('tg_placeholder')"
              clearable
            >
            </EqpId>
          </template>
        </vxe-form-item>
      </vxe-form>
      <el-row>
        <el-col :span="24">
          <div class="grid-content searchbar" >
            <!-- <template> -->
              <div class="block">
                <el-link :underline="false" style="margin: 0 10px">{{
                  t("tb_menu_startandendtime")
                }}</el-link>
                <el-date-picker
                  v-model="date_range"
                  type="daterange"
                  :picker-options="pickerOptions"
                  :range-separator="tg_till"
                  :start-placeholder="tb_menu_startdate"
                  :end-placeholder="tb_menu_enddate"
                  align="right"
                >
                </el-date-picker>
                <vxe-button
                  status="success"
                  size="small"
                  :style="self_vxeBtn"
                  style="margin-left: 10px"
                  @click="searchBtn"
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
            <!-- </template> -->
          </div>
        </el-col>
      </el-row>
    </div>
    <div class="TOP20paracheck-chart" style="margin: 10px">
      <el-row :gutter="10" style="">
        <el-col :span="14">
          <VChart
            class="v-echart"
            :autoresize="true"
            :options="report"
            id="main"
            style="height: 400px"
          />
        </el-col>
        <el-col :span="10">
          <vxe-table
            border
            height="400px"
            highlight-current-row
            highlight-hover-row
            resizable
            ref="GTable"
            keep-source
            show-overflow
            stripe
            size="mini"
            @cell-click="getRecipeNgListByRecipeId1($event)"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="top20_table"
          >
            <vxe-table-column
              align="center"
              field="RECIPE_ID"
              :title="t('tb_menu_recipeid1')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="MODEL_ID"
              :title="t('tb_addeqp_modelid')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              v-if="OUTData1"
              field="COUNT"
              :title="t('tb_count')"
            ></vxe-table-column>
<!--用于导出数据，不做显示-->
            <vxe-table-column
              align="center"
              field="EQP_ID"
              :title="t('frm_item_eqpId')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PROD_TYPE"
              :title="t('tb_menu_producttype')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_ID"
              :title="t('tb_menu_para id')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_UNITS"
              :title="t('tb_menu_parameterunit')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_MODE"
              :title="t('tb_menu_Parameterstatus')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="TARGET"
              :title="t('tb_menu_target')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="LOWER_LIMIT"
              :title="t('tb_menu_lowerlimit')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="UPPER_LIMIT"
              :title="t('tb_menu_upperlimit')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="CURR_VAL"
              :title="t('tb_menu_Actualparametersofequipment')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="RECIPE_VER"
              :title="t('tb_menu_Programversion')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EVENT_NAME"
              :title="t('tb_event_name')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EVENT_TIME"
              :title="t('tb_event_time')"
              v-if="OUTData"
            ></vxe-table-column>
          </vxe-table>
        </el-col>
      </el-row>
    </div>
    <div class="faildetail-chart" style="margin: 10px">
      <el-row :gutter="10" style="max-height: 400px">
        <el-col :span="14">
          <vxe-table
            border
            height="400px"
            stripe
            resizable
            keep-source
            ref="xTable"
            show-overflow
            size="mini"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="failParaDetailByRecipeId_table"
          >
            <vxe-table-column
              align="center"
              field="PARA_ID"
              :title="t('tb_menu_tx_paraid1')"
              width="100"
              sortable
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_NAME"
              :title="t('tb_menu_paradesc')"
              min-width="200"
              sortable
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="COUNT"
              :title="t('tb_count')"
              width="100"
              sortable
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="RECIPE_ID"
              :title="t('tb_menu_recipeid1')"
              min-width="150"
              sortable
            ></vxe-table-column>
            <!--PARA_DESCRIPTION 好像DB里 没有，需确认
                        <vxe-table-column align="center" field="PARA_DESCRIPTION" :title="tb_model_id')"></vxe-table-column>-->
          </vxe-table>
        </el-col>
        <el-col :span="10">
          <VChart
            class="v-echart"
            :autoresize="true"
            :options="report2"
            id="main1"
            style="height: 400px"
          />
        </el-col>
      </el-row>
      <el-row :gutter="10" style="">
        <el-col :span="14">
          <vxe-table
            border
            height="400px"
            stripe
            resizable
            keep-source
            ref="xTable"
            show-overflow
            size="mini"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="failParaDetailByRecipeIdModelId_table"
          >
            <vxe-table-column
              align="center"
              field="MODEL_ID"
              :title="t('tb_addeqp_modelid')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EQP_ID"
              :title="t('frm_item_eqpId')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="COUNT"
              :title="t('tb_count')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="RECIPE_ID"
              :title="t('tb_menu_recipeid1')"
            ></vxe-table-column>
          </vxe-table>
        </el-col>
        <el-col :span="10">
          <VChart
            class="v-echart"
            :autoresize="true"
            :options="report3"
            id="main2"
            style="height: 400px"
          />
        </el-col>
      </el-row>
    </div>
  </div>
</template>
<style lang="scss" scoped>
.oee {
  &-container {
    /*margin: 30px;*/
    /*min-width: 1080px;*/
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

.el-row {
  margin-bottom: 10px;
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
  min-height: 40px;
  background-color: white;
}
.row-bg {
  padding: 10px 0;
  background-color: #f9fafc;
}
.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: left;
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
  background-color: #e9eef3;
  color: #333;
  text-align: center;
  line-height: 160px;
}

body > .el-container {
  height: 260px;
  /*margin-bottom: 40px;*/
}
.oee-container{
  background-color:var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.searchbar{
  background-color:var(--el-bg-color);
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
