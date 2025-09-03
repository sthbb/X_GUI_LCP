<script setup>
/**
 * Created by DingLiangLiang on 2020/4/15.
 */
"use strict";
import * as echarts from "echarts/lib/echarts.js";
import { ref, toRef, onMounted, watch } from "vue";
// 引入折线图
import "echarts/lib/chart/line";
// 引入柱状图
import "echarts/lib/chart/bar";
// 引入极地图
import "echarts/lib/component/polar";
//引入饼图
import "echarts/lib/chart/pie";
import "echarts/lib/chart/gauge";
// 引入提示框和标题组件
import "echarts/lib/component/tooltip";
import "echarts/lib/component/title";
import "echarts/lib/component/toolbox";
import "echarts/lib/component/legend";
import "echarts/lib/component/markLine";
import "echarts/lib/component/markPoint";

const props = defineProps({
  options: Object,
  group: String,
});
const refOptions = toRef(props, "options");
const refGroup = toRef(props, "group");
const chartRef = ref(null); // 创建一个ref
watch(
  refOptions,
  () => {
    refresh();
  },
  { deep: true } // 深度监听
);
watch(refGroup, () => {
  refresh();
});
let echart = null;
const refresh = () => {
  if (refOptions.value) {
    echart.clear();
    echart.setOption(refOptions.value);
    if (refGroup.value) {
      echart.group = refGroup.value;
    }
  }
};

onMounted(() => {
  echart = echarts.init(chartRef.value);
  refresh();
});
</script>
<template>
  <div style="width: 100%; height: 100%" ref="chartRef"></div>
</template>
