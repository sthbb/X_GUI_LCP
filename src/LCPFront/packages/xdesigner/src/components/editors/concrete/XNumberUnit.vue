<script setup>
import { computed, watch, ref } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import { units } from "../../utils/simpleSelectData";
const { Expression } = Utils;
const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
const getCurrentValue = (data = props.modelValue) => {
  const childKey = props.propInfo.propChildBind || "";
  const defaultValue = props.propInfo.defaultValue
  return data ? (childKey ? (data[childKey] || defaultValue) : data) : defaultValue;
};
let getUnit = ref("px");
const getValue = computed(() => {
  return parseFloat(getCurrentValue()) || undefined;
});
// 筛选
const handleChange = (value, type) => {
  let newValue = null;
  const childKey = props.propInfo.propChildBind || "";
  let temp = props.modelValue || {};
  if (type === 2 && !getValue?.value) {
    getUnit.value = value;
    return;
  }
  newValue = type === 1 ? value + getUnit.value : getValue.value + value;
  if (childKey) {
    temp[childKey] = newValue;
  }
  emits("update:modelValue", childKey ? temp : newValue);
};
watch(
  () => props.modelValue,
  (newValue) => {
    const value = getCurrentValue(newValue);
    const splits = (value && value.split(parseFloat(value))) || [];
    getUnit.value = splits.length > 1 ? splits[1] : "px";
  },
  {
    deep: true,
    immediate:true
  }
);
const getLimitValue = (type)=>{
  const currentValue = Expression.evaluate(props.propInfo[type], props.modelValue || {})
  const hasUnit = units.some(v=>currentValue && typeof(currentValue) === 'string' && currentValue.includes(v))
  return hasUnit ? currentValue.split(getUnit.value)[0] : currentValue
}
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-input-number
      :model-value="getValue"
      controls-position="right"
      @change="(e) => handleChange(e, 1)"
      class="unit-value"
      :min="getLimitValue('min')"
      :max="getLimitValue('max')"
    />
    <el-select
      v-model="getUnit"
      @change="(e) => handleChange(e, 2)"
      class="unit-selecct"
    >
      <el-option
        v-for="item in units"
        :key="item"
        :label="item"
        :value="item"
      />
    </el-select>
  </el-form-item>
</template>
<style lang="scss" scoped>
.unit-value {
  width: calc(100% - 56px);
  :deep(.el-input__wrapper) {
    background: #f7f8fa;
    border-radius: 4px 0px 0px 4px;
  }
}
.unit-selecct {
  width: 56px !important;
  margin-left: -1px;
  :deep(.el-input__wrapper) {
    background: #f7f8fa;
    border-radius: 0px 4px 4px 0;
  }
}
</style>
