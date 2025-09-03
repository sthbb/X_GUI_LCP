
<script setup>
const props = defineProps({
    fromX: {
      type: Number,
      default: () => 0,
    },
    fromY: {
      type: Number,
      default: () => 0,
    },
    toX: {
      type: Number,
      default: () => 0,
    },
    toY: {
      type: Number,
      default: () => 0,
    },
    topLeftColor: {
      type: String,
      default: () => 'red',
    },
    bottomRightColor: {
      type: String,
      default: () => 'red',
    },
})
</script>
<template>
  <g>
    <rect
      :width="Math.abs(toX - fromX)"
      :height="Math.abs(toY - fromY)"
      :x="Math.min(fromX,toX)"
      :y="Math.min(fromY,toY)"
      style="fill: black; stroke-width: 2; stroke: #adea61"
    />
    <circle :fill="topLeftColor" :cx="fromX" :cy="fromY" r="3" />
    <circle :fill="bottomRightColor" :cx="fromX + Math.abs(toX - fromX)" :cy="fromY + Math.abs(toY - fromY)" r="3"
    />
  </g>
</template>
