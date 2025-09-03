<script setup>
import { toRef, defineProps, computed } from "vue";
import { Definition } from "../Definition.js";
import { FormItemRegister } from "@/registers";

const props = defineProps(Definition.propsDefinition);

//注册组件
const {
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  dndKey,
  refLabelWidth,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const refTrueVal = toRef(props, "trueValue");

const refFalseVal = toRef(props, "falseValue");

const refOptions = toRef(props, "options");

const refOnText = toRef(props, "onText");

const refOffText = toRef(props, "offText");

const refSize = toRef(props, "size");

const v = computed(() => {
  return scopedData.value[refName.value] ?? false;
});

const handleChange = (v) => {
  changeHandler.value.handle(v);
};
</script>

<template>
  <div>
    <el-form-item
      :label="t(refLabel)"
      :prop="refName"
      :rules="refRules"
      :labelWidth="refLabelWidth"
      :class="['dnd-widget','dnd-common',refClassName,{'m-b-0':!refIsFormItem}]"
      :data-dnd-key="dndKey"
      :data-style-key="dndKey"
      v-show="refVisible"
    >
      <!-- <label>{{ t(props.label) }}</label> -->
      <el-switch
        @change="handleChange"
        :modelValue="v"
        @update:modelValue="(v) => (scopedData[refName] = v)"
        :active-value="refTrueVal"
        :inactive-value="refFalseVal"
        :active-text="refOnText"
        :inactive-text="refOffText"
        :disabled="refDisabled"
        :size="refSize"
      >
      </el-switch>
      <span v-if="refOptions" class="m-l-10">{{ refOptions }}</span>
    </el-form-item>
  </div>
</template>
