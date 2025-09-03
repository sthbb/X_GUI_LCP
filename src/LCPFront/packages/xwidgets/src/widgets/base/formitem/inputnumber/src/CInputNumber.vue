<script setup>
import { toRef, watch, defineExpose } from "vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { Common, Hooks } from "@lcp/xrenderer";
const { XEvtContext } = Hooks;
const { getStyle } = Common;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refLabelWidth,
  refWidth,
  refReadonly,
  refRules,
  refClassName,
  refIsFormItem,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

//精度
const refPrecision = toRef(props, "precision");
//步进
const refStep = toRef(props, "step");
//按钮位置
const refControlPosition = toRef(props, "controlPosition");
//最大值
const refMax = toRef(props, "max");
//最小值
const refMin = toRef(props, "min");
//输入框占位文本
const refPlaceholder = toRef(props, "placeholder");

//自定义样式
const refInputStyle = toRef(props, "inputStyle");
watch(
  () => scopedData.value[refName.value],
  (newVal, oldVal) => {
    console.log(oldVal, "oldVal");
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
    v-show="refVisible"
    :label="t(refLabel)"
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :labelWidth="refLabelWidth"
    :rules="refRules"
  >
    <el-input-number
      v-model="scopedData[refName]"
      :disabled="refDisabled"
      :precision="refPrecision"
      :step="refStep"
      :controls-position="refControlPosition"
      :max="refMax"
      :min="refMin"
      :placeholder="t(refPlaceholder)"
      :style="{ width: refWidth, ...getStyle(refInputStyle) }"
    ></el-input-number>
  </el-form-item>
</template>
