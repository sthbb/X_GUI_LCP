<script setup>
import { ref } from "vue";
import { Definition } from "../Definition.js";
import { FormItemRegister } from "@/registers";
//注册组件
const {
  t, //翻译方法
  dndKey,
  refVisible,
  refDisabled,
  scopedData,
  refName,
  refLabel,
  refRules,
  refLabelWidth,
  refWidth,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
const props = defineProps(Definition.propsDefinition);
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-time-select
      v-model="scopedData[refName]"
      :start="props.start"
      :step="props.step"
      :end="props.end"
      :placeholder="t(placeholder)"
      :max-time="maxTime"
      :min-time="minTime"
      :format="format"
      :disabled="refDisabled"
      :editable="editable"
      :clearable="clearable"
      :size="size"
      :name="name"
      :prefix-icon="prefixIcon"
      :clear-icon="clearIcon"
      :style="{width:refWidth}"
    />
  </el-form-item>
</template>
