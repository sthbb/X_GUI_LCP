<script setup>
import { defineProps, defineEmits, watch, ref, computed } from "vue";
import XCodeMirror from "@/components/XCodeMirror.vue";
const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);

const enabled = computed({
  set: (val) => {
    if (val) {
      emits("update:modelValue", props.modelValue ?? `xxx`);
    } else {
      emits("update:modelValue", undefined);
    }
  },
  get: () => {
    return props.modelValue === null || props.modelValue === undefined
      ? false
      : true;
  },
});
</script>
<template>
  <div class="x-output-var-settings">
    <div>
      <el-switch v-model="enabled" active-text="输出变量"></el-switch>
    </div>
    <div v-if="enabled">
      <el-input
        :modelValue="props.modelValue"
        @update:modelValue="(val) => emits('update:modelValue', val)"
        style="width: 100%"
      />
    </div>
  </div>
</template>
