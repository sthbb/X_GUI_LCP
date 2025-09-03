<script setup>
/**
 * 1 功能是formItem包裹容器
 */
import { XSchemaNode } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const { dndKey, dndProp, refClassName,refVisible } = WidgetRegister.registCommon(
  Definition,
  props
);
</script>
<template>
  <el-form-item
    v-show="refVisible"
    :class="['dnd-widget', 'dnd-container', 'dnd-area', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="dndProp('body')"
  >
    <XSchemaNode :config="props.body" />
  </el-form-item>
</template>
