<script setup>
import { defineProps, ref, toRaw, defineExpose, toRef, onMounted } from "vue";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

import Plotly from "plotly.js-dist-min";

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const { scopedData, dndKey, methods } = WidgetRegister.registCommon(
  Definition,
  props
);

//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
});

const refPlotly = ref();

onMounted(() => {
  Plotly.newPlot(
    refPlotly.value,
    /* JSON object */ {
      data: [{ y: [1, 2, 3] }],
      layout: { height: "100%" },
    }
  );
});
</script>
<template>
  <div
    :class="['c-plotly', 'dnd-widget', 'dnd-common', 'border-box']"
    :data-dnd-key="dndKey"
  >
    <div ref="refPlotly" style="height: 500px; width: 600px"></div>
  </div>
</template>
