<script setup>
/**
 * 1 功能是容器盒子
 * 2 支持的参数是 wrapperComponent 容器标签名
 * 3 支持自定义class style
 * 4 容器盒子的每一项中，可以定义其他的元素类型
 */
import { defineProps } from "vue";
import { XSchemaNode, Utils, Common } from "@lcp/xrenderer";

import containerChild from "./renderVNode.js";
import { Definition } from "../Definition.js";

import { WidgetRegister } from "@/registers";

const { TypeChecker } = Utils;
const { getStyle } = Common;
const props = defineProps(Definition.propsDefinition);
//注册组件
const { dndKey, dndProp, t, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
const newDndProp = (_dndProp) => {
  return `{"dndKey":"${props.newDndKey}","dndProp":"${_dndProp}"}`;
};
</script>

<template>
  <containerChild
    v-show="refVisible"
    :type="wrapperComponent"
    :class="[
      'c-container-wrap',
      'dnd-widget',
      'dnd-container',
      'dnd-area',
      refClassName,
    ]"
    :data-dnd-key="props.newDndKey ?? dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="props.newDndKey ? newDndProp('body') : dndProp('body')"
    :style="getStyle(style)"
  >
    <template v-if="TypeChecker.isText(body)">{{ t(body) }}</template>
    <XSchemaNode :config="body" v-else />
  </containerChild>
</template>
