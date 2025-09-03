<script setup>
import { defineProps, defineEmits } from "vue";
import { Delete } from "@element-plus/icons-vue";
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
    <el-select
      :modelValue="props.modelValue"
      @update:modelValue="(v) => emits('update:modelValue', v)"
      suffix-icon=""
      filterable
      style="width:calc(100% - 42px); border-radius: 4px 0 0 4px; font-size: 20px"
    >
      <el-option
        v-for="(item, index) in props.propInfo.options"
        :key="index"
        :label="item.label"
        :value="item.value"
      ></el-option>
    </el-select>
    <el-button
      style="
        width: 42px;
        margin-left: -2px;
        border-radius: 0 4px 4px 0;
        background-color: #f5f7fa;
      "
      :icon="Delete"
      @click="(v) => emits('deleteProp')"
    />
  </el-form-item>
</template>
