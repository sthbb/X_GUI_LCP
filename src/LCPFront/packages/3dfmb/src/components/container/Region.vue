<script setup>
import { defineProps, toRef, defineEmits } from "vue";
const props = defineProps({
  config: {},
  preview: false,
});
const emits = defineEmits(["regionClickLeft", "regionClickRight"]);
const config = toRef(props, "config");
</script>
<template>
  <g
    @click.left="(evt) => emits('regionClickLeft', evt)"
    @click.right="(evt) => emits('regionClickRight', evt)"
  >
    <rect
      :x="config.x"
      :y="config.y"
      :width="config.width"
      :height="config.height"
      :stroke="props.config.selected ? `#F88D00` : `#33A5E7`"
      style="fill: #ffffff; fill-opacity: 0.3; stroke-width: 1"
    />
    <rect
      v-if="props.config.locked && !props.preview"
      :x="config.x"
      :y="config.y"
      :width="config.width"
      :height="config.height"
      style="
        fill: rgba(255, 255, 255, 0);
        stroke-width: 1.5;
        stroke: rgb(100, 100, 100);
        transform-origin: 50% 50%;
      "
    />
  </g>
</template>
