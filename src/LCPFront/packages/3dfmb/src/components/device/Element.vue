<script setup>
import { defineProps, defineEmits, computed, inject } from "vue";
import * as deviceList from "./deviceList.js";

const props = defineProps({
  config: {},
  preview: false,
  showEqp: false,
});

const emits = defineEmits([
  "clickLeft",
  "mousedown",
  "mouseup",
  "clickCtrl",
  "clickRight",
  "mouseover",
  "mouseout",
]);
// const handleDeviceClickCtrl=()=>{

//    emits('clickLeft', evt)
// }
</script>

<template>
  <g
    @click.left="(evt) => emits('clickLeft', evt)"
    @mousedown="(evt) => emits('mousedown', evt)"
    @mouseout="(evt) => emits('mouseout', evt)"
    @mouseover="(evt) => emits('mouseover', evt)"
    @mouseup="(evt) => emits('mouseup', evt)"
    @click.ctrl="(evt) => emits('clickCtrl', evt)"
    @click.right="(evt) => emits('clickRight', evt)"
  >
    <component
      v-if="props.config.elementType != 'equipment'"
      :is="deviceList[props.config.dtype]"
      :config="props.config"
    >
    </component>
    <component
      v-else-if="props.config.elementType == 'equipment' && props.showEqp"
      :is="deviceList[props.config.elementType]"
      :config="props.config"
    >
    </component>
    <template v-if="props.config.elementType == 'equipment'">
      <rect
        v-if="props.config.selected && !props.preview && props.showEqp"
        :x="props.config.x"
        :y="props.config.y"
        :width="props.config.width"
        :height="props.config.height"
        style="
          fill: rgba(255, 255, 255, 0.2);
          stroke-width: 1;
          stroke: rgb(248, 141, 0);
          stroke-dasharray: 6px;
          transform-origin: 50% 50%;
        "
      ></rect>
      <rect
        v-if="props.config.locked && !props.preview && props.showEqp"
        :x="props.config.x"
        :y="props.config.y"
        :width="props.config.width"
        :height="props.config.height"
        style="
          fill: rgba(255, 255, 255, 0);
          stroke-width: 1.5;
          stroke: rgb(100, 100, 100);
          transform-origin: 50% 50%;
        "
      >
      </rect>
      <rect
        v-if="props.config.locked && !props.preview && props.showEqp"
        :x="props.config.x"
        :y="props.config.y"
        :width="props.config.width"
        :height="props.config.height"
        style="
          fill: rgba(255, 255, 255, 0);
          stroke-width: 1.5;
          stroke: rgb(100, 100, 100);
          transform-origin: 50% 50%;
        "
      >
      </rect
    ></template>
    <template v-else>
      <rect
        v-if="props.config.selected && !props.preview"
        :x="props.config.x"
        :y="props.config.y"
        :width="props.config.width"
        :height="props.config.height"
        style="
          fill: rgba(255, 255, 255, 0.2);
          stroke-width: 1;
          stroke: rgb(248, 141, 0);
          stroke-dasharray: 6px;
          transform-origin: 50% 50%;
        "
      ></rect>
      <rect
        v-if="props.config.locked && !props.preview"
        :x="props.config.x"
        :y="props.config.y"
        :width="props.config.width"
        :height="props.config.height"
        style="
          fill: rgba(255, 255, 255, 0);
          stroke-width: 1.5;
          stroke: rgb(100, 100, 100);
          transform-origin: 50% 50%;
        "
      >
      </rect>
      <rect
        v-if="props.config.locked && !props.preview"
        :x="props.config.x"
        :y="props.config.y"
        :width="props.config.width"
        :height="props.config.height"
        style="
          fill: rgba(255, 255, 255, 0);
          stroke-width: 1.5;
          stroke: rgb(100, 100, 100);
          transform-origin: 50% 50%;
        "
      >
      </rect>
    </template>
  </g>
</template>
