<script setup>
import { defineProps, defineEmits } from "vue";
import { Notebook } from "@element-plus/icons-vue";
const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);
</script>
<template>
  <el-input
    :modelValue="modelValue"
    @update:modelValue="(val) => emits('update:modelValue', val)"
  >
    <template #append>
      <el-button :icon="Notebook" />
    </template>
  </el-input>
</template>
