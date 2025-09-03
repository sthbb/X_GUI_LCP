<script setup>
import {
  defineProps,
  defineEmits,
  computed,
  onMounted,
  defineExpose,
  ref,
  nextTick,
} from "vue";
import { Utils } from "@lcp/xrenderer";
import { DesignerContext } from "../../../../../../hooks/index.js";

const { Identity } = Utils;
const props = defineProps({
  modelValue: {},
});

const { designerInstance } = DesignerContext.useContext();

//获取默认对话框配置
const getDefaultDialogConfig = () => {
  return {
    ctype: "c-dialog",
    title: "弹出框",
    dndKey: Identity.newDndKey(),
    body: [],
  };
};
//跳转到对应的视点

const emits = defineEmits(["update:modelValue", "updateImmediateAndClose"]);

//跳转到对应的视点
const jupmpToViewport = (_dndKey) => {
  //切换视点
  nextTick(() => {
    designerInstance.exposed.handleTreeWidgetSelectedChange({
      dndKey: _dndKey,
    });
  });
};
//关闭属性编辑窗口并保存
const closeAndSave = () => {
  emits("updateImmediateAndClose");
};

const handleCreateAndJump = () => {
  props.modelValue.dialog = getDefaultDialogConfig();
  closeAndSave();
  jupmpToViewport(props.modelValue.dialog.dndKey);
};
const handleJump = () => {
  jupmpToViewport(props.modelValue.dialog.dndKey);
};
const handleClear = () => {
  delete props.modelValue["dialog"];
};
</script>
<template>
  <el-form :model="props.modelValue" label-width="120px">
    <el-button :disabled="props.modelValue.dialog" @click="handleCreateAndJump">
      新建</el-button
    >
    <el-button :disabled="!props.modelValue.dialog" @click="handleJump">
      跳转
    </el-button>
    <el-button :disabled="!props.modelValue.dialog" @click="handleClear">
      清除
    </el-button>
  </el-form>
</template>
