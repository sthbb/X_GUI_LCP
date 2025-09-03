<script setup>
import { Hooks } from "@lcp/xrenderer";
import { getChangeValue, getCurrentValue } from "../../utils/comData";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel)"
    :class="props.propInfo.className"
  >
    <el-select-v2
      style="width: 100%"
      :model-value="getCurrentValue(props)"
      :placeholder="t('com_select_placeholder')"
      :filterable="props.propInfo.filterable"
      :clearable="props.propInfo.clearable || true"
      :options="props.propInfo.options || []"
      value-key="value"
      @update:modelValue="
        (v) => emits('update:modelValue', getChangeValue(v, props))
      "
    />
  </el-form-item>
</template>
