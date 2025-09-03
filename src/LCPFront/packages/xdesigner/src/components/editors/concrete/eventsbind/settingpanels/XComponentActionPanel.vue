<script setup>
import { defineProps, defineEmits, defineExpose, ref } from "vue";
// import { XApiForm } from "../../apiform/index.js";
import XBehaviorSettings from "./behaviors/index.js";
import XActionCommonSettings from "./conditions/index.js";
import XActionSettingsCard from "./layout/XActionSettingsCard.vue";
// import XActionSettingsItem from "./layout/XActionSettingsItem.vue";

// import XArgsCodeSettings from "./actionsettingsform/XArgsCodeSettings.vue";
// import XDataCodeSettings from "./actionsettingsform/XDataCodeSettings.vue";
import { XComponentForm } from "./actionsettingsform/componentform/index.js";

const props = defineProps({
  actionSettings: {},
});
const emits = defineEmits(["update:actionSettings"]);
const componentForm = ref();

defineExpose({
  validateSettings: async () => {
    try {
      const result = await componentForm.value.tryCommitForm();
      return result;
    } catch (err) {
      console.log(err, "err");
      return false;
    }
  },
});
</script>
<template>
  <div class="x-component-action-panel">
    <!-- <div>方法调用</div> -->
    <!-- 
    <div>
      {{ props.actionSettings }}
    </div> 
    -->
    <XActionSettingsCard caption="组件方法">
      <XComponentForm ref="componentForm" v-model="props.actionSettings" />
    </XActionSettingsCard>
    <XBehaviorSettings v-model="props.actionSettings" />
    <XActionCommonSettings v-model="props.actionSettings" />
  </div>
</template>
