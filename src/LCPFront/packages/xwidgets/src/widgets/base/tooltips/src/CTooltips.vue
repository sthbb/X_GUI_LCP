<script setup>
import { XSchemaNode } from "@lcp/xrenderer";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { toRef } from "vue";

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  dndProp,
  t, //翻译方法
  refDisabled,
  refClassName,
  refVisible,
  scopedData,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const refBody = toRef(props, "body");
const refEffect = toRef(props, "effect");
const refContent = toRef(props, "content");
const refPlacement = toRef(props, "placement");
const refTrigger = toRef(props, "trigger");
const refRawContent = toRef(props, "rawContent");
</script>

<template>
  <el-tooltip
    :effect="refEffect"
    :content="t(refContent)"
    :placement="refPlacement"
    :trigger="refTrigger"
    :disabled="refDisabled"
    :raw-content="refRawContent"
  >
    <span
      :class="[
        'dnd-widget',
        'dnd-common',
        'dnd-container',
        'dnd-area',
        refClassName,
      ]"
      :data-dnd-key="dndKey"
      :data-style-key="dndKey"
      :data-dnd-prop="dndProp('body')"
      v-show="refVisible"
    >
      <XSchemaNode :config="refBody" />
    </span>
  </el-tooltip>
</template>
