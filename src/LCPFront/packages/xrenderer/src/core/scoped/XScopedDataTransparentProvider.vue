<script setup>
import { defineProps, toRef, ref } from "vue";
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
const refScopedData = ref(props.scopedData);
//canAccessSuperData
const refCanAccessSuperData = toRef(props, "canAccessSuperData");
ScopedData.createScopedByRef(refScopedData, refCanAccessSuperData);
</script>
<template>
  <slot></slot>
</template>
