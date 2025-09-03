<script setup>
import { defineProps, ref, watch } from "vue";
import CusTable from "./component/CusTable.vue";
import RecipeWire from "./component/RecipeWire.vue";
import {
  recipeCompareDefaultData,
  recipeLineData,
  basicStripConfig,
  getMax,
} from "./utils/initData.js";
import { Utils } from "@lcp/xrenderer";
import { Registers } from "@lcp/xwidgets";

const { FormItemRegister } = Registers;
const { request } = Utils;

const props = defineProps({
  isManual: Boolean,
  eqpId: String,
  recipeId: String,
  timeKey: String,
  wireM: {
    type: Array,
    default: () => [],
  },
  rectM: {
    type: Array,
    default: () => [],
  },
  paraHistM: {
    type: Array,
    default: () => [],
  },
});
const { t, scopedData } = FormItemRegister.registFormItem({}, props);
const activeName = ref("params");
const activeDrawName = ref("ORG");
let scale = ref(1);
const rowData = props.isManual ? {} : scopedData.value.evt.event; // timeKey 有值是自动比较的结果  无值是手动比较 手动比较最多可同时比较3份
// 初始化参数
let recipeCompareData = ref(recipeCompareDefaultData);
let showLine = ref(true);
let recipeCompareType = ref("all");
let graphyList = ref({
  basicStripConfig,
  golden: [],
  target: [],
});
// 获取分页数据
const getPagebyType = (type) => {
  return recipeCompareData.value.filter((v) => v.id === type)[0].page;
};
// 获取参数比较结果
const getParamCompare = async (page) => {
  return await request({
    method: "get",
    url: "/api/Rms/GetParaCheckResultHist",
    reqData: {
      page: page.pageCurrent,
      size: page.pageSize,
      timeKey: rowData.TIME_KEY,
    },
  });
};
// 获取坐标比较结果
const getLoctionCompare = async (page) => {
  return await request({
    method: "get",
    url: "/api/Rms/GetRecipeCoordinateCheck",
    reqData: {
      page: page.pageCurrent,
      size: page.pageSize,
      timeKey: rowData.TIME_KEY,
      eqpId: rowData.EQP_ID,
      recipeId: rowData.RECIPE_ID,
    },
  });
};
//获取WB焊线图的数据
const getRecipeWireCompare = async () => {
  const manualParams = {
    wireM: props.wireM,
    rectM: props.rectM,
  };
  const automaticParams = {
    timeKey: rowData.TIME_KEY,
    eqpId: rowData.EQP_ID,
    recipeId: rowData.RECIPE_ID,
  };
  const data =
    (await request({
      method: `${props.isManual ? "post" : "get"}`,
      url: `/api/Rms/${
        props.isManual
          ? "DoRecipeManualCompareData"
          : "GetRecipeWireCompareData"
      }`,
      reqData: props.isManual ? manualParams : automaticParams,
    })) || {};
  return data;
};
//获取比较数据  type为1参数比较结果 type为2坐标比较结果
const getCompare = async (type) => {
  const page = getPagebyType(type);
  const manualData = props[type === "params" ? "paraHistM" : "wireM"];
  const { data: getData = {} } = rowData.TIME_KEY
    ? type === "params"
      ? await getParamCompare(page)
      : await getLoctionCompare(page)
    : {};
  const data = rowData.TIME_KEY
    ? getData.data || []
    : manualData.slice(
        (page.pageCurrent - 1) * page.pageSize,
        page.pageCurrent * page.pageSize
      );
  const total = rowData.TIME_KEY ? getData.total : manualData.length;
  recipeCompareData.value = recipeCompareData.value.map((v) => {
    return {
      ...(type === v.id ? { ...v, data, page: { ...v.page, total } } : v),
    };
  });
};
// 获取WB焊线图的组合数据
const getRecipeWire = async () => {
  const { data = {} } = await getRecipeWireCompare();
  const golden = {
    lineList: data.Golden_ds.WIRE,
    rectList: data.Golden_ds.PLATE_ALIGN_POINT,
  };
  const target = {
    lineList: data.Current_ds.WIRE,
    rectList: data.Current_ds.PLATE_ALIGN_POINT,
  };
  const loc = getMax(data);
  graphyList.value = {
    golden,
    target,
    basicStripConfig: {
      ...graphyList.value.basicStripConfig,
      width: loc.width,
      height: loc.height,
    },
  };
};
// 分页
const pageChange = (id, param = {}) => {
  recipeCompareData.value = recipeCompareData.value.map((v) => {
    return { ...(id === v.id ? { ...v, page: { ...v.page, ...param } } : v) };
  });
  getCompare(id);
};
// 筛选线的类型
const filterLineType = (type) => {
  const types = new Map([
    ["ORG", "all"],
    ["Golden Off", "target"],
    ["Target Off", "golden"],
  ]);
  return types.get(type);
};
//tab切换
const tabClick = ({ paneName: type }) => {
  const recipeLineTypes = ["ORG", "Golden Off", "Target Off"];
  const wireSwitchTypes = ["Wire On", "Wire Off"];
  const scaleTypes = ["Scale Up", "Scale Down"];
  recipeCompareType.value = recipeLineTypes.includes(type)
    ? filterLineType(type)
    : recipeCompareType.value;
  showLine.value = wireSwitchTypes.includes(type)
    ? (showLine.value = type === "Wire On")
    : showLine.value;
  scaleTypes.includes(type) && scaleHandle(type === "Scale Up" ? "1" : "-1");
};
// 放大缩小
const scaleHandle = (direction) => {
  const step = direction > 0 ? +0.1 : -0.1;
  scale.value += step;
};
//获取初始化数据
const initData = () => {
  ["params", "locations"].forEach((v) => getCompare(v));
  getRecipeWire();
};
initData();
</script>
<template>
  <div class="recipe-compare-detail">
    <el-tabs v-model="activeDrawName" @tab-click="tabClick">
      <el-tab-pane
        v-for="item in recipeLineData"
        :label="t(item.label)"
        :name="item.id"
      >
        <div class="recipe-detail-item">
          <RecipeWire
            :graphyList="graphyList"
            :type="recipeCompareType"
            :showLine="showLine"
            :scale="scale"
          />
        </div>
      </el-tab-pane>
    </el-tabs>
    <el-tabs v-model="activeName">
      <el-tab-pane
        v-for="item in recipeCompareData"
        :label="t(item.label)"
        :name="item.id"
      >
        <CusTable
          :sourceData="item"
          @pageChange="
            (data) => {
              pageChange(item.id, data);
            }
          "
          class="recipe-detail-item"
        />
      </el-tab-pane>
    </el-tabs>
  </div>
</template>
<style scoped lang="scss">
.recipe-compare-detail {
  display: grid;
  grid-template-columns: 1fr 1fr;
  grid-column-gap: 20px;
  > div {
    width: 100%;
    overflow: hidden;
  }
  .recipe-detail-item {
    height: 500px;
    overflow: auto;
  }
}
</style>
