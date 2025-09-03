<script setup>
import { defineProps, toRef, defineEmits, computed } from "vue";
const props = defineProps({
  config: {},
  preview: false,
});
const emits = defineEmits(["laneClickLeft", "laneClickRight"]);
const config = toRef(props, "config");
const laneColor = computed(() => props.config.color ?? "#ff0000");
</script>
<template>
  <g
    @click.left="(evt) => emits('laneClickLeft', evt)"
    @click.right="(evt) => emits('laneClickRight', evt)"
  >
    <rect
      :x="config.x"
      :y="config.y"
      :width="config.width"
      :height="config.height"
      :stroke="props.config.selected ? `#F88D00` : laneColor"
      style="fill: transparent; stroke-width: 1; stroke-opacity: 1"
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
    <slot></slot>
  </g>
</template>
<style lang="scss" scoped></style>
