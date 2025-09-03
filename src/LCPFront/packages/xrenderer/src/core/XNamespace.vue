<script setup>
import { defineProps } from "vue";
import { WidgetNameSpace } from "@/hooks/index.js";
const props = defineProps({
  namespace: {},
});
//提供该页面的命名空间
WidgetNameSpace.createOwnNamespace(props);
</script>
<template>
  <slot></slot>
</template>
