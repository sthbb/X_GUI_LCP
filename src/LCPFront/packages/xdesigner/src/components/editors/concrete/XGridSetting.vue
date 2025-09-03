<script setup>
import { Hooks, Utils } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { Identity } = Utils;

//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
const getCurrentValue = (newValue) => {
  const { modelValue } = props;
  const oldValue = modelValue.length;
  let newData = [...modelValue];
  if (newValue > oldValue) {
    const ctype = newData[0].ctype
    for (let i = 0; i < newValue - oldValue; i++) {
      newData.push({
        ctype,
        body: [],
        dndKey: Identity.newDndKey(),
      });
    }
  } else if (newValue < oldValue) {
    newData = newData.slice(0, newValue);
  }
  return newData;
};
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-select
      :model-value="props.modelValue.length || props?.propInfo?.defaultValue"
      :placeholder="t('com_select_placeholder')"
      @update:modelValue="(v) => emits('update:modelValue', getCurrentValue(v))"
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
