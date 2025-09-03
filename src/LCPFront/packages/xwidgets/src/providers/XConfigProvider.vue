<script setup>
import { ref, defineProps } from "vue";
import { Hooks } from "@lcp/xrenderer";
const { I18n } = Hooks;

//element ui的多国语言的提供程序
const locale = I18n.createElementPlusI18nProvide();

// //i18n provide
// const messages = I18n.createMessages();
// const i18nProvide = I18n.createI18nProvide(messages);

const props = defineProps({
  i18nApi: {
    type: String,
  },
});
</script>

<template>
  <el-config-provider :locale="locale">
    <slot> </slot>
  </el-config-provider>
</template>
