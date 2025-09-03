<script setup>
import { defineProps, ref, toRef, defineExpose, getCurrentInstance } from "vue";
import { XSchemaNode } from "@lcp/xrenderer";
import { FormItemRegister } from "@/registers";
const props = defineProps({
  body: [Array, Object],
});

//注册组件
const {
  t, //翻译方法
  refName,
  refLabel,
  refRules,
  refLabelWidth,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(
  {},
  Array.isArray(props.body) ? props.body[0] : props.body
);
</script>
<template>
  <template v-if="body.ctype !== 'tpl'">
    <el-form-item
      :label="t(refLabel)"
      :prop="refName"
      :rules="refRules"
      :labelWidth="refLabelWidth"
    >
      <XSchemaNode :config="body" />
    </el-form-item>
  </template>
  <template v-else>
    <XSchemaNode :config="body" />
  </template>
</template>
