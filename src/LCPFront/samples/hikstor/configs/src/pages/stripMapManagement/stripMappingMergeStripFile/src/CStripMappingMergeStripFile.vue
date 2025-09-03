<script setup>
// strip来料绑定
import { ref } from "vue";
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import CNotification from "@/widgets/__notification";
import { request } from "@lcp/xrenderer/utils/index.js";
import { components } from "@lcp/xwidgets";

const { CStrip, CTag } = { ...components };
const { t } = I18n.useTranslate();
const stripId = ref("CRS2245N006.007-03");
//来料文件名
const fileName = ref("");
//在线基板信息
const currentStripData = ref({});
//基板图显示的高度
const stripHeight = ref((window.innerHeight - 250) / 2 + "px");
//来料基板信息
const orginalStripInfo = ref({ colormapping: { 0: "FFFF00", 1: "0000FF" } }); //这个是颜色定义，根据需求更改
//合并后的基板信息
const mergedStripdata = ref({});

//查询基板信息
const queryStripMapByStripId = () => {
  //判断的基板编号是否为空
  if (!stripId.value) {
    clearStripData();
    CNotification.openWarning(t("alert_strip_map_dieIdSearch_001"));
  }

  //判断输入的基板编号格式是否正确
  if (
    stripId.value.indexOf(".") <= 0 ||
    stripId.value.indexOf("-") <= 0 ||
    stripId.value.split("-")[0].split(".")[0]?.length != 11 ||
    stripId.value.split("-")[0].split(".")[1]?.length != 3 ||
    stripId.value.split("-")[1]?.length <= 0
  ) {
    CNotification.openWarning(t("alert_strip_map_trace_003")); //"输入的基板编号不正确！"
    clearStripData();
    return;
  }

  request({
    method: "post",
    url: "/api/StripMap/QueryStripMapByStripId",
    reqData: { STRIP_ID: stripId.value },
  }).then((res) => {
    const { data } = { ...res };
    if (!data.stripMapInfo) {
      clearStripData();

      CNotification.openWarning(t("Not_Find_Data"));
      return;
    } else {
      currentStripData.value = {
        stripid: data.stripMapInfo.STRIP_ID,
        cellGrades: data.stripMapInfo.CELL_GRADES,
        row: data.stripMapInfo.ROWS,
        column: data.stripMapInfo.COLUMNS,
        block: data.stripMapInfo.BLOCK,
        colormapping: data.colormapping,
        goodCode: data.gooddefectcode,
        dummyCode: data.dummydefectcode,
      };
      if (data.stripMapInfo.FILE_NAME != "") {
        fileName.value = data.stripMapInfo.FILE_NAME;
        queryStrip();
      } else {
        fileName.value = null;
      }
    }
  });
};

//来料基板查询
const queryStrip = () => {
  if (!stripId.value) {
    CNotification.openWarning(t("title_strip_edit_07"));
    clearOrginalStripdata();
    mergedStripdata.value = null;
    return;
  }

  request({
    method: "get",
    url: "/api/StripMap/GetStripMapByStripIdFormStripMap",
    reqData: { stripId: fileName.value },
  }).then((res) => {
    const { data } = { ...res };
    if (data.IsOk) {
      if (data.list[0].EQP_ID) {
        CNotification.openWarning(t("tb_strip_not_incomingStrip"));
        clearOrginalStripdata();
        mergedStripdata.value = null;
        return;
      }
      orginalStripInfo.value = {
        stripid: data.list[0].STRIP_ID,
        cellGrades: data.list[0].CELL_GRADES,
        row: data.list[0].ROWS,
        column: data.list[0].COLUMNS,
        block: data.list[0].BLOCK,
        colormapping: { 0: "FFFF00", 1: "0000FF" },
      };
      mergingStripMap();
    } else {
      clearOrginalStripdata();
      mergedStripdata.value = null;
      CNotification.openWarning(t("Not_Find_Data"));
    }
  });
};

//清除来料基板信息
const clearOrginalStripdata = () => {
  orginalStripInfo.value = { colormapping: { 0: "FFFF00", 1: "0000FF" } };
};
//清除三块基板的信息
const clearStripData = () => {
  currentStripData.value = null;
  mergedStripdata.value = null;
  clearOrginalStripdata();
};

