<template>
  <div
    class="colorShow"
    :style="{
      top: `${mode === 'run' ? '40px' : preview ? '10px' : '45px'}`,
    }"
  >
    <div
      v-for="color of statusColor"
      :key="color.label"
      :style="{
        backgroundColor: color.color,
      }"
    >
      {{ color.label }}
    </div>
  </div>
</template>

<script setup>
import { ref, defineExpose, inject, provide, h } from "vue";
const mode = inject("useMode");
const preview = inject("preview");
const statusColor = inject("statusColor");
</script>

<style lang="scss" scoped>
.colorShow {
  display: flex;
  flex-direction: column;
  width: 80px;
  height: fit-content;
  position: absolute;
  padding-bottom: 6px;
  right: 22px;
  z-index: 2000;
  text-align: center;
  align-items: center;
  border-radius: 8px;
  border: 1px solid rgb(126, 245, 245);
  background-color: rgb(217, 236, 248);
  div {
    width: 70px;
    height: fit-content;
    margin-top: 6px;
    border-radius: 5px;
    opacity: 1;
  }
}
</style>
