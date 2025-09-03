<script setup>
import { defineProps, defineEmits } from "vue";
import { Delete } from "@element-plus/icons-vue";
import XI18NInput from "./XI18NInput.vue";
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});

//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item :label="props.propInfo.propLabel">
    <XI18NInput
      style="width: 100%"
      :modelValue="props.modelValue"
      @update:modelValue="(v) => emits('update:modelValue', v)"
    >
      <template #append>
        <el-button :icon="Delete" @click="(v) => emits('deleteProp')" />
      </template>
    </XI18NInput>
  </el-form-item>
</template>
