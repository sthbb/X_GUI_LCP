<script setup>
/**
 * 1 功能是wrapper
 * 2 支持的参数是 size 间距大小  style 和 body中支持变量 从data中去取值
 * 3 支持自定义class style
 */
import { XSchemaNode, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

const { getStyle, getSourceData } = Common;

const props = defineProps(Definition.propsDefinition);
// const getData = getSourceData(props,scopedData.value)
//注册组件
const { dndKey, dndProp, scopedData, methods, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
</script>
<template>
  <div
    :class="[
      'c-wrapper',
      size,
      refClassName,
      'dnd-widget',
      'dnd-container',
      'dnd-area',
    ]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="dndProp('body')"
    :style="getStyle(style)"
    v-show="refVisible"
  >
    <XSchemaNode :config="body" />
  </div>
</template>
