<script setup>
import { defineProps, defineEmits, defineExpose, ref } from "vue";
import { XApiForm } from "../../apiform/index.js";
import XBehaviorSettings from "./behaviors/index.js";
import XActionCommonSettings from "./conditions/index.js";
import XActionSettingsCard from "./layout/XActionSettingsCard.vue";
//import XActionSettingsItem from "./layout/XActionSettingsItem.vue";

const props = defineProps({
  actionSettings: {},
});
const emits = defineEmits(["update:actionSettings"]);

const xapiFromRef = ref();

defineExpose({
  validateSettings: async () => {
    const manualSubmit = xapiFromRef.value?.manualSubmit;
    if (manualSubmit) {
      const submitRes = await manualSubmit();
      console.log("------------submitRes", submitRes);
      return submitRes;
    }
    return true;
  },
});
</script>
<template>
  <div class="x-ajax-action-panel">
    <!-- 
    <div>ajax请求配置</div>
    <div>
      {{ props.actionSettings }}
    </div> 
    -->
    <XActionSettingsCard caption="api配置">
      <XApiForm
        ref="xapiFromRef"
        :isShowButton="false"
        v-model="props.actionSettings.api"
      />
    </XActionSettingsCard>
    <XBehaviorSettings v-model="props.actionSettings" />
    <XActionCommonSettings v-model="props.actionSettings" />
  </div>
</template>
