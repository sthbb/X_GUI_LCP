<script setup>
import { cloneDeep, isEmpty, isArray, isString } from "lodash-es";
import { watch, ref } from "vue";

//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});

const emits = defineEmits(["update:modelValue", "deleteProp"]);

const updateDefaultValue = (val) => {
  if (isEmpty(val)) delete props.modelValue.defaultValue;
  else props.modelValue.defaultValue = val;
};
const updateDateMode = (val) => {
  if (isEmpty(val)) {
    delete props.modelValue.defaultValue;
    delete props.modelValue.dateMode;
  } else {
    if ((val === 'datetime' && isArray(props.modelValue.defaultValue)) || (val === 'datetimerange' && isString(props.modelValue.defaultValue)))
      delete props.modelValue.defaultValue;
    props.modelValue.dateMode = val;
  }

};
const options = ref([
  {
    label: "datetimerange",
    value: "datetimerange",
  },
  {
    label: "datetime",
    value: "datetime",
  },
]);
// watch(
//   () => props.modelValue.dateMode,
//   (newVal, oldVal) => {
//     if (oldVal != undefined && oldVal != newVal) {
//       delete props.modelValue.defaultValue;
//     }
//   }
// );
</script>
<template>
  <el-form-item :label="props.propInfo.propLabel">
    <el-date-picker :modelValue="props.modelValue.defaultValue" @update:modelValue="(val) => updateDefaultValue(val)"
      value-format="YYYY-MM-DD HH:mm:ss" :type="props.modelValue.dateMode ?? 'datetimerange'" :clearable="true">
    </el-date-picker>
  </el-form-item>
  <el-form-item label="时间选择模式">
    <el-select :modelValue="props.modelValue.dateMode" @update:modelValue="(val) => updateDateMode(val)" suffix-icon=""
      filterable style="width:calc(100% - 42px); border-radius: 4px 0 0 4px; font-size: 20px">
      <el-option v-for="(item, index) in options" :key="index" :label="item.label" :value="item.value"></el-option>
    </el-select>
  </el-form-item>
</template>
