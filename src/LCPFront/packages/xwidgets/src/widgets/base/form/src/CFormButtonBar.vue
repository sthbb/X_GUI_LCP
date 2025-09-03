<script setup>
import { defineProps, toRef } from "vue";

//按钮容器
import { XSchemaNode } from "@lcp/xrenderer";

const props = defineProps({
  buttons: {},
  buttonPosition: String,
  buttonLabelWidth: {},
});
const refButtons = toRef(props, "buttons");
</script>
<template>
  <el-form-item
    v-if="refButtons"
    :labelWidth="props.buttonLabelWidth"
    class="m-r-0"
  >
    <div :class="['w-100', 'display-flex', props.buttonPosition]">
      <XSchemaNode :config="refButtons" />
    </div>
  </el-form-item>
</template>
