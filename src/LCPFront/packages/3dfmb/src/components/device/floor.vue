<script setup>
import { defineProps, toRef, computed } from "vue";
import imageList from "./ElementImages.js";

const props = defineProps({
  config: {},
});
const regionColor = computed(() => props.config.regionColor ?? "#D6D7D8");
const laneColor = computed(() => props.config.laneColor ?? "#ffffff");
</script>
<template>
  <!-- <image
    ref="img"
    :id="config.id"
    :xlink:href="imageList[config.dtype]"
    :x="config.x"
    :y="config.y"
    :height="config.height"
    :width="config.width"
  ></image> -->

  <rect
    :id="config.laneId == '' ? config.regionId : config.laneId"
    :name="config.regionId"
    :x="config.x + 2"
    :y="config.y + 2"
    :height="config.height - 4"
    :width="config.width - 4"
    :fill="regionColor"
    :stroke-width="4"
    :stroke="laneColor"
  ></rect>
</template>
<style lang="scss" scoped></style>
