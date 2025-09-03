<script setup>
/**
 * 1 功能是grid布局
 * 2 支持的参数是 gap:水平间距  valign 垂直方向对齐   align水平方向对齐
 * 3 支持自定义class style
 * 4 伸缩盒子的每一项中，可以定义其他的元素类型
 */
import { defineProps, defineExpose, watch } from "vue";

import { XSchemaNode, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

const { getStyle, firstUpper } = Common;

const props = defineProps(Definition.propsDefinition);
//注册组件
const { dndKey, dndProp, scopedData, methods, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);

const getClass = (item) => {
  let result = ["c-grid-col", "dnd-area"];
  item.calss && result.push(item.calss);
  item.valign && result.push(`c-grid-col-${item.valign}`);
  result.push(`c-grid-col-xl${item.xl || 12 / props.columns.length}`);
  result.push(`c-grid-col-lg${item.lg || 12 / props.columns.length}`);
  result.push(`c-grid-col-md${item.md || 12 / props.columns.length}`);
  result.push(`c-grid-col-sm${item.sm || 12 / props.columns.length}`);
  result.push(`c-grid-col-xs${item.xs || 12 / props.columns.length}`);
  return result;
};
watch(
  () => props.cols,
  (newValue, oldValue) => {
    if (newValue > oldValue) {
      for (let i = 0; i < newValue - oldValue; i++) {
        props.body.push({});
      }
    } else if (newValue < oldValue) {
      props.body.slice(0, oldValue - newValue - 1);
    }
  }
);
defineExpose({
  ...methods, //通用函数导出
});
</script>
<template>
  <div
    :class="[
      'c-grid-box',
      'dnd-widget',
      'dnd-container',
      refClassName,
      `c-grid-${gap}`,
      `c-h-${align}`,
      `c-v-${valign}`,
    ]"
    :style="getStyle(style)"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      v-for="item in columns"
      :key="item.id"
      :class="getClass(item)"
      :style="getStyle(item.style)"
      :data-dnd-prop="dndProp('body')"
    >
      <slot name="defalut" :data="item.body">
        <XSchemaNode :config="item.body" />
      </slot>
    </div>
  </div>
</template>
