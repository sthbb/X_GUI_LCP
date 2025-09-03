<script setup>
// stripMap修改
import { ref, reactive } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import CNotification from "@/widgets/__notification";
import { components } from "@lcp/xwidgets";
import CStripHistModal from "@/widgets/striphistmodal";
const { CStrip } = { ...components };

import { ElMessageBox } from "element-plus";

const { I18n } = Hooks;
const { t } = I18n.useTranslate();
const { request } = Utils;

const refStrip = ref(null);

const refStripHistModal = ref(null);
//批次号
const lotId = ref("AHX2219M026.003");
//基板编号
const stripId = ref(undefined);
//来料编号
const fileName = ref(undefined);
//拒料代码
const mesRejectCode = ref("");
const mesRejectCodeList = ref([]);
//数量统计
const statisticsData = ref({
  goodQty: "",
  ngQty: "",
  nodieQty: "",
  xoutQty: "",
  dummyQty: "",
});
//基板列表
const stripMapList = ref([]);
//基板块对应的编码（用DEFECT_CODE替换后的编码）集合
const dealCellGrades = ref([]);
//表格数据加载状态
const loading = ref(false);
//表格高度
const tableHeight = ref(window.innerHeight - 280);
//defectCode集合
const defectCodeList = ref([]);
//defectCode
const defectCode = ref("");
const stripEqpInfo = ref({
  lotId: "",
  lot_CurrPass: "",
  lot_TotalPass: "",
  lot_CurrModelId: "",
  lot_CurrEqpType: "",
  lot_LotOrderLine: "",
  lot_StripEqpId: "",
});
//打标机的CellGrades
const stripMapLaser = ref("");
//被选中的基板块坐标
const selectedBin = reactive({ x: "", y: "" });
//基板图信息
const stripData = ref({});
//是否平铺
const isTile = ref(true);
//选中基板
const clickStripRow = ref(null);
//是否显示更多记录弹框
const dialogVisible = ref(false);

