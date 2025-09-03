<script setup>
import { ref } from "vue";
import { Hooks } from "@lcp/xrenderer";
import CHeader from "../../routerApp/src/nav/CHeader.vue";
import CMenu from "../../routerApp/src/nav/CMenu.vue";
import CTags from "../../routerApp/src/nav/CTags.vue";
import CThemeContent from "./CThemeContent.vue";

const { WidgetRouter } = Hooks;

const menus = WidgetRouter.getRoutes();
const getTags = JSON.parse(localStorage.getItem("tags") || null);
const activedId = ref(getTags.activedId);
const tags = ref(
  getTags.cachePages.map((v) => {
    return { ...v, closable: false };
  })
);
</script>
<template>
  <div class="c-theme-preview">
    <CHeader :hidden="true" />
    <div class="c-sub-container">
      <div class="c-sidebar">
        <CMenu :menus="menus" :disabled="true" />
      </div>
      <div class="c-main">
        <div class="c-content-tags">
          <CTags :tags="tags" :activedId="activedId" />
        </div>
        <div class="c-content-view">
          <CThemeContent />
        </div>
      </div>
    </div>
  </div>
</template>
