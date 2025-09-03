<script setup>
import { defineProps, defineEmits } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { Delete } from "@element-plus/icons-vue";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-input
      :modelValue="props.modelValue"
      @update:modelValue="(v) => emits('update:modelValue', v)"
    >
      <template #append>
        <el-button :icon="Delete" @click="(v) => emits('deleteProp')" />
      </template>
    </el-input>
  </el-form-item>
</template>
