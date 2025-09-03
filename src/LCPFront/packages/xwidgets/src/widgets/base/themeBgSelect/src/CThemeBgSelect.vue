<script setup>
import { Hooks } from "@lcp/xrenderer";
import { watch } from "vue";

const { ThemeBg } = Hooks;
//options
const options = Object.keys(ThemeBg.MODES).map((key) => ({
  value: key,
  label: ThemeBg.MODES[key],
}));

//mode
const mode = ThemeBg.useTheme();
</script>
<template>
  <div>
    <el-select v-model="mode">
      <el-option
        v-for="item in options"
        :key="item.value"
        :label="item.label"
        :value="item.value"
        :disabled="item.disabled"
      />
    </el-select>
  </div>
</template>
