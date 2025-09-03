<script setup>
import { defineProps, toRef, ref } from "vue";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
import { Hooks } from "@lcp/xrenderer";
import paramItem from "./paramItem.vue";

const { WidgetExpressionProp } = Hooks;
const { WidgetRegister } = Registers;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  scopedData,
  events: {},
} = WidgetRegister.registCommon(Definition, props);
const refInfoList = toRef(props, "infoList");
//数据
const data = WidgetExpressionProp.useExpressionProp(
  refInfoList,
  scopedData,
  true //是否深拷贝、可避免递归循环问题
);
</script>

<template>
  <div class="box">
    <paramItem
      class="item"
      v-for="(item, index) in data"
      :key="index"
      :info="item"
    ></paramItem>
  </div>
</template>
<style lang="scss" scoped>
.box {
  display: block;
  flex-wrap: wrap;
  height: 423px;
  overflow-y: scroll;
}
.item {
  margin: 8px 4px 0px 4px;
  align-self: center;
}
</style>
