<script setup>
import { defineProps, defineEmits, watch, ref, computed } from "vue";
import XCodeMirror from "@/components/XCodeMirror.vue";
const props = defineProps({
  modelValue: {},
  dataMergeMode: {
    default: () => "merge",
  },
});
const emits = defineEmits(["update:modelValue", "update:dataMergeMode"]);

const enabled = computed({
  set: (val) => {
    if (val) {
      emits("update:modelValue", props.modelValue ?? `{"&": "$$"}`);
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

const options = ref([
  {
    label: "merge",
    value: "merge",
  },
  {
    label: "override",
    value: "override",
  },
  {
    label: "assign",
    value: "assign",
  },
]);
</script>
<template>
  <div class="x-data-code-settings">
    <div>
      <el-switch v-model="enabled" active-text="携带"></el-switch>
    </div>
    <div v-if="enabled">
      <div>合并方式</div>
      <div>
        <el-select
          :modelValue="props.dataMergeMode"
          @update:modelValue="(v) => emits('update:dataMergeMode', v)"
          :style="{
            width: '200px',
          }"
        >
          <el-option
            v-for="item in options"
            :key="`x_designer_data_code_mergeMode_option_${item.value}`"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </div>
      <div style="height: 10px"></div>
      <div>
        <XCodeMirror
          :modelValue="props.modelValue"
          @update:modelValue="(val) => emits('update:modelValue', val)"
          :width="600"
          :height="200"
        />
      </div>
    </div>
  </div>
</template>
