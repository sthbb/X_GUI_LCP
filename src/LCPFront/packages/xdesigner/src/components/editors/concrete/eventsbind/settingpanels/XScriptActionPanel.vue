<script setup>
import { defineProps, defineEmits } from "vue";
import { XApiForm } from "../../apiform/index.js";
import XActionCommonSettings from "./conditions/index.js";

const props = defineProps({
  actionSettings: {},
});
const emits = defineEmits(["update:actionSettings"]);
</script>
<template>
  <div>
    <div>自定义脚本配置</div>
    <div>
      {{ props.actionSettings }}
    </div>
    <div>
      <XActionCommonSettings v-model="props.actionSettings" />
    </div>
  </div>
</template>
