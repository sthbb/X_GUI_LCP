<script setup>
import {
  defineProps,
  defineEmits,
  computed,
  onMounted,
  defineExpose,
  ref,
} from "vue";
import XFormulaEditor from "../../../../../../XFormulaEditor.vue";
// import XActionSettingsItem from "../../layout/XActionSettingsItem.vue";
// import XArgsCodeSettings from "./XArgsCodeSettings.vue";
// import XDataCodeSettings from "./XDataCodeSettings.vue";

const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);

const handleArgsType = (_val) => {
  if (props.modelValue.args === null || props.modelValue.args === undefined) {
    props.modelValue.args = {};
  }
  props.modelValue.args.type = _val;
};
const handleArgsMessage = (_val) => {
  if (props.modelValue.args === null || props.modelValue.args === undefined) {
    props.modelValue.args = {};
  }
  props.modelValue.args.message = _val;
};
const options = ref([
  {
    label: "success",
    value: "success",
  },
  {
    label: "warning",
    value: "warning",
  },
  {
    label: "info",
    value: "info",
  },
  {
    label: "error",
    value: "error",
  },
]);
</script>

<template>
  <el-form :model="props.modelValue" label-width="120px">
    <el-form-item label="type">
      <el-select
        :modelValue="props.modelValue.args?.type"
        @update:modelValue="handleArgsType"
      >
        <el-option
          v-for="item in options"
          :key="`x_designer_toastform_option_${item.value}`"
          :label="item.label"
          :value="item.value"
      /></el-select>
    </el-form-item>
    <el-form-item label="消息">
      <XFormulaEditor
        :modelValue="props.modelValue.args?.message"
        @update:modelValue="handleArgsMessage"
      />
    </el-form-item>
  </el-form>
</template>
