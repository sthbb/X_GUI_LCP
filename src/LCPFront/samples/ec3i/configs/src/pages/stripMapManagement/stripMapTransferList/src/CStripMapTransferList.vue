<script setup>
import { Hooks, Utils } from "@lcp/xrenderer";
import CNotification from "@/widgets/__notification";

import { ref, reactive, nextTick, defineProps } from "vue";
import { components } from "@lcp/xwidgets";
import * as XLSX from "xlsx";
import CStripHistWithPage from "@/widgets/striphistwithpage";

const { I18n } = Hooks;
const { request } = Utils;
const { CStrip, CWafer, COutputFile } = { ...components };
const { t } = I18n.useTranslate();

const refWafer = ref(null);
const refStrip = ref(null);
const refPrintstrip = ref(null);

//
const loading = ref(false);
//表格高度
const tableHeight = ref(window.innerHeight - 260);
//批次编号
const lotId = ref("");
//晶圆编号
const waferId = ref("2VCW21111.1-3");
//基板编号
const stripId = ref("");
//作业方向
const operaDirection = ref("");
//晶圆角度
const waferAngle = ref(undefined);
//作业方向集合
const operaDirectionList = [
  { label: "TopRight", value: "TopRight" },
  { label: "TopLeft", value: "TopLeft" },
  { label: "BottomRight", value: "BottomRight" },
  { label: "BottomLeft", value: "BottomLeft" },
  { label: "LeftDown", value: "LeftDown" },
  { label: "LeftUp", value: "LeftUp" },
  { label: "RightDown", value: "RightDown" },
  { label: "RightUp", value: "RightUp" },
];
//晶圆角度集合
const waferAngleList = [
  { value: 0, label: "0" },
  { value: 90, label: "90" },
  { value: 180, label: "180" },
  { value: 270, label: "270" },
];
//wafer角度
const AngleList = [
  { value: "", label: "" },
  { value: 0, label: "0" },
  { value: 90, label: "90" },
  { value: 180, label: "180" },
  { value: 270, label: "270" },
];
//waferMap列表的数据
const waferMapList = ref([]);
//基板列表数据
const stripList = ref([]);
//预览按钮是否禁用
const previewDisabled = ref(false);
//预览的wafer晶圆角度
const previewAngle = ref(undefined);
//选中行数据
const selectedRow = ref({});
//当前工步
const currPass = ref("");
//对应关系
const stripToWafer = ref({});
//wafer网页位置和设备坐标的对应关系
const waferImgToEqpLocation = ref({});
//wafer网页位置和人视角坐标的对应关系
const waferImgToPersonLocation = ref({});
//strip网页位置和设备坐标的对应关系
const stripImgToEqpLocation = ref({});
//
const waferBinPointList = ref({});
//wafer信息
const waferInfo = ref({
  WAFER_ID: "",
  MODEL_ID: "",
  DEVICE_ID: "",
  EQP_ID: "",
  CURR_PASS: "",
});
//
const stripTransferMap = ref({});
//
const colormapping = ref();
//
const stripDataList = ref([]);
//wafer图信息
const waferMapData = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
});
//基板图数据
const stripMapData = ref({});
//
const ww = ref(20);
//
const hh = ref(20);
//
const gap = ref(2);
//
const editData = ref({
  rowCount: undefined,
  columnCount: undefined,
  angle: "",
  xAxis: undefined,
  yAxis: undefined,
});
//wafer选中Die的list
const selectedBinInfoList = ref([]);
//X坐标 和 Y坐标
const selectBin = ref({ X: undefined, Y: undefined });
//转移记录导出字段映射
const mapField = {
  STRIP_ID: "基板编号",
  WAFER_ID: "晶圆编号",
  CURR_PASS: "当前工步",
  TOTAL_PASS: "总工步",
  EQP_ID: "设备编号",
  MODEL_ID: "设备型号",
  TRANSFER_POINT: "提示的转移点位",
  ORIGIN_POINT: "上报的转移点位",
  WAFER_X: "晶圆X坐标",
  WAFER_Y: "晶圆Y坐标",
  STRIP_X: "基板X坐标",
  STRIP_Y: "基板Y坐标",
};
//对话框是否显示
const dialogVisible = ref(false);
//被打印基板的数量
const printStripCount = ref(0);
//被打印的stripMap信息
const stripMapDataList = ref([]);

