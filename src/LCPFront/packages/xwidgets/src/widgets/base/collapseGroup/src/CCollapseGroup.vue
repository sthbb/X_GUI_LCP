<script setup>
/**
 * 1 功能是折叠盒子容器
 * 2 支持的参数是 activeKey 初始化激活面板的key accordion 是否有手风琴效果  expandIcon  自定义切换图标   expandIconPosition  图标位置 可选 right/left
 * 3 支持自定义class style
 * 4 容器盒子的每一项中，可以定义其他的元素类型
 */
import { defineProps } from "vue";
import { XSchemaNode, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

const { getStyle } = Common;

const props = defineProps(Definition.propsDefinition);
const { dndKey, dndProp, t, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
</script>

<template>
  <div
    :class="[
      'c-collapse-group',
      'dnd-widget',
      'dnd-common',
      'dnd-area',
      refClassName,
    ]"
    :style="getStyle(style)"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="dndProp('body')"
    v-show="refVisible"
  >
    <XSchemaNode
      :config="
        body.map((v) => {
          return {
            ...v,
            activeKey,
            accordion,
            expandIcon: v.expandIcon || expandIcon,
            expandIconPosition: v.expandIconPosition || expandIconPosition,
          };
        })
      "
    />
  </div>
</template>
