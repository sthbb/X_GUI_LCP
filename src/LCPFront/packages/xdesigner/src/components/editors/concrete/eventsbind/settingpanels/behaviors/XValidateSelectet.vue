<script setup>
import { defineProps, defineEmits, watch, ref, computed } from "vue";
import { DesignerContext } from "../../../../../hooks/index.js";
import XCodeMirror from "@/components/XCodeMirror.vue";
const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);

const { idList } = DesignerContext.useContext();

const _ids = computed(() => {
  if (props.modelValue === undefined || props.modelValue === null) {
    return [];
  }
  if (props.modelValue.trim() === "") {
    return [];
  }
  const _v = props.modelValue.split(",");
  return _v;
});
const handleUpdateIds = (_val) => {
  emits("update:modelValue", _val?.join?.(","));
};

const enabled = computed({
  set: (val) => {
    if (val) {
      emits("update:modelValue", props.modelValue ?? "");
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
  <div class="x-validate-select">
    <div>
      <el-switch v-model="enabled" active-text="启用"></el-switch>
    </div>
    <div v-if="enabled">
      <el-select
        filterable
        allow-create
        clearable
        multiple
        :modelValue="_ids"
        @update:modelValue="handleUpdateIds"
        :style="{ width: '100%' }"
      >
        <el-option
          v-for="item in idList"
          :key="`_xvalidate_idselect_option_${item._id}`"
          :label="item._id"
          :value="item._id"
        />
      </el-select>
    </div>
  </div>
</template>
