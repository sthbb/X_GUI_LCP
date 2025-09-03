<script setup>
import { defineProps, defineEmits, ref } from "vue";
import { cloneDeep } from "lodash-es";
import { Hooks } from "@lcp/xrenderer";
import XActionSettingDialog from "./eventsbind/XActionSettingDialog.vue";
import { Delete } from "@element-plus/icons-vue";

const { I18n } = Hooks;
//action的相关属性
const _actionProps = {
  actionType: {}, //action配置
  componentId: {}, //组件Id
  expression: {}, //执行条件表达式
  methodName: {}, //方法名
  target: {}, //目标组件reload用,可多个,支持字符串拼接
  args: {},
  data: {},
  dataMergeMode: {},
  outputVar: {},
  //dialog专用
  dialog: {},
  //action执行结束后的配置
  feedback: {},
  message: {}, //返回消息提示框
  reload: {},
  close: {},
  api: {},
  //执行表达式
  expression: {},
  stopExpression: {},
  stopAfterExpression: {},
};

//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);

//显示框
const dialogVisible = ref(false);

//确定
const handleOk = (val) => {
  if (!props.modelValue) {
    throw new Error("要action-button修改的对象不存在");
  }
  const delKeys = Object.keys(_actionProps);
  const _target = props.modelValue;
  for (const _k of delKeys) {
    delete _target[_k];
  }
  //直接修改对象对应的属性&&对象只读不可修改对象本身
  Object.assign(_target, val ?? {});
  //关闭对话框
  dialogVisible.value = false;
  //emits("update:modelValue", _target);
};
//进行配置
const handleSettings = () => {
  dialogVisible.value = true;
};
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-button @click="handleSettings"
      >点击配置:{{ props?.modelValue?.actionType }}</el-button
    >
    <XActionSettingDialog
      v-if="dialogVisible"
      v-model="dialogVisible"
      :actionSettings="props.modelValue"
      @ok="handleOk"
    />
  </el-form-item>
</template>