//清楚行、列、旋转角度、芯片坐标X、芯片坐标Y的数据
const clearParams = () => {
  editData.value = {
    rowCount: undefined,
    columnCount: undefined,
    angle: "",
    xAxis: undefined,
    yAxis: undefined,
  };
};
//查询功能
const query = () => {
  clearParams();

  waferMapList.value = [];
  stripList.value = [];
  //判断wafer图中是否有数据 有则销毁掉
  if ((waferMapData.value?.sourceText ?? "") !== "") {
    refWafer.value.resetWafer();
    waferMapData.value = {
      waferid: "",
      row: 0,
      column: 0,
      sourceText: "",
      goodBin: [],
    };
    previewAngle.value = 0;
  }

  //判断基板图是否有数据 有则销毁掉
  if ((stripMapData.value?.cellGrades ?? "") !== "") {
    stripMapData.value = {};
  }

  if (
    (lotId.value ?? "") == "" &&
    (stripId.value ?? "") == "" &&
    (waferId.value ?? "") == ""
  ) {
    CNotification.openWarning(t("alert_strip_map_trace_001")); //"需输入批次编号或晶圆编号或基板编号!!"
    return;
  }
  //判断输入的批次编号的格式
  if (
    lotId.value &&
    (!lotId.value.indexOf(".") > 0 ||
      lotId.value.split(".")[0].length != 11 ||
      lotId.value.split(".")[1].length != 3)
  ) {
    CNotification.openWarning(t("alert_strip_map_trace_004")); //"输入的批次编号不正确"
    return;
  }

  if (
    stripId.value &&
    (!stripId.value.indexOf(".") > 0 ||
      stripId.value.split("-")[0].split(".")[0].length != 11 ||
      stripId.value.split("-")[0].split(".")[1].length != 3)
  ) {
    //判断输入的基板编号格式是否正确

    CNotification.openWarning(t("alert_strip_map_trace_003")); //"请输入AOLot的基板编号！"
    return;
  }

  request({
    method: "post",
    url: "/api/StripMap/QueryStripWaferListTrace",
    reqData: {
      STRIP_ID: stripId.value,
      LOT_ID: lotId.value,
      WAFER_ID: waferId.value,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      waferMapList.value = data.list;
      data.list?.length > 0
        ? CNotification.openSuccess(t("alert_querySuccess"))
        : CNotification.openWarning(t("no_data"));
    })
    .catch(() => {});
};

//点击wafer列表数据
const waferCellDblClick = (row) => {
  previewDisabled.value = false; //可以重新预览
  selectedRow.value = row;
  currPass.value = row.CURR_PASS;
  waferInfo.value = {
    WAFER_ID: row.WAFER_ID,
    MODEL_ID: row.MODEL_ID,
    DEVICE_ID: row.DEVICE_ID,
    EQP_ID: row.EQP_ID,
    CURR_PASS: row.CURR_PASS,
  };
  waferImgToEqpLocation.value = {};
  waferImgToPersonLocation.value = {};
  stripTransferMap.value = {};
  colormapping.value = {};
  stripDataList.value = [];
  stripImgToEqpLocation.value = {};
  //清空基板列表
  stripList.value = [];
  //清空基板图数据
  stripMapData.value = {};
  //清空wafer
  refWafer.value.resetWafer();

  //获取wafer信息
  request({
    method: "post",
    url: "/api/StripMap/GetWaferBinList",
    reqData: {
      WAFER_ID: row.WAFER_ID,
      MODEL_ID: row.MODEL_ID,
      DEVICE_ID: row.DEVICE_ID,
      EQP_ID: row.EQP_ID,
      CURR_PASS: row.CURR_PASS,
      TOTAL_PASS: row.TOTAL_PASS,
      PRAXI: operaDirection.value ?? "",
      WAFER_ANGLE: waferAngle.value ?? undefined,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (data.IsOk) {
        let waferMapInfo = data.WaferMapInfo;
        waferMapData.value.row = waferMapInfo.ROWS * 1;
        waferMapData.value.column = waferMapInfo.COLUMNS * 1;
        waferMapData.value.sourceText = waferMapInfo.BIN_LIST;
        waferMapData.value.waferid = waferMapInfo.WAFER_ID;
        waferMapData.value.goodBin = waferMapInfo.EQ_BCEQU.split(",");

        //晶圆角度值
        waferAngle.value = data.waferAngle;
        //重置wafer图的晶圆角度
        previewAngle.value = data.waferAngle;
        waferBinPointList.value = data.WaferBinPointList;

        waferImgToEqpLocation.value = data.WaferImgLocationToEqpLocation;
        waferImgToPersonLocation.value = data.WaferImgLocationToPersonLocation;
        stripTransferMap.value = data.stripTransferMap;
        stripImgToEqpLocation.value = data.StripImgLocationToEqpLocation;
        colormapping.value = data.colormapping;
        stripDataList.value = data.StripDataList;
        CNotification.execSuccess();
      } else {
        waferMapData.value = {};
        CNotification.openFailed(data.Msg);
      }
    })
    .catch(() => {});
};

const findKey = (value, obj, compare = (a, b) => a == b) => {
  return Object.keys(obj).find((k) => compare(obj[k], value));
};

//点击wafer饼图触发
const handleWaferTrace = (val) => {
  //获取被选中的bin的信息

  let stripTransferMapInfo = findKey(
    waferImgToEqpLocation.value[val]?.replace(/\s*/g, ""), //将数据中的空格替换掉
    stripTransferMap.value
  );
  if (stripTransferMapInfo != undefined) {
    let selectedStripId = stripTransferMapInfo.split(",")[0];
    let strip = stripDataList.value.find(
      (item) => item.STRIP_ID == selectedStripId
    );
    let isExist = false;
    stripList.value.forEach((item) => {
      //判断wafer图上被选中的Die对应的基板编号是否存在基板列表表格中
      if (item.STRIP_ID == selectedStripId) {
        isExist = true;
      }
    });
    if (!isExist) {
      //wafer图上被选中的Die对应基板编号不存在表格中，则往表格中添加该基板列表
      stripList.value.push({ STRIP_ID: selectedStripId });
    }

    //基板图有数据 将基板图显示出来
    stripMapData.value = {
      eqpId: strip.EQP_ID,
      modelId: strip.MODEL_ID,
      eqpType: strip.EQP_TYPE,
      eventUser: strip.EVENT_USER,
      eventName: strip.EVENT_NAME,
      eventTime: strip.EVENT_TIME,
      stripid: strip.STRIP_ID,
      cellGrades: strip.CELL_GRADES,
      row: strip.ROWS,
      column: strip.COLUMNS,
      block: strip.BLOCK,
      colormapping: colormapping.value,
    };
    // this.collapse = true;

    //获取对应的设备基板坐标
    let transferStripLocation =
      stripTransferMapInfo.split(",")[1] +
      ", " +
      stripTransferMapInfo.split(",")[2];
    let stripLocation = findKey(
      transferStripLocation,
      stripImgToEqpLocation.value
    );
    if (stripLocation != undefined) {
      nextTick(() => {
        //将坐标中的空格去掉
        refStrip.value.ShowBin(stripLocation?.replace(" ", ""));
      });
    }

    let selectedStrip = {
      STRIP_ID: selectedStripId,
      X: waferImgToEqpLocation.value[val].split(",")[0],
      Y: waferImgToEqpLocation.value[val].split(",")[1],
    };
    if (
      JSON.stringify(selectedBinInfoList.value).indexOf(
        JSON.stringify(selectedStrip)
      ) === -1
    ) {
      //不存在相同的数据
      selectedBinInfoList.value.push({
        STRIP_ID: selectedStripId,
        X: waferImgToEqpLocation.value[val].split(",")[0],
        Y: waferImgToEqpLocation.value[val].split(",")[1],
      });
    }
  } else {
    // this.collapse = false;
  }
  // console.log("基板上的坐标", this.selectedBinInfoList);
};

//接收到子组件传来的 X和Y坐标的值
const pointerPosition = (obj) => {
  //芯片坐标X和Y
  editData.value.xAxis = obj.relativeOriginDie.dieX;
  editData.value.yAxis = obj.relativeOriginDie.dieY;
  //逗号后面要加一个空格 不然wafer图点击后追溯不到基板的坐标
  let dieTracePos = `${obj.dieOriginPos.dieX}, ${obj.dieOriginPos.dieY}`;
  handleWaferTrace(dieTracePos);
};

//点击基板编号表格数据触发
const stripCellDblClick = (row) => {
  // this.collapse = true;
  var strip = stripDataList.value.find((item) => item.STRIP_ID == row.STRIP_ID);
  if (strip) {
    stripMapData.value = {
      eqpId: strip.EQP_ID,
      modelId: strip.MODEL_ID,
      eqpType: strip.EQP_TYPE,
      eventUser: strip.EVENT_USER,
      eventName: strip.EVENT_NAME,
      eventTime: strip.EVENT_TIME,
      stripid: strip.STRIP_ID,
      cellGrades: strip.CELL_GRADES,
      row: strip.ROWS,
      column: strip.COLUMNS,
      block: strip.BLOCK,
      colormapping: colormapping.value,
    };
  }
};

//通过基板中的基板块追溯基板块对应的wafer图坐标
const handleStripTrace = (striplocation) => {
  let locations = striplocation.split(",");

  striplocation = `${locations[0]}, ${locations[1]}`;
  let stripEqpLocation =
    stripImgToEqpLocation.value[`${locations[0]}, ${locations[1]}`];
  if (stripEqpLocation != undefined) {
    let waferEqpLocation =
      stripTransferMap.value[
        stripMapData.value.stripid +
          "," +
          stripEqpLocation.replace(" ", "") +
          "," +
          currPass.value
      ];
    console.log(waferEqpLocation, "waferEqpLocation");

    if (waferEqpLocation != undefined) {
      let weLocations = waferEqpLocation.split(",");
      let waferImgLocation = findKey(
        `${weLocations[0]}, ${weLocations[1]}`,
        // `${weLocations[0] + 1}, ${weLocations[1] + 1}`,
        waferImgToEqpLocation.value
      );
      if (waferImgLocation) {
        let wlocations = waferImgLocation.split(",");
        //设置行和列对应的Die显示
        // this.$refs.waferMapView.setNewPositionShow({ dieX: wlocations[0] * 1, dieY: wlocations[1] * 1 });
        refWafer.value.setPrePositionShow({
          dieX: wlocations[0] * 1,
          dieY: wlocations[1] * 1,
        });
      }
    } else {
      CNotification.openFailed("No Data");
    }
  } else {
    CNotification.openFailed("No Data");
  }
};

//Die查找
const dieSearch = () => {
  selectBin.value.X = Number(editData.value.xAxis);
  selectBin.value.Y = Number(editData.value.yAxis);

  try {
    refWafer.value.setDiePositionShow(
      `${selectBin.value.X},${selectBin.value.Y}`
    );
  } catch (error) {
    CNotification.openWarning(error.message);
  }
};

//预览功能 输入行列值点击
const handleOffSet = () => {
  //判断是否有wafer图
  if (waferMapData.value.sourceText.length == 0) {
    CNotification.openWarning(t("alert_strip_map_trace_005"));
    return;
  }
  //行、列的数据都是0
  if (
    !editData.value?.rowCount &&
    !editData.value?.columnCount &&
    !editData.value.angle &&
    editData.value.angle !== 0
  ) {
    CNotification.openWarning(t("alert_strip_map_trace_006")); //请输入行、列值或选中旋转角度的值！
    return;
  }

  //判断是否选中wafer图中的Die
  if (selectedBinInfoList.value.length == 0) {
    CNotification.openWarning(t("alert_strip_tracelist_03"));
    return;
  }

  console.log(editData.value.rowCount || editData.value.columnCount);
  //旋转角度有数据且行列值都不等于0
  if (
    (editData.value.rowCount ||
      editData.value.columnCount ||
      editData.value.rowCount == 0 ||
      editData.value.columnCount == 0) &&
    String(editData.value.angle).length != 0
  ) {
    CNotification.openWarning(t("label_strip_trace_05")); //行、列和旋转角度不能同时选择
    return;
  }
  //点击多次会将缓存的数据更新乱掉 所以预览只能在最原始的数据上预览一次；想再次预览必须要点击重置按钮或者双击wafer列表
  previewDisabled.value = true;
  loading.value = true;
  request({
    method: "post",
    url: "/api/StripMap/HandleStripWaferOffSet",
    reqData: {
      X: editData.value.columnCount,
      Y: editData.value.rowCount,
      WAFER_ID: waferInfo.value.WAFER_ID,
      MODEL_ID: waferInfo.value.MODEL_ID,
      DEVICE_ID: waferInfo.value.DEVICE_ID,
      EQP_ID: waferInfo.value.EQP_ID,
      CURR_PASS: waferInfo.value.CURR_PASS,
      BIN_SELECTED: selectedBinInfoList.value,
      WAFER_ANGLE: editData.value.angle, //角度预览
      WaferBinPointList: waferBinPointList.value,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (data.IsOk) {
        waferBinPointList.value = data.WaferBinPointList; //更新Wafer坐标所对应的Bin信息
        stripDataList.value = data.StripDataList; //更新当前Wafer所对应的所有Strip数据
        stripTransferMap.value = data.stripTransferMap;
        waferImgToEqpLocation.value = data.LocationToImgMapping;
        if (editData.value.angle != "") {
          //如果旋转角度有值则赋值
          previewAngle.value = editData.value.angle;
        }
        editData.value.xAxis =
          Number(editData.value.xAxis) +
          Number(editData.value.columnCount ?? 0);
        editData.value.yAxis =
          Number(editData.value.yAxis) + Number(editData.value.rowCount ?? 0);
        const origin = refWafer.value.transformLoc(
          `${editData.value.xAxis},${editData.value.yAxis}`
        );
        handleWaferTrace(origin.split(",").join(", "));
        dieSearch();
        CNotification.execSuccess();
        loading.value = false;
      } else {
        CNotification.openFailed(data.Msg);
      }
    })
    .catch(() => {
      loading.value = false;
    });

  //预览前将基板图隐藏
  // this.collapse = false;
};

//重置方法
const cleanParamAction = () => {
  previewDisabled.value = false;
  clearParams();
  stripList.value = []; //清除基板列表的数据
  waferCellDblClick(selectedRow.value);
  previewAngle.value = 0;
};

//表头字段映射
const dataMapping = (data) => {
  return data.map((obj) =>
    Object.fromEntries(
      Object.entries(obj).map(([key, value]) => [mapField[key] || key, value])
    )
  );
};

//下载Excel文件
const downLoadExcel = (data) => {
  const exportData = dataMapping(data);
  //创建一个新的工作簿
  const workbook = XLSX.utils.book_new();

  //生成工作表
  const worksheet = XLSX.utils.json_to_sheet(exportData);
  // 将工作表添加到工作簿中
  XLSX.utils.book_append_sheet(workbook, worksheet, "Sheet1");
  // 将工作簿写入文件
  XLSX.writeFile(workbook, "2D转移记录.xls");
};

//转移记录导出
const exportPointEvent = () => {
  if (stripDataList.value.length == 0 || waferImgToEqpLocation.value == 0) {
    CNotification.openWarning("请选择Wafer列表后,在导出数据!");
  } else {
    loading.value = true;
    request({
      method: "post",
      url: "/api/StripMap/ExportStripTranserData",
      reqData: {
        StripDataList: stripDataList.value,
        WaferBinPointList: waferBinPointList.value,
        waferImgToEqpLocation: waferImgToEqpLocation.value,
        waferImgToPersonLocation: waferImgToPersonLocation.value,
      },
    })
      .then((res) => {
        const { data } = { ...res };
        if (!data.list || data.list?.length == 0) {
          CNotification.openWarning(t("alert_exportdata_not_find"));
        }
        downLoadExcel(data.list);
        loading.value = false;
      })
      .catch(() => {
        loading.value = false;
      });
  }
};

//打印功能
const printStripMap = () => {
  //判断“基板编号”表格中是否有数据
  if (stripList.value.length == 0) {
    CNotification.openWarning(t("alert_strip_tracelist_02"));
    return;
  } else {
    dialogVisible.value = true;
    stripMapDataList.value = [];
    stripDataList.value.map((e) => {
      stripList.value.map((item) => {
        if (item.STRIP_ID == e.STRIP_ID) {
          let stripMapData = {
            stripid: e.STRIP_ID,
            eqpId: e.EQP_ID,
            modelId: e.MODEL_ID,
            eventTime: e.EVENT_TIME,
            cellGrades: e.CELL_GRADES,
            row: e.ROWS,
            column: e.COLUMNS,
            block: e.BLOCK,
            colormapping: colormapping.value,
          };
          stripMapDataList.value.push(stripMapData);
        }
      });
    });
    printStripCount.value = stripMapDataList.value.length;
    //调用组件的打印方法
  }
};

//打印
const print = () => {
  refPrintstrip.value.print();
};

//晶圆角度改变事件
const waferAngleChangeEvent = () => {
  if (waferAngle.value || waferAngle.value == 0) {
    previewAngle.value = waferAngle.value;
  }
};
</script>

<template>
  <div class="strip-map-transfer-box">
    <div class="strip-map-transfer-header">
      <el-form label-width="90">
        <el-row>
          <el-form-item :label="t('frm_item_strip_trace_lotId')">
            <el-input
              v-model="lotId"
              :placeholder="t('Strip_Edit_Message_02')"
            ></el-input>
          </el-form-item>
          <el-form-item :label="t('frm_item_strip_trace_waferId')">
            <el-input v-model="waferId"></el-input>
          </el-form-item>
          <el-form-item :label="t('frm_item_strip_trace_stripId')">
            <el-input v-model="stripId"></el-input>
          </el-form-item>
          <el-form-item label-width="10">
            <el-button @click="query">{{ t("frm_item_query") }}</el-button>
            <el-button @click="printStripMap">{{
              t("frm_item_print")
            }}</el-button>
            <el-button @click="dieSearch">{{
              t("frm_item_dieQuery")
            }}</el-button>
            <el-button @click="exportPointEvent">{{
              t("btn_export_point")
            }}</el-button>
          </el-form-item>
        </el-row>
        <el-row>
          <el-form-item :label="t('frm_item_strip_trace_direction')">
            <el-select v-model="operaDirection">
              <el-option
                v-for="(item, index) in operaDirectionList"
                :key="index"
                :label="item.label"
                :value="item.value"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item :label="t('frm_item_strip_trace_waferAngle')">
            <el-select v-model="waferAngle" @change="waferAngleChangeEvent">
              <el-option
                v-for="(item, index) in waferAngleList"
                :key="index"
                :label="item.label"
                :value="item.value"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-row>
      </el-form>
    </div>
    <div class="strip-map-transfer-body">
      <div class="transfer-body-aside">
        <el-table
          border
          stripe
          :data="waferMapList"
          :height="tableHeight * 0.45"
          @row-dblclick="waferCellDblClick"
        >
          <el-table-column
            :label="t('tb_menu_index')"
            type="index"
            fixed="left"
            width="55"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_waferId')"
            prop="WAFER_ID"
            width="100"
            fixed="left"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_eqpId')"
            width="100"
            prop="EQP_ID"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_modelId')"
            width="100"
            prop="MODEL_ID"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_currPass')"
            width="100"
            prop="CURR_PASS"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_totalPass')"
            width="100"
            prop="TOTAL_PASS"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_deviceid')"
            width="100"
            prop="DEVICE_ID"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_fnloc')"
            width="100"
            prop="FNLOC"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_ffrot')"
            width="100"
            prop="FFROT"
          ></el-table-column>
        </el-table>

        <!-- ShowWaferMap中获取数据 -->
        <el-table
          border
          :data="stripList"
          @row-dblclick="stripCellDblClick"
          style="height: calc(100vh - 590px)"
        >
          <el-table-column
            :label="t('tb_menu_index')"
            type="index"
            fixed="left"
            width="55"
          ></el-table-column>
          <el-table-column
            :label="t('tb_strip_trace_stripId')"
            prop="STRIP_ID"
          ></el-table-column>
        </el-table>
      </div>
      <div class="transfer-body-main">
        <div class="main-header">
          <div class="main-header-left">
            <span class="strip-map-transfer-label">{{
              t("frm_item_strip_trace_row")
            }}</span>
            <el-input-number
              v-model="editData.rowCount"
              controls-position="right"
              style="width: 80px"
            ></el-input-number>

            <span class="strip-map-transfer-label">{{
              t("frm_item_strip_trace_column")
            }}</span>
            <el-input-number
              v-model="editData.columnCount"
              controls-position="right"
              style="width: 80px"
            ></el-input-number>

            <span class="strip-map-transfer-label">{{
              t("lable_wafer_angle")
            }}</span>
            <el-select
              v-model="editData.angle"
              style="width: 100px; margin-right: 15px"
            >
              <el-option
                v-for="(item, index) in AngleList"
                :key="index"
                :label="item.label"
                :value="item.value"
              ></el-option>
            </el-select>

            <!-- 预览功能 -->
            <el-button
              @click="handleOffSet"
              :disabled="previewDisabled"
              v-loading.fullscreen.lock="loading"
              >{{ t("frm_item_strip_trace_preview") }}</el-button
            >

            <!-- 重置功能 -->
            <el-button @click="cleanParamAction">{{
              t("frm_item_strip_trace_reset")
            }}</el-button>
          </div>
          <div class="main-header-right">
            <span class="strip-map-transfer-label">{{
              t("frm_item_strip_trace_x")
            }}</span>
            <el-input-number
              v-model="editData.xAxis"
              controls-position="right"
              style="width: 80px"
            ></el-input-number>

            <span class="strip-map-transfer-label">{{
              t("frm_item_strip_trace_y")
            }}</span>
            <el-input-number
              v-model="editData.yAxis"
              controls-position="right"
              style="width: 80px"
            ></el-input-number>
          </div>
        </div>
        <div class="main-body">
          <div class="wafer-box">
            <CWafer
              id="waferMapView"
              ref="refWafer"
              :waferMapData="waferMapData"
              :isCross="true"
              :isTrace="true"
              :interactive="true"
              :isMultiple="false"
              :isShowRuler="true"
              :waferAngle="previewAngle"
              @dieclick="pointerPosition"
            ></CWafer>
          </div>

          <div class="strip-box">
            <CStrip
              id="stripmap"
              ref="refStrip"
              :stripMapData="stripMapData"
              :interactive="true"
              :isShowLoacation="true"
              :ww="ww"
              :hh="hh"
              :gap="gap"
              :isTrace="true"
              :isCross="false"
              @HandleTrace="handleStripTrace"
            >
            </CStrip>
          </div>
        </div>
      </div>
    </div>
    <el-dialog v-model="dialogVisible" title="打印">
      <el-button @click="print">打印</el-button>
      <div class="print-box">
        <CStripHistWithPage
          ref="refPrintstrip"
          id="printStripHist"
          :ww="20"
          :hh="20"
          :gap="2"
          :total="printStripCount"
          :stripMapDataList="stripMapDataList"
        ></CStripHistWithPage>
      </div>
    </el-dialog>
  </div>
</template>

<style lang="scss" scoped>
.xnebula .strip-map-transfer-box {
  padding: calc(16px - var(--theme-two-columns))
    calc(16px - var(--theme-two-columns)) 0;
}
.strip-map-transfer-box {
  .strip-map-transfer-header {
    // background-color: palevioletred;
  }
  .strip-map-transfer-body {
    display: flex;
    .transfer-body-aside {
      width: 260px;
    }
    .transfer-body-main {
      flex: 1;
      .main-header {
        display: flex;
        .main-header-left {
          flex: 1;
          align-items: center;
          > * {
            margin-bottom: 10px;
          }
        }
        .main-header-right {
          align-items: center;

          justify-content: flex-end;
        }
        .strip-map-transfer-label {
          display: inline-flex;
          justify-content: flex-end;
          align-items: flex-start;
          flex: 0 0 auto;
          // font-size: var(--el-form-label-font-size);
          // color: var(--el-text-color-regular);
          height: 32px;
          line-height: 32px;
          padding: 0 12px 0 0;
          box-sizing: border-box;
          margin-left: 5px;
        }
      }
      .main-body {
        margin-top: 10px;
        width: calc(100vw - 505px);
        height: calc(100vh - 320px);
        .wafer-box {
          height: calc(100vh - 450px);
        }
        .strip-box {
          height: calc(100vh - 820px);
        }
      }
    }
  }
  .print-box {
    overflow: scroll;
  }
}
</style>
