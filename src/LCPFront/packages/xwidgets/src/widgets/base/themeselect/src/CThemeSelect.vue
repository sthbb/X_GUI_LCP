<script setup>
import { ref, watch } from "vue";

const themes = [
  { value: "", label: "default" },
  { value: "red", label: "red" },
  { value: "orange", label: "orange" },
  { value: "yellow", label: "yellow" },
  { value: "green", label: "green" },
  { value: "cyan", label: "cyan" },
  { value: "blue", label: "blue" },
  { value: "purple", label: "purple" },
];

const theme = ref("");
const el = document.documentElement;
const defaultTheme = getComputedStyle(el).getPropertyValue(`--el-color-primary`);
watch(theme, (newVal, oldVal) => {
  newVal !== oldVal &&
    el.style.setProperty("--el-color-primary", newVal || defaultTheme);
});
</script>
<template>
  <div>
    <el-select v-model="theme">
      <el-option
        v-for="item in themes"
        :key="item.value"
        :label="item.label"
        :value="item.value"
        :disabled="item.disabled"
      />
    </el-select>
  </div>
</template>