//合并功能 仅前端展示合并后的基板图
const mergingStripMap = () => {
  if (
    !currentStripData.value.cellGrades ||
    !orginalStripInfo.value.cellGrades
  ) {
    return;
  }
  if (
    currentStripData.value.row !== orginalStripInfo.value.row &&
    currentStripData.value.column !== orginalStripInfo.value.column
  ) {
    CNotification.openWarning(t("tb_different_row_col"));
    return;
  }
  let modifyCode = "";
  modifyCode = "9"; //X-OUT
  let lstStripCodes = currentStripData.value.cellGrades.split(","); //在线数据
  let lstFileCodes = orginalStripInfo.value.cellGrades.split(","); //文件数据
  let lstFinalCodes = []; //合并后数据
  for (let y = 0; y < currentStripData.value.column; y++) {
    for (let x = 0; x < currentStripData.value.row; x++) {
      if (
        lstFileCodes[x + y * currentStripData.value.row] == "1" &&
        (lstStripCodes[x + y * currentStripData.value.row] ==
          currentStripData.value.goodCode ||
          lstStripCodes[x + y * currentStripData.value.row] ==
            currentStripData.value.dummyCode)
      ) {
        lstFinalCodes.push(modifyCode);
      } else {
        lstFinalCodes.push(lstStripCodes[x + y * currentStripData.value.row]);
      }
    }
  }
  mergedStripdata.value = {
    stripid: currentStripData.value.stripid,
    cellGrades: lstFinalCodes.join(","),
    row: currentStripData.value.row,
    column: currentStripData.value.column,
    block: currentStripData.value.block,
    colormapping: currentStripData.value.colormapping,
  };
};
</script>

<template>
  <div class="stripMap-mergeStripFile-box">
    <div>
      <el-form :inline="true">
        <el-row>
          <el-col :span="12">
            <el-form-item
              :label="t('frm_item_strip_edit_stripId')"
              label-width="70px"
            >
              <el-input v-model="stripId" style="width: 180px"> </el-input>
            </el-form-item>
            <el-form-item>
              <el-button @click="queryStripMapByStripId">{{
                t("frm_item_query")
              }}</el-button>
            </el-form-item>
          </el-col>
          <el-col :span="7">
            <el-form-item :label="t('tb_strip_dieTrace_substrateId')">
              <el-input v-model="fileName" style="width: 180px"></el-input>
            </el-form-item>
            <el-form-item>
              <el-button @click="queryStripMapByStripId">{{
                t("frm_item_query")
              }}</el-button>
            </el-form-item>
          </el-col>
          <el-col :span="5">
            <el-form-item>
              <CTag
                id="we"
                name="tag1"
                displayMode="status"
                :style="{
                  'background-color': 'yellow',
                  border: '1px solid black',
                  'margin-right': '5px',
                }"
              >
                DUMMY</CTag
              >
              <CTag
                id="we"
                name="tag1"
                displayMode="status"
                :style="{
                  'background-color': 'red',
                  border: '1px solid black',
                  'margin-right': '5px',
                }"
              >
                REJECT</CTag
              >
              <CTag
                id="we"
                name="tag1"
                displayMode="status"
                :style="{
                  'background-color': 'dodgerblue',
                  border: '1px solid black',
                }"
              >
                X-OUT</CTag
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <div class="stripMap-mergeStripFile-Strip-box">
      <div class="current-strip-box">
        <span>{{ t("tb_online_strip") }} </span>
        <div class="current-strip">
          <CStrip
            name="strip1"
            id="strip1"
            :ww="20"
            :hh="20"
            :gap="2"
            :isMultiSelected="false"
            :stripMapData="currentStripData"
          ></CStrip>
        </div>
      </div>
      <div class="original-strip-box">
        <span>{{ t("tb_incoming_strip") }}</span>
        <div class="original-strip">
          <CStrip
            name="strip2"
            id="strip2"
            :ww="20"
            :hh="20"
            :gap="2"
            :isMultiSelected="false"
            :stripMapData="orginalStripInfo"
          ></CStrip>
        </div>
      </div>
    </div>
    <div class="strip-tool">
      <i class="fa fa-arrow-down fa-2x" style="margin: 0px 50px"></i>
    </div>
    <div>
      <div class="merge-strip">
        <span>{{ t("tb_after_merger") }}Strip</span>

        <CStrip
          name="strip3"
          id="strip3"
          :ww="20"
          :hh="20"
          :gap="2"
          :isMultiSelected="false"
          :stripMapData="mergedStripdata"
        ></CStrip>
      </div>
    </div>
  </div>
</template>
<style lang="scss" scoped>
.stripMap-mergeStripFile-box {
  .stripMap-mergeStripFile-header {
    display: flex;
    .header-left {
      flex: 1;
    }
    .header-right {
      flex: 1;
    }
  }
  .stripMap-mergeStripFile-Strip-box {
    min-height: 35vh;
    .current-strip-box {
      width: 40vw;
      display: inline-block;
      vertical-align: top;
      .current-strip {
        margin: 8px;
        overflow: auto;
      }
    }
    .original-strip-box {
      width: 40vw;
      display: inline-block;
      vertical-align: top;
      .original-strip {
        margin: 8px;
        overflow: auto;
      }
    }
  }
  .strip-tool {
    height: 25px;
    display: flex;
    justify-content: center;
    align-items: center;
  }
  .merge-strip {
    overflow: auto;
    margin: 8px;
  }
}
</style>
