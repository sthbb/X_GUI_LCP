<script setup>
import { watch } from "vue";
import { getChangeValue, getCurrentValue } from "../../utils/comData";
import { Delete } from "@element-plus/icons-vue";
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
watch(
  () => props.propInfo.defaultValue,
  (newValue, oldValue) => {
    newValue !== oldValue &&
      emits("update:modelValue", getChangeValue(newValue, props));
  },
  {
    immediate: true,
  }
);
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-input-number
      style="
        width: calc(100% - 42px);
        border-radius: 4px 0 0 4px;
        font-size: 20px;
      "
      :modelValue="getCurrentValue(props)"
      @update:modelValue="
        (v) => emits('update:modelValue', getChangeValue(v, props))
      "
      :min="propInfo.min"
      :max="propInfo.max"
      :step-strictly="propInfo.stepStrictly"
    >
    </el-input-number>
    <el-button
      style="
        width: 42px;
        margin-left: -2px;
        border-radius: 0 4px 4px 0;
        background-color: #f5f7fa;
      "
      :icon="Delete"
      @click="(v) => emits('deleteProp')"
    />
  </el-form-item>
</template>
<style lang="scss" scoped></style>
