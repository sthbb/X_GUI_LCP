<script setup>
import { defineProps, defineEmits, defineExpose, ref } from "vue";
import XBehaviorSettings from "./behaviors/index.js";
import XActionCommonSettings from "./conditions/index.js";
import XActionSettingsCard from "./layout/XActionSettingsCard.vue";
import { XDialogForm } from "./actionsettingsform/dialogform/index.js";

const props = defineProps({
  actionSettings: {},
});

const emits = defineEmits(["updateImmediateAndClose"]);
</script>
<template>
  <div class="x-dialog-action-panel">
    <XActionSettingsCard caption="弹出框配置">
      <XDialogForm
        v-model="props.actionSettings"
        @updateImmediateAndClose="() => emits('updateImmediateAndClose')"
      />
    </XActionSettingsCard>
    <XBehaviorSettings v-model="props.actionSettings" />
    <XActionCommonSettings v-model="props.actionSettings" />
  </div>
</template>
