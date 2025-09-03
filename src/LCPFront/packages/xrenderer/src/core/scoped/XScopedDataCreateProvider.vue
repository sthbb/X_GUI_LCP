<script setup>
import { defineProps, toRef } from "vue";
import { ScopedData } from "@/hooks/index.js";

//props
const props = defineProps({
  scopedData: {},
  canAccessSuperData: {
    type: Boolean,
    default: () => true,
  }, //是否禁用数据域链,默认不禁用
});
//scopedData
const refScopedData = toRef(props, "scopedData");
//canAccessSuperData
const refCanAccessSuperData = toRef(props, "canAccessSuperData");
ScopedData.createScopedByDeepClone(refScopedData, refCanAccessSuperData);
</script>
<template>
  <slot></slot>
</template>
