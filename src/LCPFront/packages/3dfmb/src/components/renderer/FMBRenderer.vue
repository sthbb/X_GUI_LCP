<script setup>
import { ref, defineExpose, inject, provide, h } from "vue";
import FMBDrawer from "../designer/FMBDrawer.vue";

//舞台数据
const stageData = inject("stageData");
const preview = inject("preview");
const scaleValue = ref((stageData.value.scale ?? 1) * 100);
preview.value = true;
const scaleEvent = () => {
  stageData.value.scale = scaleValue.value * 0.01;
};
</script>
<template>
  <div style="height: 100%; width: 100%; overflow: hidden; position: relative">
    <div class="scaleShow">
      <el-input-number
        v-model="scaleValue"
        @change="scaleEvent"
        size="small"
        class="sliderStyle"
        :max="200"
        :min="10"
        :step="10"
      />
    </div>
    <FMBDrawer />
  </div>
</template>

<style lang="scss" scoped>
.scaleShow {
  display: flex;
  flex-direction: row;
  width: 100px;
  height: fit-content;
  position: absolute;
  padding-bottom: 6px;
  top: 10px;
  right: 2px;
  z-index: 10000;
  text-align: center;
  align-items: center;
  opacity: 0.8;
  font-size: small;
}

.sliderStyle {
  width: 80px;
  padding: 0;
}
</style>
