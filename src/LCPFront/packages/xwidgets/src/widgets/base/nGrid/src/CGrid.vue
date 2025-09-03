<script setup>
/**
 * 1 功能是grid布局
 * 2 支持的参数是 gap:水平间距  valign 垂直方向对齐   align水平方向对齐
 * 3 支持自定义class style
 * 4 伸缩盒子的每一项中，可以定义其他的元素类型
 */
import { ref, watch } from "vue";

import { XSchemaNode, Utils, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";
import CContainer from "@/widgets/base/container";

const { Identity } = Utils;
const { getStyle, firstUpper } = Common;

const props = defineProps(Definition.propsDefinition);
//注册组件
const { dndKey, dndProp, methods, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
const getClass = (item) => {
  let result = ["c-grid-col"];
  item.class && result.push(item.class);
  item.valign && result.push(`c-v-${item.valign}`);
  item.xl && result.push(`c-grid-col-xl${item.xl}`);
  item.lg && result.push(`c-grid-col-lg${item.lg}`);
  item.md && result.push(`c-grid-col-md${item.md}`);
  item.sm && result.push(`c-grid-col-sm${item.sm}`);
  item.xs && result.push(`c-grid-col-xs${item.xs}`);
  return result;
};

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
      v-for="(item, index) in props.grids"
      :key="item.index"
      :class="getClass(item)"
      :style="getStyle(item.style)"
    >
      <!-- <XSchemaNode :config="item" /> -->
      <CContainer
        :body="item.body"
        :newDndKey="item.dndKey || Identity.newDndKey() + index"
      />
    </div>
  </div>
</template>
