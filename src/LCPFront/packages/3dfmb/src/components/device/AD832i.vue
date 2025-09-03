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
    :xlink:href="imageList[config.dtype]"
    :x="config.x"
    :y="config.y"
    :height="config.height"
    :width="config.width"
    :draggable="true"
  />
</template>
