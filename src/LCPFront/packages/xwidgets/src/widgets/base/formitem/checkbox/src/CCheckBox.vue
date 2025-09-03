<script setup>
import { toRef, defineProps, ref, watch, onMounted, defineExpose } from "vue";
import { Hooks } from "@lcp/xrenderer";

import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { XEvtContext } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  styleKey,
  dndProp,
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  refLabelWidth,
  refClassName,
  refIsFormItem,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

//按钮模式
const refOptionType = toRef(props, "optionType");

//选项说明
const refOption = toRef(props, "option");

//标识真值
const refTrueValue = toRef(props, "trueValue");
//标识假值
const refFalseValue = toRef(props, "falseValue");

const handleCheckChange = (val) => {
  scopedData.value[refName.value] =
    val == refTrueValue.value ? refTrueValue.value : refFalseValue.value;
};

watch(
  () => scopedData.value[refName.value],
  (newVal, oldVal) => {
    //触发点击事件
    const evt = XEvtContext.useEvtContext({
      event: newVal,
      data: {},
    });
    changeHandler.value.handle(evt);
  },
  {
    immediate: false,
  }
);
defineExpose({
  ...methods,
});
</script>

<template>
  <el-form-item
    :prop="refName"
    :label="t(refLabel)"
    :rules="refRules"
    v-show="refVisible"
    :labelWidth="refLabelWidth"
    :class="[
      'c-checkbox',
      'dnd-widget',
      'dnd-common',
      { 'block-box': !props.inline,'m-b-0':!refIsFormItem },
      refClassName,
    ]"
    :data-dnd-key="dndKey"
    :data-style-key="styleKey"
  >
    <div
      v-if="refOptionType === 'default'"
      :class="props.inline ? '' : 'vertical-align'"
    >
      <el-checkbox
        :model-value="scopedData[refName]"
        :disabled="refDisabled"
        :true-label="refTrueValue"
        :false-label="refFalseValue"
        @change="handleCheckChange"
        >{{ refOption }}</el-checkbox
      >
    </div>
    <!-- 按钮模式 -->
    <div
      v-if="refOptionType === 'button'"
      :class="props.inline ? '' : 'vertical-align'"
    >
      <el-checkbox-button
        :model-value="scopedData[refName]"
        :disabled="refDisabled"
        :true-label="refTrueValue"
        :false-label="refFalseValue"
        @change="handleCheckChange"
        >{{ refOption }}</el-checkbox-button
      >
    </div>
  </el-form-item>
</template>
