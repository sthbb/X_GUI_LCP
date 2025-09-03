<script setup>
import { computed, defineProps } from "vue";

const props = defineProps({
  config: {},
});
</script>
<template>
  <rect
    :x="config.x"
    :y="config.y"
    :width="config.width"
    :height="config.height"
    fill-opacity="0"
    stroke="#fff"
  ></rect>
  <text
    :id="config.id"
    :x="config.x"
    :y="config.y + 25"
    :dy="(config.fontSize - 4) / 2"
    :style="{
      fontSize: config.fontSize,
      fontWeight: config.isBold ? 800 : 400,
    }"
    style="text-anchor: start; -webkit-user-select: none"
    :fill="config.fontColor"
    >{{ config.text }}</text
  >
</template>
<style lang="scss" scoped></style>
