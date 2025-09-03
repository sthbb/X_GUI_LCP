<script setup>
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;

//options
const options = I18n.I18N_LIST;

//lang
const lang = I18n.useCurrentLang();

// 语言切换
const handleCommand = (_lang) => {
  lang.value = _lang;
};
</script>
<template>
  <el-dropdown @command="handleCommand">
    <!-- <div class="el-dropdown-link"> -->
    <!-- <Avatar width="30" /> -->
    <slot></slot>
    <!-- <el-icon class="el-icon--right">
        <ArrowDown width="16" />
      </el-icon> -->
    <!-- </div> -->
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item
          v-for="(item, index) in options"
          :key="index"
          :command="item.value"
          >{{ item.label }}</el-dropdown-item
        >
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>
