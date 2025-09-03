<script setup>
/**
 * 1 功能是伸缩盒子布局
 * 2 支持的参数是 伸缩盒子的基本属性: place-content、aligin-item、flex-direction
 * 3 支持自定义class style
 * 4 伸缩盒子的每一项中，可以定义其他的元素类型
 */
import { defineProps } from "vue";
import { XSchemaNode, Common, Utils } from "@lcp/xrenderer";

import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";
import CContainer from "@/widgets/base/container";

const { Identity } = Utils;
const { getStyle } = Common;

const props = defineProps(Definition.propsDefinition);
//注册组件
const { dndKey, dndProp, t, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
</script>
<template>
  <div
    :style="{
      display: 'flex',
      justifyContent: `${justify}`,
      alignItems,
      flexDirection: direction,
      ...getStyle(style),
    }"
    :class="[refClassName, 'dnd-widget', 'dnd-container', 'dnd-area']"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="dndProp('body')"
    v-show="refVisible"
  >
    <div
      v-for="(item,index) in props.body"
      :style="getStyle(item.style)"
      :key="item.id"
      :class="[item.className]"
    >
      <!-- <XSchemaNode :config="item" /> -->
      <CContainer
        :body="item.body?.length > 0 ? item.body : item"
        :newDndKey="item.dndKey || Identity.newDndKey() + index"
      />
    </div>
  </div>
</template>
