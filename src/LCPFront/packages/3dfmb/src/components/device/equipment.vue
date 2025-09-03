<script setup>
import { defineProps, toRef, inject, computed } from "vue";
import imageList from "./ElementImages.js";
//舞台数据
const preview = inject("preview");
const eqpInfoList = inject("eqpInfoList");
const props = defineProps({
  config: {},
});
const statusColor = inject("statusColor");
const config = toRef(props, "config");

const eqpIdData = computed(() => {
  const filteredData = eqpInfoList.value.find(
    (item) => item.EQP_ID === props.config.eqpId
  );
  return filteredData ? filteredData : null;
});
const lightColor = computed(() => {
  const color = statusColor.value.find(
    (v) =>
      v.label ==
      (eqpIdData.value?.CONTROL_STATE == "OFFLINE"
        ? eqpIdData.value?.CONTROL_STATE
        : eqpIdData.value?.EQP_STATE)
  )?.color;
  return color ? color : "#ffffff";
});
</script>
<template>
  <rect
    :x="config.x + 4"
    :y="config.y + 3"
    :height="lightColor != '#ffffff' ? config.height - 4 : 13"
    :width="config.width - 8"
    :fill="lightColor"
    :stroke-width="0"
    stroke-opacity="0"
  >
  </rect>
  <text
    :x="config.x + config.width / 2"
    :y="config.y + 13"
    font-size="8"
    style="text-anchor: middle; -webkit-user-select: none"
    >{{ props.config.eqpId ? props.config.eqpId : "待绑定" }}</text
  >
  <image
    :id="config.id"
    :xlink:href="config.imageUrl"
    :x="config.x + 2"
    :y="config.y + 14"
    :height="config.height - 17"
    :width="config.width - 4"
  />
</template>
<style lang="scss" scoped></style>
