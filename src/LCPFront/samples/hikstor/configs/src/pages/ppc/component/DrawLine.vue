<script setup>
const props = defineProps({
  lineWidth: {
    type: Number,
    default: () => 2,
  },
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
  color: {
    type: String,
    default: () => "yellow",
  },
  pointColor: {
    type: String,
    default: () => "yellow",
  },
});
</script>
<template>
  <g>
    <line
      :x1="fromX"
      :y1="fromY"
      :x2="toX"
      :y2="toY"
      :stroke="color"
      :stroke-width="lineWidth"
    />
    <g :fill="pointColor">
      <circle :cx="fromX" :cy="fromY" r="3" />
      <circle :cx="toX" :cy="toY" r="3" />
    </g>
    <!-- 坐标点 -->
    <!-- <g font-size="12" text-anchor="middle" fill="yellow">
      <text :x="fromX" :y="fromY" dx="30" dy="10">({{ fromX }},{{ fromY }})</text>
      <text :x="toX" :y="toY" dx="30" dy="10">({{ toX }},{{ toY }})</text>
    </g> -->
  </g>
</template>
