<script setup>
/**
 * 1 功能是主题预览
 * 2 支持的配置有背景  主题色  主题成功色  提示色  警告色 错误色  文字  边框  背景1  背景2
 */
import CThemePreview from "./CThemePreview.vue";
import CThemeSelect from "./CThemeSelect.vue";
import { Hooks } from "@lcp/xrenderer";
const { I18n } = Hooks;
const { t } = I18n.useTranslate();
</script>
<template>
  <div class="c-theme-setting">
    <div class="c-theme-setting-preview">
      <!-- <h2 class="m-t-0">{{t('theme_preview')}}</h2> -->
      <CThemePreview />
    </div>
    <div class="c-theme-setting-select">
      <!-- <h2 class="m-t-0">{{t('theme_setting')}}</h2> -->
      <CThemeSelect />
    </div>
  </div>
</template>
