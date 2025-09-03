<script setup>
import { defineProps, defineEmits, ref, computed } from "vue";
import XFormulaEditor from "../../../../../XFormulaEditor.vue";

const props = defineProps({
  modelValue: {},
});
const emits = defineEmits("update:modelValue");

const enabled = computed({
  set: (val) => {
    if (val) {
      emits("update:modelValue", props.modelValue ?? "");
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
  <el-card class="box-card">
    <template #header>
      <div class="card-header">
        <span>停止后续表达式</span>
        <el-switch v-model="enabled" active-text="启用" inactive-text="禁用" />
      </div>
    </template>
    <template v-if="enabled" #default>
      <XFormulaEditor
        :modelValue="props.modelValue"
        @update:modelValue="(val) => emits('update:modelValue', val)"
      />
    </template>

  </el-card>
</template>
<style lang="scss" scoped>
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
</style>
