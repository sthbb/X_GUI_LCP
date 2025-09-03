<template>
  <div
    class="toolTip"
    :style="{
      zIndex: 2000,
      position: 'absolute',
      transformOrigin: 'top left',
      width: 'auto',
      height: 'auto',
      lineHeight: '20px',
      top: '150px',
      right: '20px',
      backgroundColor: 'white',
      display: Object.keys(hoverEqpInfo).length > 0 ? 'block' : 'none',
    }"
  >
    <ul class="ui_css">
      <li v-for="info of showEqpInfoList" :key="info.label" v-show="info.show">
        {{ info.name }}:{{
          hoverEqpInfo[info.label] !== undefined
            ? t(hoverEqpInfo[info.label])
            : " -- "
        }}{{ info.suffix }}
      </li>
    </ul>
  </div>
</template>

<script setup>
import { inject } from "vue";

const showEqpInfoList = inject("showEqpInfoList");
const t = inject("t");
const hoverEqpInfo = inject("hoverEqpInfo");
</script>

<style lang="scss" scoped>
.toolTip {
  pointer-events: none;
  white-space: normal;
  color: black;
  padding: 0;
  border-radius: 8px;
  border: 1px solid rgb(178, 233, 233);
  opacity: 0.8;
  padding: 0;
  background-color: aliceblue;
}
.ui_css {
  font-size: 12px;
  list-style: none;
  padding: 5px;
  margin: 0;
  li {
    margin-left: 0px;
    margin-top: 1px;
    margin-right: 5px;
  }
}
</style>
