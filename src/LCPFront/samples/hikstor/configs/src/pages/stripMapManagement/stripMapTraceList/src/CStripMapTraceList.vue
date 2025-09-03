<script setup>
// strip追溯页面
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import { ref, reactive, watch, nextTick } from "vue";
import { request } from "@lcp/xrenderer/utils/index.js";
import CNotification from "@/widgets/__notification";
import { components } from "@lcp/xwidgets";

const { t } = I18n.useTranslate();
const { CStrip, CWafer, COutputFile } = { ...components };

const refWaferMapView = ref(null);
//批次编号
const lotId = ref("WXXX1211080.215");
//基板编号
const stripId = ref("");
//基板列表
const stripIdList = ref([]);
//
const waferTraceList = ref([]);

const stripEqpInfo = reactive({
  lot_CurrPass: "",
  lot_TotalPass: "",
  lot_CurrModelId: "",
  lot_CurrEqpType: "",
  lot_LotOrderLine: "",
  lot_StripEqpId: "",
});

//基板图数据
const stripMapData = ref({});

//基板上基板块对应的wafer信息
const stripTraceMap = ref([]);
//Strip Img和设备对应关系
const stripImgLoacationToEqpLoacation = ref([]);
//表格高度
const tableHeight = ref(window.innerHeight - 220);
//
const waferTraceData = ref({
  WAFER_ID: "",
  LAYOUT: "",
  EQP_ID: "",
  EQP_TYPE: "",
  CURR_PASS: "",
  TOTAL_PASS: "",
  DEVICE_ID: "",
  FNLOC: "",
  FFROT: "",
  DIEPOS: "", //Die坐标
});
//
const stripLocation = ref("");
//弹框是否显示
const dialogVisible = ref(false);
//多die坐标集合
const multiDieList = ref([]);
//弹框中的表格数据
const tableData = ref([]);
//
const waferData = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
});

const source = {
  ctype: "api",
  atype: "restful",
  method: "post",
  reqData: {
    LOT_ID: lotId.value,
    STRIP_ID: stripId.value,
  },
  repFormat: {
    records: "${list}",
  },
  url: "/api/StripMap/ExportMultiDieTransferData",
};

//查询功能
const query = () => {
  stripIdList.value = [];
  waferTraceList.value = [];
  //清空基板图数据

  //
  if (!lotId.value && !stripId.value) {
    CNotification.openWarning(t("alert_strip_map_trace_002")); //"请输入基板编号或者批次编号!"
    return;
  }
  //判断输入的批次编号的格式是否正确
  if (
    (lotId.value ?? "") !== "" &&
    (!lotId.value.indexOf(".") > 0 ||
      lotId.value.split(".")[0]?.length != 11 ||
      lotId.value.split(".")[1]?.length != 3)
  ) {
    CNotification.openWarning(t("Strip_Edit_Message_05")); //输入的批次编号格式不正确，请检查后重新输入！
    return;
  }
  //判断输入的基板编号格式是否正确
  if (
    (stripId.value ?? "") !== "" &&
    (!stripId.value.indexOf(".") > 0 ||
      stripId.value.split("-")[0].split(".")[0]?.length != 11 ||
      stripId.value.split("-")[0].split(".")[1]?.length != 3)
  ) {
    CNotification.openWarning(t("alert_strip_map_trace_003")); //基板编号格式不正确！请检查！
    return;
  }

  request({
    method: "post",
    url: "/api/StripMap/QueryStripEdit",
    reqData: {
      LOT_ID: lotId.value,
      STRIP_ID: stripId.value,
    },
  })
    .then((res) => {
      const { data } = { ...res };

      CNotification.execSuccess();
      console.log(1111111111, data);
      if (data.colStripIds.length == 0) {
        CNotification.openWarning(t("Not_Find_Data"));
      } else {
        stripIdList.value = data.colStripIds;
        stripEqpInfo.lot_CurrPass = data.lot_CurrPass;
        stripEqpInfo.lot_TotalPass = data.lot_TotalPass;
        stripEqpInfo.lot_CurrModelId = data.lot_CurrModelId;
        stripEqpInfo.lot_CurrEqpType = data.lot_CurrEqpType;
        stripEqpInfo.lot_LotOrderLine = data.lot_LotOrderLine;
        stripEqpInfo.lot_StripEqpId = data.lot_StripEqpId;
      }
    })
    .catch(() => {});
};

