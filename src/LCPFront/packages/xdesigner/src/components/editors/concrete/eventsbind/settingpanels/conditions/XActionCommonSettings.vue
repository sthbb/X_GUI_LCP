<script setup>
import { defineProps, defineEmits } from "vue";
// import XConfirmBind from "./XConfirmBind.vue";
// import XPromptBind from "./XPromptBind.vue";
import XExecuteExpressionBind from "./XExecuteExpressionBind.vue";
import XStopExpressionBind from "./XStopExpressionBind.vue";
import XStopAfterExpressionBind from "./XStopAfterExpressionBind.vue";
const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);
</script>
<template>
  <div class="x-action-common-settings">
    <!-- 
    <div class="x-confirm-bind">
      <XConfirmBind v-model="props.modelValue['confirm']" />
    </div>
    <div class="x-prompt-bind">
      <XPromptBind v-model="props.modelValue['prompt']" />
    </div> 
    -->
    <div class="x-execute-expression-bind">
      <XExecuteExpressionBind v-model="props.modelValue['expression']" />
    </div>
    <div class="x-stop-expression-bind">
      <XStopExpressionBind v-model="props.modelValue['stopExpression']" />
    </div>
    <div class="x-stop-after-expression-bind">
      <XStopAfterExpressionBind
        v-model="props.modelValue['stopAfterExpression']"
      />
    </div>
    <div style="height: 10px"></div>
  </div>
</template>
<style scoped>
.x-action-common-settings > div {
  margin-top: 20px;
}
</style>
