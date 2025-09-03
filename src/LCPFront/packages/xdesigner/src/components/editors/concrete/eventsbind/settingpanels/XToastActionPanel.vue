<script setup>
import { defineProps, defineEmits, defineExpose, ref } from "vue";
// import { XApiForm } from "../../apiform/index.js";
import XBehaviorSettings from "./behaviors/index.js";
import XActionCommonSettings from "./conditions/index.js";
import XActionSettingsCard from "./layout/XActionSettingsCard.vue";

import { XToastForm } from "./actionsettingsform/toastform/index.js";

const props = defineProps({
  actionSettings: {},
});
const emits = defineEmits(["update:actionSettings"]);

defineExpose({});
</script>
<template>
  <div class="x-toast-action-panel">
    <XActionSettingsCard caption="toast提示框">
      <XToastForm v-model="props.actionSettings" />
    </XActionSettingsCard>
    <XBehaviorSettings v-model="props.actionSettings" />
    <XActionCommonSettings v-model="props.actionSettings" />
  </div>
</template>
