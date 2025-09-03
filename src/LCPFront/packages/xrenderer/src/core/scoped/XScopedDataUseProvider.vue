<script setup>
import { defineProps, toRef } from "vue";
import { ScopedData } from "@/hooks/index.js";

//注入当前数据域
const scopedData = ScopedData.useScopedData();
</script>
<template>
  <slot :data="scopedData"></slot>
</template>
