<script setup>
import { defineProps, defineEmits } from "vue";

//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});

//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <div>未找到编辑框</div>
</template>
