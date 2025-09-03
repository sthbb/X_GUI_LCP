<script setup>
import { defineProps, toRef, defineExpose } from "vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

//属性定义
const props = defineProps(Definition.propsDefinition);

//是否显示统计字数
const refShowWordLimit = toRef(props, "showWordLimit");
//输入框占位文本
const refPlaceholder = toRef(props, "placeholder");

//注册组件
const {
  t, //翻译方法
  dndKey,
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refLabelWidth,
  refWidth,
  refReadonly,
  refClassName,
  refIsFormItem,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
defineExpose({
  ...methods,
});
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    v-show="refVisible"
    :class="['w-100', 'dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
  >
    <el-input
      v-model="scopedData[refName]"
      :disabled="refDisabled"
      type="textarea"
      :autosize="props.autosize"
      :show-word-limit="refShowWordLimit"
      :placeholder="t(refPlaceholder)"
      :maxlength="props.maxLength"
      :minlength="props.minLength"
      :style="{ width: refWidth }"
    >
    </el-input>
  </el-form-item>
</template>
