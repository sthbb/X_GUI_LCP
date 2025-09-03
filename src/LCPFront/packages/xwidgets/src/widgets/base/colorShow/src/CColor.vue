<script setup>
import { defineProps, toRef, ref, watch } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { ScopedData } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  scopedData,
  refName,
  refClassName,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

watch(scopedData, (newVal) => {}, { deep: true });
</script>
<template>
  <div :class="['c-color-container', refClassName]">
    <div
      class="c-color-block"
      :style="{ backgroundColor: scopedData[refName] }"
    ></div>
    <div v-if="props.showValue">{{ scopedData[refName] }}</div>
  </div>
</template>
