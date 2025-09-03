<script setup>
import { watch } from "vue";
import { getChangeValue, getCurrentValue } from "../../utils/comData";
import { Hooks } from "@lcp/xrenderer";
import { Delete } from "@element-plus/icons-vue";

const { I18n } = Hooks;
const { t } = I18n.useTranslate();
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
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
    <el-time-select
      :modelValue="getCurrentValue(props)"
      @update:modelValue="
        (v) => emits('update:modelValue', getChangeValue(v, props))
      "
      :start="props.propInfo.start"
      :step="props.propInfo.step"
      :end="props.propInfo.end"
      :clearable="props.propInfo.clearable"
    >
    </el-time-select>
  </el-form-item>
</template>
