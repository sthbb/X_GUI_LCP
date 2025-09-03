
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
    width: {
      type: Number,
      default: () => 10,
    },
    height: {
      type: Number,
      default: () => 10,
    },
    topLeftColor: {
      type: String,
      default: () => 'white',
    },
    bottomRightColor: {
      type: String,
      default: () => 'white',
    }
})
</script>
<template>
  <g>
    <rect
      :width="width"
      :height="height"
      :x="fromX"
      :y="fromY"
      style="fill: black; stroke-width: 2; stroke: #109cc9"
    />
    <circle :fill="topLeftColor" :cx="fromX" :cy="fromY" r="3" />
    <circle :fill="bottomRightColor" :cx="fromX + width" :cy="height + fromY" r="3"
    />
  </g>
</template>
