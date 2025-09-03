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
    <el-select
      :model-value="getCurrentValue(props)"
      :placeholder="t('com_select_placeholder')"
      :filterable="props.propInfo.filterable"
      :clearable="props.propInfo.clearable || true"
      @update:modelValue="
        (v) => emits('update:modelValue', getChangeValue(v, props))
      "
    >
      <el-option
        v-for="item in props.propInfo.options || []"
        :key="item[props.propInfo.valueKey] || item.value"
        :label="t(item.label)"
        :value="item.value"
        :disabled="item.disabled"
      />
    </el-select>
  </el-form-item>
</template>
