<script setup>
import { defineProps, toRef } from "vue";
//import { FormItemRegister } from "@/registers";
import { Expression } from "@lcp/xrenderer/utils/index.js";
import { Definition } from "../Definition.js";
// import { Edit } from "@element-plus/icons-vue";

import { Registers } from "@lcp/xwidgets";
const { FormItemRegister } = Registers;
//属性定义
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
  refLabelWidth,
  refReadonly,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
//自定义样式
const refInputStyle = toRef(props, "inputStyle");
//输入框占位文本
const refPlaceholder = toRef(props, "placeholder");

//表达式的生成规则
const refGenerateRule = toRef(props, "generateRule");

//点击时,填充value到自定义生成的元素
const handleGenerateFileId = (evt) => {
  if (refGenerateRule.value !== undefined && refGenerateRule.value !== null) {
    //根据表达式解析赋值
    scopedData.value[refName.value] = Expression.evaluate(
      refGenerateRule.value,
      scopedData.value
    );
  } else {
    console.warn("未设置表达式生成规则");
  }
  //console.log(evt, "evt");
};
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    v-show="refVisible"
  >
    <el-input
      :disabled="refDisabled"
      :readonly="refReadonly"
      v-model="scopedData[refName]"
      :input-style="refInputStyle"
      :placeholder="t(refPlaceholder)"
    >
      <template #append>
        <el-button
          type="primary"
          @click="handleGenerateFileId"
        ></el-button>
      </template>
    </el-input>
  </el-form-item>
</template>
