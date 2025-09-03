<script setup>
/**
 * 1 功能是伸缩盒子布局
 * 2 支持的参数是 伸缩盒子的基本属性: place-content、aligin-item、flex-direction
 * 3 支持自定义class style
 * 4 伸缩盒子的每一项中，可以定义其他的元素类型
 */
import { defineProps } from "vue";
import { XSchemaNode, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

const { getStyle } = Common;

const props = defineProps(Definition.propsDefinition);

//注册组件
const { dndKey, dndProp, t, refClassName ,refVisible } =
  WidgetRegister.registCommon(Definition, props);
</script>
<template>
  <div
    :style="{
      display: 'flex',
      placeContent: `center ${justify}`,
      alignItems,
      flexDirection: direction,
      ...getStyle(style),
    }"
    :class="[refClassName, 'dnd-widget', 'dnd-container']"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      v-for="item in items"
      :style="getStyle(item.style)"
      :key="item.id"
      :class="[item.className, 'dnd-area']"
      :data-dnd-prop="dndProp('body')"
    >
      <XSchemaNode :config="item.body" />
    </div>
  </div>
</template>
