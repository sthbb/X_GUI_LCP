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
      emits(
        "update:modelValue",
        props.modelValue ?? {
          title: "标题",
          message: "消息",
          outputVar: "promptContentXXX",
        }
      );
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
        <span>Prompt确认框</span>
        <el-switch v-model="enabled" active-text="启用" inactive-text="禁用" />
      </div>
    </template>
    <template v-if="enabled" #default>
      <el-form :model="props.modelValue" label-width="120px">
        <el-form-item label="标题">
          <el-input v-model="props.modelValue.title"></el-input>
        </el-form-item>
        <el-form-item label="消息">
          <XFormulaEditor v-model="props.modelValue.message" />
        </el-form-item>
        <el-form-item label="输出变量">
          <el-input v-model="props.modelValue.outputVar"></el-input>
        </el-form-item>
      </el-form>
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
