<script setup>
import { computed, watch, onMounted } from "vue";
import { getChangeValue, getCurrentValue } from "../../utils/comData";
import { isEmpty } from "lodash-es";

import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});

const { t } = I18n.useTranslate();

// 当文本域限制高度操作
const getSpecialValue = computed(() => {
  const specilaKeys = ["minRows", "maxRows"];
  const {
    modelValue = {},
    propInfo: { propBind },
  } = props;
  let isOk = false;
  if (propBind === "autosize") {
    for (let key in modelValue) {
      if (specilaKeys.includes(key) && modelValue[key]) {
        isOk = true;
      }
    }
  } else if (propBind === "toolbar") {
    isOk = modelValue?.length >= 0 || modelValue?.body?.length >= 0;
  }
  return isOk;
});
// watch(
//   () => props.modelValue,
//   (newVal) => {
//     if (!newVal && props.propInfo.propBind == "toolbar") {
//       emits("deleteProp");
//     }
//   },
//   { deep: true }
// );
// watch(
//   () => props.propInfo.defaultValue,
//   (newValue, oldValue) => {
//     newValue !== oldValue &&
//       emits("update:modelValue", getChangeValue(newValue, props));
//   },
//   {
//     immediate: true,
//   }
// );
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
onMounted(() => {
  emits("update:modelValue", getChangeValue( props.modelValue ?? props.propInfo.defaultValue, props));
})
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-switch :modelValue="getSpecialValue || getCurrentValue(props)" @update:modelValue="(v) =>
    emits(
      'update:modelValue',
      props.propInfo.propBind === 'toolbar'
        ? v
          ? []
          : emits('deleteProp')
        : getChangeValue(v, props)
    )
    " :activeValue="props.propInfo.activeValue" :inactiveValue="props.propInfo.inActiveValue">
    </el-switch>
    <!-- <el-button :icon="Delete" @click="(v) => emits('deleteProp')" /> -->
  </el-form-item>
</template>
