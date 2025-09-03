<script setup>
import { defineProps, defineEmits, onErrorCaptured } from "vue";
import { DEFAULT_PAGE_SCHEMA } from "./utils/Constants.js";
import XDesigner from "./XDesigner.vue";

const props = defineProps({
  modelValue: {
    type: String,
    default: () => DEFAULT_PAGE_SCHEMA,
  },
});
const emits = defineEmits(["update:modelValue"]);

//拦截错误处理
onErrorCaptured((err, instance, info) => {
  //打印错误信息
  console.error(err);

  //阻止向上传播
  return false;
});
</script>
<template>
  <XDesigner
    :modelValue="modelValue"
    @update:modelValue="(val) => emits('update:modelValue', val)"
  />
</template>
