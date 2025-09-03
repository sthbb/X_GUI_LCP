<script setup>
import { defineProps, defineExpose } from "vue";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";

const { WidgetRegister } = Registers;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const { methods } = WidgetRegister.registCommon(Definition, props);

//导出通用方法
defineExpose({
  ...methods,
});
</script>
<template>
  <div>CustomComponent</div>
</template>
