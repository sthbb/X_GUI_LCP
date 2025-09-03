<script setup>
import { toRef, ref, defineExpose, onMounted, watch } from "vue";
import CStripHistWithPage from "@/widgets/striphistwithpage";

import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
import { Utils } from "@lcp/xrenderer";

const { request } = Utils;
const { WidgetRegister } = Registers;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const common = WidgetRegister.registCommon(Definition, props);
const { scopedData, methods } = common;

//接收父组件传过来的批次编号
const lotId = ref("");
const refIsShow = toRef(props, "isShow");
const refWw = toRef(props, "ww");
const refHh = toRef(props, "hh");
const refGap = toRef(props, "gap");
const refLotId = toRef(props, "lotId");
const refStripId = toRef(props, "stripId");
//基板列表
const stripList = ref([]);
//基板履历
const stripMapDataList = ref([]);
//
const totalResult = ref(0);

//双击strip履历弹框中基板列表数据触发
const handleStripidSelected = (row) => {
  stripMapDataList.value = [];
  getStripMapDatas({ STRIP_ID: row.STRIP_ID, LOT_ID: refLotId.value });
};

//获取基板映射数据
const getStripMapDatas = (val) => {
  request({
    method: "post",
    url: "/api/StripMap/QueryStripMapHistByStripID",
    reqData: { STRIP_ID: val.STRIP_ID, LOT_ID: refLotId.value },
  }).then((res) => {
    const { data } = { ...res };
    stripMapDataList.value = data.list.map((item) => {
      return {
        stripid: item.StripMap.STRIP_ID,
        eqpId: item.StripMap.EQP_ID,
        modelId: item.StripMap.MODEL_ID,
        eqpType: item.StripMap.EQP_TYPE,
        eventName: item.StripMap.EVENT_NAME,
        eventTime: item.StripMap.EVENT_TIME,
        eventUser: item.StripMap.EVENT_USER,
        cellGrades: item.StripMap.CELL_GRADES,
        row: item.StripMap.ROWS,
        column: item.StripMap.COLUMNS,
        block: item.StripMap.BLOCK,
        colormapping: item.colormapping,
      };
    });
    totalResult.value = stripMapDataList.value.length;
  });
};

//获取左侧基板数据
const getStripDatas = (val) => {
  request({
    method: "post",
    url: "/api/StripMap/QueryStripIDListByLot",
    reqData: { LOT_ID: val.LOT_ID },
  }).then((res) => {
    const { data } = { ...res };
    if (data.IsOk) {
      stripList.value = data.records;
    }
  });
};

onMounted(() => {
  getStripMapDatas({ STRIP_ID: refStripId.value, LOT_ID: refLotId.value });
  getStripDatas({ STRIP_ID: refStripId.value, LOT_ID: refLotId.value });
});
</script>

<template>
  <!-- strip履历弹框中的内容 -->
  <div class="strip-hist-modal">
    <div class="strip-hist-modal-aside">
      <el-table border :data="stripList" @row-click="handleStripidSelected">
        <el-table-column
          prop="STRIP_ID"
          label="基板列表"
          align="center"
          min-width="200"
        ></el-table-column>
      </el-table>
    </div>
    <div class="strip-hist-modal-main">
      <CStripHistWithPage
        id="stripHistWithPage"
        :ww="refWw"
        :hh="refHh"
        :gap="refGap"
        :total="totalResult"
        :stripMapDataList="stripMapDataList"
      ></CStripHistWithPage>
    </div>
  </div>
</template>

<style lang="scss" scoped>
/* //strip履历弹框样式 */
.strip-hist-modal {
  height: 67vh;
  display: flex;
  overflow: auto;
  .strip-hist-modal-aside {
    width: 200px;
    height: 100%;
    overflow: auto;
  }
  .strip-hist-modal-main {
    flex: 1;
    overflow: auto;
  }
}
</style>
