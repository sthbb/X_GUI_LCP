<script>
//XSchemaNode
export default {
  name: "XSchemaNode",
};
</script>
<script setup>
import XTextNode from "./XTextNode.vue";
import XTplNode from "./XTplNode.vue";
import XWidget from "./XWidget.vue";
import XDesignWidget from "./design/XDesignWidget.vue";
import { TypeChecker as checker } from "../utils/index";
import { WidgetRenderMode } from "../hooks/index.js";
import { defineProps, toRef } from "vue";

//配置属性声明
const props = defineProps({
  config: {
    type: [String, Array, Object], //分别对应 模板 SchemaArray Schema
    required: false, //传入的值也可是  null或undefined,默认由XTextNode节点做解析
  },
});

//配置引用
const config = toRef(props, "config");
//当前所处的模式
const refMode = WidgetRenderMode.useMode();
</script>
<template>
  <XTextNode v-if="checker.isText(config)" :config="config"></XTextNode>
  <XTplNode v-else-if="checker.isTpl(config)" :config="config"></XTplNode>
  <template v-else-if="checker.isArray(config)">
    <XSchemaNode :config="child" v-for="child in config" />
  </template>
  <template v-else>
    <XDesignWidget
      v-if="refMode === WidgetRenderMode.mode.design"
      :config="config"
    />
    <XWidget v-else :config="config" />
  </template>
</template>