//查询
const queryStripMapEdit = () => {
  //清除基板图
  stripData.value = {};
  //清空基板列表数据
  stripMapList.value = [];
  //清空拒料代码
  mesRejectCodeList.value = [];
  //清空dealCellGrades
  dealCellGrades.value = [];
  //清空数量统计信息
  statisticsData.value = {
    goodQty: "",
    ngQty: "",
    nodieQty: "",
    xoutQty: "",
    dummyQty: "",
  };
  if (!lotId.value && !stripId.value && !fileName.value) {
    CNotification.openWarning(t("alert_strip_map_generate_001")); //"请输入基板编号或者批次编号!"
    return;
  } else {
    //判断批次号的格式
    if ((lotId.value ?? "") !== "") {
      if (
        !lotId.value.indexOf(".") > 0 ||
        lotId.value.split(".")[0].length != 11 ||
        lotId.value.split(".")[1].length != 3
      ) {
        CNotification.openWarning(t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }
    }
    //判断基板号格式
    if ((stripId.value ?? "") !== "") {
      if (
        !stripId.value.indexOf(".") > 0 ||
        stripId.value.split("-")[0].split(".")[0].length != 11 ||
        stripId.value.split("-")[0].split(".")[1].length != 3
      ) {
        CNotification.openWarning(t("alert_strip_map_trace_003")); //"输入的基板编号不正确！"
        return;
      }
    }
    loading.value = true;
    request({
      method: "post",
      url: "/api/StripMap/QueryStripEdit",
      reqData: {
        LOT_ID: lotId.value,
        STRIP_ID: stripId.value ?? "",
        FILE_NAME: fileName.value ?? "",
      },
    })
      .then((res) => {
        loading.value = false;
        const { data } = { ...res };
        stripMapList.value = data.colStripIds;
        mesRejectCodeList.value = data.lstMesRejectCode;
        stripEqpInfo.value = {
          lotId: lotId.value,
          lot_CurrModelId: data.lot_CurrModelId,
          lot_CurrEqpType: data.lot_CurrEqpType,
          lot_CurrPass: data.lot_CurrPass,
          lot_TotalPass: data.lot_TotalPass,
          lot_LotOrderLine: data.lot_LotOrderLine,
          lot_StripEqpId: data.lot_StripEqpId,
        };
        clickStripRow.value = null;
        selectedBin.x = null;
        selectedBin.y = null;
      })
      .catch((error) => {
        console.log(error);
        clearStatisticsData();
        loading.value = false;
      });
  }
};

//双击“基板列表”表格单元行触发的事件
const handleStripSelected = (row) => {
  clickStripRow.value = row;
  lotId.value = row.LOT_ID;
  stripMapLaser.value = "";
  defectCodeList.value = [];
  dealCellGrades.value = []; //重置dealCellGrades中的数据
  selectedBin.x = "";
  selectedBin.y = "";
  request({
    method: "post",
    url: "/api/StripMap/QueryStripMapByStripId",
    reqData: {
      STRIP_ID: row.STRIP_ID,
      LOT_ID: stripEqpInfo.value.lotId,
      MODEL_ID: stripEqpInfo.value.lot_CurrModelId,
      EQP_TYPE: stripEqpInfo.value.lot_CurrEqpType,
      CURR_PASS: stripEqpInfo.value.lot_CurrPass,
      TOTAL_PASS: stripEqpInfo.value.lot_TotalPass,
      LOT_ORDERLINE: stripEqpInfo.value.lot_LotOrderLine,
      LOT_STATE: stripEqpInfo.value.lot_MesLotState,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (!data.IsOk) {
        stripData.value = {};
        statisticsData.value = {
          goodQty: 0,
          dummyQty: 0,
          xoutQty: 0,
          ngQty: 0,
          nodieQty: 0,
        };
        CNotification.openFailed(data.Msg);
        loading.value = false;
        return;
      }
      const newDefectCodeList = [];
      for (let key in data.modifycodelist) {
        newDefectCodeList.push({
          label: key,
          value: data.modifycodelist[key],
          disabled: key === "X-OUT",
        });
      }
      defectCodeList.value = newDefectCodeList;

      stripMapLaser.value = data.stripmaplaser;
      stripData.value = {
        stripid: data.stripMapInfo.STRIP_ID,
        eqpId: data.stripMapInfo.EQP_ID,
        modelId: data.stripMapInfo.MODEL_ID,
        eqpType: data.stripMapInfo.EQP_TYPE,
        eventUser: data.stripMapInfo.EVENT_USER,
        eventName: data.stripMapInfo.EVENT_NAME,
        eventTime: data.stripMapInfo.EVENT_TIME,
        cellGrades: data.stripMapInfo.CELL_GRADES,
        rejectRemark: data.currStripAlarmHist,
        row: data.stripMapInfo.ROWS,
        column: data.stripMapInfo.COLUMNS,
        block: data.stripMapInfo.BLOCK,
        colormapping: data.colormapping,
        goodCode: data.gooddefectcode,
        dummyCode: data.dummydefectcode,
        currentPass: data.stripMapInfo.CURR_PASS,
      };
      statisticsData.value = {
        goodQty: data.goodqty,
        dummyQty: data.dummyqty,
        xoutQty: data.xoutqty,
        ngQty: data.rejectqty,
        nodieQty: data.nodieqty,
      };
    })
    .catch((error) => {
      CNotification.openFailed(error);
    });
};

//清除好品数量、坏品数量、待料数量、Nodie数量的数据
const clearStatisticsData = () => {
  statisticsData.value = {
    goodQty: "",
    ngQty: "",
    nodieQty: "",
    xoutQty: "",
    dummyQty: "",
  };
};

//修改
const ConfigUpdate = () => {
  //如果DefectCode为空 则不能修改
  if ((defectCode.value ?? "") == "") {
    CNotification.openWarning(t("alert_strip_view_multi_03"));
    return;
  }
  //判断该批次号是否有拒料信息
  if (mesRejectCodeList.value.length != 0) {
    //任何状态修改成坏品（NoDie,X-out,R）都需要记录每个点的不良原因
    if (["N", "9", "R"].includes(defectCode.value) && !mesRejectCode.value) {
      CNotification.openWarning(t("alert_strip_view_multi_10"));
      return;
    }
  }
  //后续优化strip组件可以删掉该段代码
  const args = {
    args: {
      code: defectCode.value,
    },
  };
  refStrip.value.ConfigUpdate(args);
  mesRejectCode.value = null;
};
//处理是坏品（NoDie,X-out,R）的基板块
const HandleGradeIndexArr = (val) => {
  if (!val) {
    return;
  }
  for (let i = 0; i < val.length; i++) {
    let param = {
      stripInfo: clickStripRow.value,
      selectedGrades: val[i] + ";" + mesRejectCode.value,
    };
    dealCellGrades.value.push(param);
  }
};

//修改全部
const ConfigUpdateAll = () => {
  //如果DefectCode为空 则不能修改
  if ((defectCode.value ?? "") == "") {
    CNotification.openWarning(t("alert_strip_view_multi_03"));
    return;
  }
  //判断该批次号是否有拒料信息
  if (mesRejectCodeList.value.length != 0) {
    //任何状态修改成坏品（NoDie,X-out,R）都需要记录每个点的不良原因
    if (["N", "9", "R"].includes(defectCode.value) && !mesRejectCode.value) {
      CNotification.openWarning(t("alert_strip_view_multi_10"));
      return;
    }
  }
  //全部修改成坏品（NoDie,X-out,R）的基板
  if (["N", "9", "R"].includes(defectCode.value)) {
    let allCellGrades = stripData.value["cellGrades"].split(",");
    dealCellGrades.value = allCellGrades.map((item, index) => {
      let param = {
        stripInfo: clickStripRow.value,
        selectedGrades: index + ";" + mesRejectCode.value,
      };
      return param;
    });
  } else {
    dealCellGrades.value = [];
  }
  //后续优化strip组件可以删掉该段代码
  const args = {
    args: {
      code: defectCode.value,
    },
  };
  refStrip.value.ConfigUpdateAll(args);
};

//还原
const ConfigRestore = () => {
  dealCellGrades.value = [];
  refStrip.value.configRestore();
};

//保存
const ConfigSave = () => {
  refStrip.value.ConfigSave();
};

//修改并保存基板块的状态
const handleSaveStrip = (val) => {
  ElMessageBox.confirm(t("alert_strip_edit_001"), "Warning", {
    confirmButtonText: "确认",
    cancelButtonText: "取消",
    type: "warning",
  }).then(() => {
    let manualAlarmList = [];
    //该批次号有拒料代码 需要保存拒料信息
    if (mesRejectCodeList.value.length != 0) {
      manualAlarmList = dealCellGrades.value;
    }
    let stripPageV = {
      STRIP_ID: stripData.value.stripid,
      LOT_ID: stripEqpInfo.value.lotId,
      CELL_GRADES: val,
      EVENT_USER: "", //this.$storage.user.get().user_id,
      MODEL_ID: stripEqpInfo.value.lot_CurrModelId,
      EQP_TYPE: stripEqpInfo.value.lot_CurrEqpType,
      CURR_PASS: stripEqpInfo.value.lot_CurrPass,
      TOTAL_PASS: stripEqpInfo.value.lot_TotalPass,
      LOT_ORDERLINE: stripEqpInfo.value.lot_LotOrderLine,
      EQP_ID: stripEqpInfo.value.lot_StripEqpId,
      GOODCODE: stripData.value.goodCode,
      DUMMYCODE: stripData.value.dummyCode,
      EVENT_NAME: "StripModify",
      //CELL_GRADES_LAST: "", // this.stripMapHistDatas[0]?.cellGrades,
      CELL_GRADES_LASER: stripMapLaser.value,
    };
    request({
      method: "post",
      url: "/api/StripMap/UpdateStripMapByStripId",
      reqData: {
        stripPageV: stripPageV,
        stripAlarmList: manualAlarmList,
      },
    })
      .then((res) => {
        const { data } = { ...res };
        if (data.IsOk) {
          CNotification.execSuccess();
          handleStripSelected(clickStripRow.value);
        } else {
          CNotification.openFailed(data.Msg);
        }
      })
      .catch(() => {});
  });
};
//鼠标移到基板上显示基板坐标
const handleMouseOver = (val) => {
  if (val != null && val != undefined) {
    selectedBin.x = val.split(",")[0];
    selectedBin.y = val.split(",")[1];
  }
};

//更多记录
const getStripRecords = () => {
  if (clickStripRow.value == null) {
    CNotification.openWarning(t("alert_strip_map_edit_01")); //请选中基板列表数据
    return;
  }
  dialogVisible.value = true;
};
</script>

<template>
  <div class="strip-map-edit-box">
    <div class="strip-map-edit-header">
      <el-form :inline="true" label-width="90px">
        <div class="flex-box">
          <div>
            <!-- 批次号 -->
            <el-form-item :label="t('frm_item_strip_edit_lotId')">
              <el-input
                v-model="lotId"
                :input-style="{ width: '150px' }"
              ></el-input>
            </el-form-item>

            <!-- 基板编号 -->
            <el-form-item :label="t('frm_item_strip_edit_stripId')">
              <el-input
                v-model="stripId"
                :input-style="{ width: '150px' }"
              ></el-input>
            </el-form-item>

            <!-- 来料编号 -->
            <el-form-item :label="t('frm_item_strip_edit_income_stripId')">
              <el-input
                v-model="fileName"
                :input-style="{ width: '150px' }"
              ></el-input>
            </el-form-item>

            <!-- 查询 -->
            <el-form-item style="margin-left: 10px">
              <el-button @click="queryStripMapEdit">{{
                t("a_Query")
              }}</el-button>
            </el-form-item>

            <!-- 拒料代码 -->
            <el-form-item :label="t('frm_item_strip_edit_reject_code')">
              <el-select v-model="mesRejectCode">
                <el-option
                  v-for="(item, index) in mesRejectCodeList"
                  :key="index"
                  :value="item.DEFECT_CODE"
                  :label="item.CODE_NAME + '---' + item.REMARK"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item>
              <!-- 拒料代码及不良原因 条件必填提示 -->
              <span style="color: red">{{ t("title_strip_edit_06") }}</span>
            </el-form-item>
          </div>
          <div>
            <el-form :inline="true" label-width="90px">
              <!-- NoDie数量 -->
              <el-form-item :label="t('tb_strip_edit_noDieQty')" disabled>
                <el-input
                  v-model="statisticsData.nodieQty"
                  input-style="width:30px"
                  disabled
                ></el-input>
              </el-form-item>
              <!-- 好品数量 -->
              <el-form-item :label="t('tb_strip_edit_goodQty')" disabled>
                <el-input
                  v-model="statisticsData.goodQty"
                  input-style="width:30px"
                  disabled
                ></el-input>
              </el-form-item>
              <!-- 坏品数量 -->
              <el-form-item :label="t('tb_strip_edit_ngQty')" disabled>
                <el-input
                  v-model="statisticsData.ngQty"
                  input-style="width:30px"
                  disabled
                ></el-input>
              </el-form-item>
              <!-- XOUT数量 -->
              <el-form-item :label="t('tb_strip_edit_xOutQty')" disabled>
                <el-input
                  v-model="statisticsData.xoutQty"
                  input-style="width:30px"
                  disabled
                ></el-input>
              </el-form-item>
              <!-- 待料数量 -->
              <el-form-item :label="t('tb_strip_edit_dummyQty')">
                <el-input
                  v-model="statisticsData.dummyQty"
                  input-style="width:30px"
                  disabled
                ></el-input>
              </el-form-item>
              <!-- 更多记录 -->
              <el-form-item style="margin-left: 10px">
                <el-button @click="getStripRecords">{{
                  t("frm_item_see_more")
                }}</el-button>
              </el-form-item>
            </el-form>
          </div>
        </div>
      </el-form>
    </div>
    <div class="strip-map-edit-body">
      <div class="strip-map-edit-aside">
        <el-table
          :data="stripMapList"
          :height="tableHeight"
          v-loading="loading"
          highlight-current-row
          border
          @row-click="handleStripSelected"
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
          />
        </el-table>
      </div>
      <div class="strip-map-edit-main">
        <div class="main-header">
          <div class="main-header-left">
            <span class="strip-map-edit-label">{{
              t("frm_item_strip_edit_defectCode")
            }}</span>
            <el-select v-model="defectCode" style="width: 100px">
              <el-option
                v-for="item in defectCodeList"
                :key="item.value"
                :value="item.value"
                :label="item.label"
                :disabled="item.disabled"
              ></el-option>
            </el-select>

            <!-- 修改 -->
            <el-button style="margin-left: 10px" @click="ConfigUpdate">{{
              t("frm_item_strip_edit_mdf")
            }}</el-button>
            <!-- 修改全部 -->
            <el-button @click="ConfigUpdateAll">{{
              t("frm_item_strip_edit_mdfAll")
            }}</el-button>
            <!-- 还原 -->
            <el-button @click="ConfigRestore">{{
              t("frm_item_strip_edit_restore")
            }}</el-button>
            <!-- 保存 -->
            <el-button @click="ConfigSave">{{
              t("frm_item_strip_edit_save")
            }}</el-button>
          </div>
          <div class="main-header-right">
            <span class="strip-map-edit-label">{{ t("is_tile") }}</span>
            <el-switch
              v-model="isTile"
              :active-text="t('tb_menu_yes')"
              :inactive-text="t('tb_menu_no')"
              inline-prompt
            ></el-switch>
            <span class="strip-map-edit-label">{{ t("X:") }}</span>
            <el-input
              v-model="selectedBin.x"
              :disabled="!clickStripRow"
              style="width: 40px"
            ></el-input>
            <span class="strip-map-edit-label">{{ t("Y:") }}</span>
            <el-input
              v-model="selectedBin.y"
              :disabled="!clickStripRow"
              style="width: 40px; margin-right: 5px"
            ></el-input>

            <span class="legend good-legend">GOOD</span>
            <span class="legend dummy-legend">DUMMY</span>
            <span class="legend no-die-legend">NODIE</span>
            <span class="legend reject-legend">REJECT</span>
            <span class="legend x-out-legend">X-OUT</span>
          </div>
        </div>
        <div class="main-body">
          <div>
            <CStrip
              ref="refStrip"
              name="test"
              id="test"
              :ww="20"
              :hh="20"
              :gap="2"
              :stripMapData="stripData"
              :isTile="isTile"
              :isCross="false"
              :isShowStripDetail="true"
              @handleSaveStrip="handleSaveStrip"
              @HandleGradeIndexArr="HandleGradeIndexArr"
              @handleMouseOver="handleMouseOver"
            ></CStrip>
          </div>
        </div>
      </div>
      <el-dialog
        v-model="dialogVisible"
        :title="t('mu_striphist')"
        destroy-on-close
        width="1024px"
      >
        <CStripHistModal
          ref="refStripHistModal"
          id="test"
          :stripId="clickStripRow.STRIP_ID"
          :lotId="clickStripRow.LOT_ID"
        ></CStripHistModal>
      </el-dialog>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.xnebula .strip-map-edit-box {
  min-width: 1200px;
  padding: calc(16px - var(--theme-two-columns))
    calc(16px - var(--theme-two-columns)) 0;
}
.strip-map-edit-box {
  .strip-map-edit-header {
    background-color: var(--el-bg-color);
  }
  .strip-map-edit-body {
    display: flex;
    .strip-map-edit-aside {
      width: 240px;
    }
    .strip-map-edit-main {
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
        }
        // height: 50px;
        .strip-map-edit-label {
          display: inline-flex;
          justify-content: flex-end;
          align-items: flex-start;
          flex: 0 0 auto;
          font-size: var(--el-form-label-font-size);
          color: var(--el-text-color-regular);
          height: 32px;
          line-height: 32px;
          padding: 0 12px 0 0;
          box-sizing: border-box;
          margin-left: 5px;
        }
      }
      .main-body {
        margin-top: 10px;
      }
    }
  }

  .legend {
    display: inline-block;
    width: 53px;
    height: 20px;
    text-align: center;
    margin-left: 6px;
  }

  .good-legend {
    background-color: limegreen;
    border: 1px solid black;
  }

  .dummy-legend {
    background-color: yellow;
    border: 1px solid black;
  }

  .no-die-legend {
    background-color: transparent;
    border: 1px solid black;
  }

  .reject-legend {
    background-color: red;
    border: 1px solid black;
  }

  .x-out-legend {
    background-color: dodgerblue;
    border: 1px solid black;
  }
}
</style>
