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
      emits("update:modelValue", props.modelValue ?? `{"xxx": "evt.data.xxx"}`);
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
  <div class="x-args-code-settings">
    <div>
      <el-switch v-model="enabled" active-text="携带"></el-switch>
    </div>
    <div v-if="enabled">
      <XCodeMirror
        :modelValue="props.modelValue"
        @update:modelValue="(val) => emits('update:modelValue', val)"
        :width="600"
        :height="200"
      />
    </div>
  </div>
</template>
