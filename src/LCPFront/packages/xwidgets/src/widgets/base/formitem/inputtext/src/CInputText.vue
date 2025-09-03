<script setup>
import { defineProps, toRef, watch } from "vue";

import { FormItemRegister } from "@/registers";
import { Hooks, Common } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";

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
  refRules,
  refLabelWidth,
  refWidth,
  refReadonly,
  refClassName,
  refIsFormItem,
  methods,
  events: { change: changeHandler, enter: enterHandler },
} = FormItemRegister.registFormItem(Definition, props);
//自定义样式
const refInputStyle = toRef(props, "inputStyle");
//输入框占位文本
const refPlaceholder = toRef(props, "placeholder");
//输入框最大输入长度
const refMaxlength = toRef(props, "maxlength");
//前缀图标
const refPreIcon = toRef(props, "preIcon");
//后缀图标
const refSufIcon = toRef(props, "sufIcon");
//密码框
const refShowPassWord = toRef(props, "showPassword");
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
const enterEvent = () => {
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    event: {},
    data: {},
  });
  enterHandler.value.handle(evt);
};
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
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
  >
    <el-input
      :disabled="refDisabled"
      v-model="scopedData[refName]"
      :input-style="getStyle(refInputStyle)"
      :style="{ width: refWidth }"
      :placeholder="t(refPlaceholder)"
      :maxlength="refMaxlength"
      :show-password="refShowPassWord"
      @keyup.enter.native="enterEvent"
    >
      <template v-if="refPreIcon" #prefix>
        <i :class="refPreIcon" v-if="refPreIcon.includes('fa')"></i>
        <el-icon v-else>
          <component :is="refPreIcon" />
        </el-icon>
      </template>
      <template v-if="refSufIcon" #suffix>
        <i :class="refSufIcon" v-if="refSufIcon.includes('fa')"></i>
        <el-icon v-else>
          <component :is="refSufIcon" />
        </el-icon>
      </template>
    </el-input>
  </el-form-item>
</template>
