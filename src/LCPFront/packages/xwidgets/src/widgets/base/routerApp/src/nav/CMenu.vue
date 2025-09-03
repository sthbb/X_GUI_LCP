<script setup>
import { defineProps } from "vue";
import CMenuItem from "./CMenuItem.vue";

const props = defineProps({
  collapsed: {
    type: Boolean,
  },
  menus: {
    type: Array,
    default: () => {},
  },
  defaultActive: {},
  disabled: {
    type: Boolean,
    default: () => {},
  },
});
const emits = defineEmits(["menuItemClick"]);
</script>

<style></style>

<template>
  <el-menu
    class="c-menu"
    :default-active="defaultActive"
    :collapse="collapsed"
    :disabled="disabled"
  >
    <CMenuItem
      v-for="menuItem in props.menus"
      :menuItem="menuItem"
      @leafClick="(...p) => emits('menuItemClick', ...p)"
    />
  </el-menu>
</template>
