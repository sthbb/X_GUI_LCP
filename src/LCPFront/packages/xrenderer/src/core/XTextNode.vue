<script setup>
import { computed, defineProps } from "vue";
import { Expression } from "../utils/index";
import { ScopedData } from "../hooks/index.js";

//配置属性声明
const props = defineProps({
  config: {
    type: [String, Number], //对应XTextNode的配置项
    required: false,
  },
});

//数据域链的数据
const scopedData = ScopedData.useScopedData();

//需要渲染出的text
const text = computed(() => Expression.render(props.config, scopedData.value));
</script>
<template>
  <!-- 默认span包裹 -->
  <span v-html="text"></span>
</template>
