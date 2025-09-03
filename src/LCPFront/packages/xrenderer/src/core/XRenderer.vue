<script setup>
import { onErrorCaptured, toRef } from "vue";
import XSchemaNode from "./XSchemaNode.vue";
import {
  ScopedData,
  WidgetNameSpace,
  WidgetRenderMode,
} from "../hooks/index.js";

//拦截错误处理
onErrorCaptured((err, instance, info) => {
  //打印错误信息
  console.error(err);

  //阻止向上传播
  return false;
});

const props = defineProps({
  schema: {
    type: Object, //必须是一个合法的Object类型
    required: true,
  },
  mode: {
    type: String,
    required: false,
    default: () => WidgetRenderMode.mode.run, // run | design _ WidgetRenderMode.mode.design | WidgetRenderMode.mode.run
  },
});

//渲染的refMode
const refMode = toRef(props, "mode");
WidgetRenderMode.provideMode(refMode);

//提供一个最顶层的数据域链
ScopedData.createRootScope();

//创建全局命名空间
WidgetNameSpace.createGlobalNamespace();
</script>
<template>
  <XSchemaNode :config="props.schema" />
</template>
