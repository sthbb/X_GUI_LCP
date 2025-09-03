<script setup>
/**
 * 1 功能是hbox布局
 * 2 支持的参数是 gap:水平间距  align 水平方向  valign 垂直方向
 * 3 格子每一项 支持 align 水平方向  valign 垂直方向 class style
 * 4 支持自定义class style
 * 5 伸缩盒子的每一项中，可以定义其他的元素类型
 */
import { defineProps } from "vue";
import { XSchemaNode, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

const { getStyle, firstUpper } = Common;

const props = defineProps(Definition.propsDefinition);
const { dndKey, dndProp, t, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
</script>
<template>
  <div
    :class="[
      'c-hbox',
      'dnd-widget',
      'dnd-container',
      `c-hbox-${gap}`,
      `c-h-${align}`,
      `c-v-${valign}`,
      refClassName,
    ]"
    :style="getStyle(style)"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      v-for="item in columns"
      :key="item.id"
      :style="getStyle(item.style)"
      :class="['c-hbox-col', 'dnd-area', item.className]"
      :data-dnd-prop="dndProp('body')"
    >
      <XSchemaNode :config="item.body" />
    </div>
  </div>
</template>
