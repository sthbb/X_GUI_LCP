<script setup>
import { defineProps } from "vue";

const props = defineProps({
  config: {},
});
</script>
<template>
  <g>
    <slot></slot>
  </g>
</template>
