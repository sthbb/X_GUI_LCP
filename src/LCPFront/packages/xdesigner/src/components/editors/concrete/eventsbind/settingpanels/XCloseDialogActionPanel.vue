<script setup>
import { defineProps, defineEmits, defineExpose, ref } from "vue";
import XBehaviorSettings from "./behaviors/index.js";
import XActionCommonSettings from "./conditions/index.js";
import XActionSettingsCard from "./layout/XActionSettingsCard.vue";

const props = defineProps({
  actionSettings: {},
});

const emits = defineEmits(["updateImmediateAndClose"]);
</script>
<template>
  <div class="x-close-dialog-action-panel">
    <XActionSettingsCard caption="关闭对话框">
      关闭对话框配置
    </XActionSettingsCard>
    <XBehaviorSettings v-model="props.actionSettings" />
    <XActionCommonSettings v-model="props.actionSettings" />
  </div>
</template>
