<script setup>
import { ref } from "vue";
import { XConfigProvider } from "@lcp/xwidgets";
import XLowCodeDesigner from "./components/XDesigner.vue";

const code = ref();
</script>

<template>
  <!-- <el-config-provider :locale="{}">
    <XLowCodeDesigner />
  </el-config-provider> -->
  <XConfigProvider>
    <XLowCodeDesigner v-model="code" />
  </XConfigProvider>
</template>

<style scoped></style>
