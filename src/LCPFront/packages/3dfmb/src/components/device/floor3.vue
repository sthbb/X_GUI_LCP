<script setup>
import { defineProps, toRef } from "vue";
import imageList from "./ElementImages.js";
const props = defineProps({
  config: {},
});

const config = toRef(props, "config");
</script>
<template>
  <image
    :id="config.id"
    :xlink:href="imageList[config.dtype]"
    :x="config.x"
    :y="config.y"
    :height="config.height"
    :width="config.width"
    style="transform-origin: 50% 50%; pointer-events: visiblePainted"
  />
</template>
