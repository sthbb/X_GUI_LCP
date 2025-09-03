<script setup>
import { ref } from "vue";
import { XRenderer } from "@lcp/xrenderer";
import { XConfigProvider } from "@lcp/xwidgets";
import appJSON from "./schema/app.json";
const appSchema = ref(appJSON);
</script>

<template>
  <div class="dcc-app">
    <XConfigProvider>
      <XRenderer :schema="appSchema" />
    </XConfigProvider>
  </div>
</template>

<style scoped></style>
