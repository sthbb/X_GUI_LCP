<script setup>
import { computed, defineProps, onMounted, toRef, watch } from "vue";
import imageList from "./ElementImages.js";
const props = defineProps({
  config: {},
});

const config = toRef(props, "config");
let transformAngle = computed(() => {
  let angle = 0;
  if (props.config.position === "top") {
    angle = 0;
  } else if (props.config.position === "right") {
    angle = 90;
  } else if (props.config.position === "down") {
    angle = 180;
  } else if (props.config.position === "left") {
    angle = 270;
  }

  return `rotate(${angle ?? 0})`;
});
</script>
<template>
  <image
    :id="config.id"
    :xlink:href="imageList[config.dtype]"
    :x="config.x"
    :y="config.y"
    :height="config.height"
    :width="config.width"
    style="transform-origin: center; transform-box: fill-box"
    :transform="transformAngle"
  />
</template>
0
