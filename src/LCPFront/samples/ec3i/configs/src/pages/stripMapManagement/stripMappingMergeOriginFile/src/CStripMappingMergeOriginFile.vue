<script setup>
// strip来料更新
import { ref } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import { ElMessageBox } from "element-plus";
import CNotification from "@/widgets/__notification";
import { components } from "@lcp/xwidgets";

const { I18n } = Hooks;
const { request } = Utils;
const { CStrip, CTag } = { ...components };

const { t } = I18n.useTranslate();
const lotId = ref("CRS2245N006.007");
const stripId = ref("");
const stripIdList = ref([]);
//来料文件名
const fileName = ref("");
//用在"下一个"功能按钮
const stripIdIndex = ref(0);
//在线基板信息
const currentStripData = ref({});
//基板图显示的高度
const stripHeight = ref((window.innerHeight - 250) / 2 + "px");
//来料基板信息
const orginalStripInfo = ref({ colormapping: { 0: "FFFF00", 1: "0000FF" } }); //这个是颜色定义，根据需求更改
//合并后的基板信息
const mergedStripdata = ref({});

//查询
const queryStripMap = () => {
  if (!lotId.value) {
    CNotification.openWarning(t("alert_strip_editByLot_01"));
    currentStripData.value = null;
    return;
  }

  //判断批次号的格式
  if ((lotId.value ?? "") !== "") {
    if (
      !lotId.value.indexOf(".") > 0 ||
      lotId.value.split(".")[0]?.length != 11 ||
      lotId.value.split(".")[1]?.length != 3
    ) {
      CNotification.openWarning(t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
      return;
    }
  }

  request({
    method: "get",
    url: "/api/StripMap/GetStripIdByLotId",
    reqData: { lotId: lotId.value },
  }).then((res) => {
    if (res.data.list.length == 0) {
      stripId.value = null;
      stripIdList.value = [];
      currentStripData.value = null;
      CNotification.openWarning(t("Not_Find_Data"));
    } else {
      CNotification.openSuccess(t("alert_querySuccess"));
      stripIdList.value = res.data.list;
      stripId.value = stripIdList.value[0].value;
      queryStripMapByStripId();
    }
  });
};

//查询来料基板信息
const queryStripMapByStripId = () => {
  request({
    method: "post",
    url: "/api/StripMap/QueryStripMapByStripId",
    reqData: { STRIP_ID: stripId.value },
  }).then((res) => {
    const { data } = { ...res };
    if (!data.stripMapInfo) {
      currentStripData.value = null;
      CNotification.openWarning(data.Msg);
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
      mergingStripMap();
    }
  });
};

const handleTxtFile = (event) => {
  //清空来料基板数据
  // currentStripData.value = {};
  const file = event.target.files[0];
  const reader = new FileReader();
  reader.onload = () => {
    const fileContent = reader.result;
    //进行数据验证
    if (!fileContent.includes("Total Row NO")) {
      event.target.value = "";
      CNotification.openWarning(t("tb_file_txt_rows"));
      return;
    }
    if (!fileContent.includes("Total Col NO")) {
      event.target.value = "";
      CNotification.openWarning(t("tb_file_txt_cols"));
      return;
    }
    fileName.value = file.name;
    //上传的来料基板的信息
    let data = fileContent.split("\r\n");
    orginalStripInfo.value.row = Number(data[0].split(":")[1]);
    orginalStripInfo.value.column = Number(data[1].split(":")[1]);
    if (
      currentStripData.value?.row !== orginalStripInfo.value.row ||
      currentStripData.value?.column !== orginalStripInfo.value.column
    ) {
      event.target.value = "";
      CNotification.openWarning(t("strip_materials_update"));
      return;
    }
    orginalStripInfo.value.block = currentStripData.value.block;
    let cellGrades = [];
    for (let i = 3; i < data.length; i++) {
      cellGrades.push(data[i]);
    }
    cellGrades = Array.from(cellGrades.join("")).join(",");
    orginalStripInfo.value.cellGrades = cellGrades;
    mergingStripMap();
    event.target.value = "";
  };
  reader.readAsText(file);
};
//下一个
const nextStripMap = () => {
  if (stripIdList.value.length == 0) {
    CNotification.openWarning(t("tb_no_data_please"));
    return;
  }
  if (++stripIdIndex.value >= stripIdList.value.length) {
    stripIdIndex.value = 0;
  }
  fileName.value = null;
  stripId.value = stripIdList.value[stripIdIndex.value].value;
  queryStripMapByStripId();
  orginalStripInfo.value = { colormapping: { 0: "FFFF00", 1: "0000FF" } };
  mergedStripdata.value = {};
};
//合并功能 仅前端展示合并后的基板图
const mergingStripMap = () => {
  if (
    !currentStripData.value.cellGrades ||
    !orginalStripInfo.value?.cellGrades
  ) {
    return;
  }
  if (
    currentStripData.value.row !== orginalStripInfo.value.row &&
    currentStripData.value.column !== orginalStripInfo.value.column
  ) {
    CNotification.openWarning(t("tb_different_row_col"));
    mergedStripdata.value = null;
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

//合并功能 数据更新到数据库
const saveStripMap = () => {
  if (mergedStripdata.value.cellGrades == "") return;
  ElMessageBox.confirm(t("alert_strip_edit_001"), "Warning", {
    type: "warning",
  })
    .then(() => {
      if (
        mergedStripdata.value.cellGrades === currentStripData.value.cellGrades
      ) {
        CNotification.openWarning(t("tb_map_info_different"));
        return;
      } else {
        request({
          method: "post",
          url: "/api/StripMap/UpdateStripByStripId",
          reqData: {
            LOT_ID: lotId.value,
            STRIP_ID: mergedStripdata.value.stripid,
            CELL_GRADES: mergedStripdata.value.cellGrades,
            GOODCODE: mergedStripdata.value.goodCode,
            DUMMYCODE: mergedStripdata.value.dummyCode,
            FILE_NAME: fileName.value.split(".")[0],
          },
        }).then((res) => {
          const data = { ...res };
          if (data.IsOk === true) {
            CNotification.openSuccess(t("merge_success"));
          }
          queryStripMapByStripId();
        });
      }
    })
    .catch(() => {});
};
</script>

<template>
  <div class="stripMap-mergeOriginFile-box">
    <div class="stripMap-mergeOriginFile-header">
      <el-form :inline="true">
        <el-row>
          <el-col :span="13">
            <el-form-item
              :label="t('frm_item_strip_edit_lotId')"
              label-width="60px"
            >
              <el-input
                v-model="lotId"
                :input-style="{ width: '150px' }"
              ></el-input>
            </el-form-item>
            <el-form-item
              :label="t('frm_item_strip_edit_stripId')"
              label-width="90px"
            >
              <el-select v-model="stripId" disabled style="width: 180px">
                <el-option
                  v-for="(item, index) in stripIdList"
                  :key="index"
                  :label="item.label"
                  :value="item.value"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item style="margin-left: 30px">
              <el-button @click="queryStripMap">{{
                t("frm_item_query")
              }}</el-button>
            </el-form-item>
          </el-col>

          <el-col :span="6">
            <el-form-item>
              <el-input v-model="fileName" disabled></el-input>
            </el-form-item>
            <el-form-item>
              <div>
                <label for="fileInput" class="el-button"
                  >上传
                  <input
                    id="fileInput"
                    type="file"
                    ref="refFileInput"
                    style="opacity: 0; width: 0px"
                    @change="handleTxtFile"
                  />
                </label>
              </div>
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
    <div class="stripMap-mergeOriginFile-body">
      <el-row :style="{ minHeight: stripHeight }">
        <el-col :span="12">
          <span>{{ t("tb_online_strip") }} </span>
          <div style="overflow: auto; margin: 8px">
            <CStrip
              name="test"
              id="test"
              :ww="20"
              :hh="20"
              :gap="2"
              :stripMapData="currentStripData"
            ></CStrip>
          </div>
        </el-col>
        <el-col :span="12">
          <span>{{ t("tb_incoming_strip") }}</span>
          <div style="overflow: auto; margin: 8px">
            <CStrip
              name="test2"
              id="test2"
              :ww="20"
              :hh="20"
              :gap="2"
              :stripMapData="orginalStripInfo"
            ></CStrip>
          </div>
        </el-col>
      </el-row>
      <el-row
        style="
          height: 25px;
          display: flex;
          justify-content: center;
          align-items: center;
        "
      >
        <el-button @click="nextStripMap">{{ t("tb_next") }}</el-button>
        <el-button @click="saveStripMap">{{ t("tb_merge") }}</el-button>
      </el-row>
      <el-row :style="{ minHeight: stripHeight }">
        <el-col :span="24">
          <span>{{ t("tb_after_merger") }}Strip</span>
          <br />
          <div style="overflow: auto; margin: 8px">
            <CStrip
              name="test3"
              id="test3"
              :ww="20"
              :hh="20"
              :gap="2"
              :stripMapData="mergedStripdata"
            ></CStrip>
          </div>
        </el-col>
      </el-row>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.xnebula .stripMap-mergeOriginFile-box {
  padding: calc(16px - var(--theme-two-columns))
    calc(16px - var(--theme-two-columns)) 0;
}

.toolbar {
  height: 40px;
  display: flex;
  justify-content: center;
  align-items: center;
}
</style>