//双击表格行触发功能
const handleStripSelected = (row) => {
  request({
    method: "post",
    url: "/api/StripMap/GetMultiDieInfo",
    reqData: {
      STRIP_ID: row.STRIP_ID,
      MODEL_ID: stripEqpInfo.lot_CurrModelId,
      EQP_TYPE: stripEqpInfo.lot_CurrEqpType,
      CURR_PASS: stripEqpInfo.lot_CurrPass,
      TOTAL_PASS: stripEqpInfo.lot_TotalPass,
      LOT_ORDERLINE: stripEqpInfo.lot_LotOrderLine,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      stripMapData.value = {
        stripid: data.stripMapInfo.STRIP_ID,
        eqpId: data.stripMapInfo.EQP_ID,
        modelId: data.stripMapInfo.MODEL_ID,
        eqpType: data.stripMapInfo.EQP_TYPE,
        eventUser: data.stripMapInfo.EVENT_USER,
        eventName: data.stripMapInfo.EVENT_NAME,
        eventTime: data.stripMapInfo.EVENT_TIME,
        cellGrades: data.stripMapInfo.CELL_GRADES,
        row: data.stripMapInfo.ROWS,
        column: data.stripMapInfo.COLUMNS,
        block: data.stripMapInfo.BLOCK,
        colormapping: data.colormapping,
        goodCode: data.gooddefectcode,
        dummyCode: data.dummydefectcode,
      };
      stripTraceMap.value = data.stripTraceMap;
      stripImgLoacationToEqpLoacation.value =
        data.stripImgLoacationToEqpLoacation;
    })
    .catch(() => {});
};

/**
 * 往坐标字符串中加空格
 * 例如坐标(5,6)经过该方法后变为(5, 6)
 */
const addWhiteSpace = (val) => {
  let locations = val.split(",");
  return `${locations[0]}, ${locations[1]}`;
};
const findKey = (value, obj) => {
  let traceInfo = "";
  Object.keys(obj).find((k) => {
    if (k == value) {
      traceInfo = obj[k];
      return obj[k];
    }
  });
  return traceInfo;
};
//重置waferTraceData的数据
const clearWaferTraceData = () => {
  waferTraceData.value = {
    WAFER_ID: "",
    LAYOUT: "",
    EQP_ID: "",
    EQP_TYPE: "",
    CURR_PASS: "",
    TOTAL_PASS: "",
    DEVICE_ID: "",
    FNLOC: "",
    FFROT: "",
    DIEPOS: "", //Die坐标
  };
};
//组装表格信息
const getTableData = (val) => {
  clearWaferTraceData();
  let transferData = val.split(",");
  waferTraceData.value.DIEPOS =
    transferData[0] +
    "," +
    transferData[1] +
    "," +
    transferData[2] +
    "," +
    transferData[3];
  waferTraceData.value.WAFER_ID = transferData[4];
  waferTraceData.value.EQP_ID = transferData[5];
  waferTraceData.value.MODEL_ID = transferData[6];
  waferTraceData.value.CURR_PASS = transferData[7];
  waferTraceData.value.TOTAL_PASS = transferData[8];
  waferTraceData.value.DEVICE_ID = transferData[9];
  waferTraceData.value.FNLOC = transferData[10];
  waferTraceData.value.FFROT = transferData[11];
  waferTraceData.value.LAYOUT = transferData[12];
  waferTraceData.value.CUST_ID = transferData[13];
  waferTraceList.value.push(waferTraceData.value);
};
//通过基板中的基板块追溯基板块对应的wafer信息
const handleStripTrace = (val) => {
  waferTraceList.value = [];
  //将人视角对应的基板坐标转换为设备上的基板坐标
  let location = addWhiteSpace(val);
  stripLocation.value = location;
  let stripEqpLocation = stripImgLoacationToEqpLoacation.value[location];
  //将基板块对应的所有wafer信息找出来
  stripTraceMap.value.map((item) => {
    let stripTraceInfo = findKey(stripEqpLocation, item.stripTraceMap);
    //判断stripTraceInfo是否有数据
    if ((stripTraceInfo ?? "") !== "") {
      stripTraceInfo = location.replaceAll(" ", "") + stripTraceInfo.slice(3);
      //组装表格信息
      getTableData(stripTraceInfo);
    }
  });
  if (waferTraceList.value.length == 0) {
    CNotification.openWarning(t("Not_Find_Data"));
  }
};

//双击表格 查询对应的wafer详细信息
const getWaferDetailInfo = (row) => {
  dialogVisible.value = true;
  multiDieList.value = [];
  tableData.value = [];
  request({
    method: "post",
    url: "/api/StripMap/GetWaferBinList",
    reqData: {
      WAFER_ID: row.WAFER_ID,
      MODEL_ID: row.MODEL_ID,
      DEVICE_ID: row.DEVICE_ID,
      EQP_ID: row.EQP_ID,
      CURR_PASS: row.CURR_PASS,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      var waferMapInfo = data.WaferMapInfo;
      waferData.value.row = waferMapInfo.ROWS * 1;
      waferData.value.column = waferMapInfo.COLUMNS * 1;
      waferData.value.sourceText = waferMapInfo.BIN_LIST;
      waferData.value.waferid = waferMapInfo.WAFER_ID;
      waferData.value.goodBin = waferMapInfo.EQ_BCEQU.split(",");
      //将waferTraceDataList中与被选中的WaferId相同的数据筛选出来
      let multiDieTrace = waferTraceList.value.filter(
        (item) => item.WAFER_ID == row.WAFER_ID
      );
      //组装 多die的数据
      multiDieTrace.map((item) => {
        let position = item.DIEPOS.split(",");
        let waferPos = { dieX: position[2], dieY: position[3] };

        let traceData = {
          LAYOUT: item.LAYOUT,
          DIEPOS: position[2] + "," + position[3],
        };
        tableData.value.push(traceData);
        multiDieList.value.push(waferPos);
      });
    })
    .catch(() => {});
};

//在wafer图上显示多die
const setMultiDiePosition = (obj) => {
  nextTick(() => {
    refWaferMapView.value.setMultipointShow(obj);
  });
};

//监听waferData数据的变化
watch(
  () => waferData,
  (newVal) => {
    if (newVal.value.row !== 0) {
      setMultiDiePosition(multiDieList.value);
    }
  },
  {
    deep: true,
  }
);
</script>

<template>
  <div class="strip-trace-list-box">
    <!-- 查询条件 -->
    <el-row height="auto">
      <el-form :inline="true">
        <el-form-item :label="t('frm_item_strip_trace_lotId')">
          <el-input
            v-model="lotId"
            :placeholder="t('Strip_Edit_Message_02')"
          ></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_trace_stripId')">
          <el-input
            v-model="stripId"
            :placeholder="t('alert_strip_map_dieIdSearch_001')"
          ></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" style="margin-right: 10px" @click="query">{{
            t("frm_item_query")
          }}</el-button>
          <COutputFile
            id="outputFile"
            name="outputFile"
            :label="t('btn_export_point')"
            :dataSource="source"
          ></COutputFile>
        </el-form-item>
      </el-form>
    </el-row>
    <el-row>
      <el-col :span="5">
        <el-table
          :data="stripIdList"
          border
          @row-click="handleStripSelected"
          :height="tableHeight"
        >
          <el-table-column
            type="index"
            :label="t('tb_menu_index')"
            width="60"
            align="center"
          />
          <el-table-column
            prop="STRIP_ID"
            :label="t('tb_strip_sum_stripId')"
            align="center"
          ></el-table-column>
        </el-table>
      </el-col>
      <el-col :span="19">
        <el-row>
          <div style="height: 260px">
            <CStrip
              ref="refStrip"
              name="strip"
              id="strip"
              :ww="20"
              :hh="20"
              :gap="2"
              :stripMapData="stripMapData"
              :isCross="false"
              :isMultiSelected="false"
              :isTrace="true"
              :isFrameSelection="false"
              @HandleTrace="handleStripTrace"
            ></CStrip>
          </div>
        </el-row>
        <el-row>
          <el-table
            :data="waferTraceList"
            :height="tableHeight - 260"
            border
            align
            @row-click="getWaferDetailInfo"
          >
            <el-table-column
              type="index"
              :label="t('tb_menu_index')"
              width="60"
              fixed="left"
            ></el-table-column>
            <el-table-column
              :label="t('tb_wafer_history_waferId')"
              prop="WAFER_ID"
              fixed="left"
              min-width="130px"
            ></el-table-column>
            <el-table-column
              :label="t('tb_layout')"
              prop="LAYOUT"
              fixed="left"
            ></el-table-column>
            <el-table-column
              :label="t('frm_item_eqpId')"
              prop="EQP_ID"
              width="110px"
            ></el-table-column>
            <el-table-column
              :label="t('tb_strip_trace_modelId')"
              prop="MODEL_ID"
              width="100px"
            ></el-table-column>
            <el-table-column
              :label="t('tb_strip_trace_currPass')"
              prop="CURR_PASS"
              width="80px"
            ></el-table-column>
            <el-table-column
              :label="t('tb_strip_trace_totalPass')"
              prop="TOTAL_PASS"
              width="65px"
            ></el-table-column>
            <el-table-column
              :label="t('DEVICE_ID_Label')"
              prop="DEVICE_ID"
              width="80"
            ></el-table-column>
            <el-table-column
              :label="t('tb_strip_trace_fnloc')"
              prop="FNLOC"
            ></el-table-column>
            <el-table-column
              :label="t('tb_strip_trace_ffrot')"
              prop="FFROT"
            ></el-table-column>
            <el-table-column
              :label="t('tb_dieCoordinate')"
              prop="DIEPOS"
            ></el-table-column>
            <el-table-column
              :label="t('CUST_ID_Label')"
              prop="CUST_ID"
              v-if="false"
            ></el-table-column>
          </el-table>
        </el-row>
      </el-col>
    </el-row>
    <el-dialog
      v-model="dialogVisible"
      width="1180"
      :height="700"
      :title="t('mu_TraceList')"
    >
      <el-row>
        <el-col :span="5">
          <el-table :data="tableData" border>
            <el-table-column
              type="index"
              :label="t('tb_menu_index')"
              width="60px"
            ></el-table-column>
            <el-table-column
              prop="DIEPOS"
              :label="t('tb_dieCoordinate')"
            ></el-table-column>
            <el-table-column
              prop="LAYOUT"
              :label="t('tb_layout')"
            ></el-table-column>
          </el-table>
        </el-col>
        <el-col :span="19">
          <div>
            <el-tag type="success" style="margin-left: 30px">
              {{ t("tb_wafer_history_waferId") }}: {{ waferData.waferid }};
              {{ t("tb_wafer_history_stripId") }} : {{ stripMapData.stripid }};
              {{ t("tb_wafer_history_stripId_loc") }} : {{ stripLocation }};
            </el-tag>
          </div>
          <el-row>
            <div style="max-height: 450px; height: auto; overflow: auto">
              <CWafer
                id="waferMapView"
                ref="refWaferMapView"
                :waferMapData="waferData"
                :isCross="false"
                :isTrace="false"
                :interactive="true"
                :isMultiple="true"
                :isShowRuler="false"
              ></CWafer>
            </div>
          </el-row>
        </el-col>
      </el-row>
    </el-dialog>
  </div>
</template>
