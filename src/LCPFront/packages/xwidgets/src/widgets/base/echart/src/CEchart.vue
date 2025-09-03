<template>
  <div
    :class="[
      'c-echart',
      'dnd-widget',
      'dnd-common',
      refClassName,
      { disabled: refDisabled },
    ]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :style="refStyle"
    v-show="refVisible"
  >
    <VChart ref="refChart" class="chart" :option="_refOptionData" autoresize />
  </div>
</template>

<script setup>
//分开封装原生的组件和非原生的echarts组件
//原生函数采用注入上下文reload方式来进行处理
import { ref, toRef, computed, defineExpose } from "vue";

import "echarts";
import "echarts-gl";
import VChart from "vue-echarts";

import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

import { Hooks } from "@lcp/xrenderer";

const { XEvtContext, Api, ClientPagination, WidgetExpressionProp } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
const {
  dndKey,
  refDisabled,
  refVisible,
  refClassName,
  Expr: { dataMapping },
  scopedData,
  methods,
} = WidgetRegister.registCommon(Definition, props);

//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
const {
  data,
  loading,
  p,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {
    chartData: [], //线性图表的默认数据
  },
  refVisible
});

const refStyle = toRef(props, "style");

//性能不好但可以使用
//高性能图表要单独写
const _refOptionData = computed(() => {
  //此处做data代换
  return dataMapping(props.option, data.value);
});

//refChart
const refChart = ref();

//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
  /**
   * 重新加载
   */
  async reload() {
    console.log("刷新cechart");
    //return refChart.value.setOption(_refOptionData.value, true);
    //强制刷新
    forceRefresh.value();
    //等待接口返回数据在往下执行
    await p.value;
    return data;
  },
});
</script>

<style scoped>
/* .chart {
  height: 100vh;
} */
.disabled {
  pointer-events: none;
}
</style>
