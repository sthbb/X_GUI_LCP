<script setup>
import { defineProps, toRef } from "vue";
const props = defineProps({
  config: {},
});

const config = toRef(props, "config");
console.log(config.points, "floor  points");
</script>
<template>
  <rect
    :x="config.startX"
    :y="config.startY"
    :width="config.activeWidth"
    :height="config.activeHeight"
    style="
      fill: #ffffff;
      fill-opacity: 0.3;
      stroke-width: 1;
      stroke: rgb(51, 165, 231);
    "
  />
</template>
