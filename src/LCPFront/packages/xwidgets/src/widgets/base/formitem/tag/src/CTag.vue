<script setup>
import { defineProps, toRef, ref, reactive } from "vue";
import { Definition } from "../Definition.js";
import { FormItemRegister } from "@/registers";

const props = defineProps(Definition.propsDefinition);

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
  refReadonly,
  refClassName,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
//展现模式
const refaDispalyMode = toRef(props, "displayMode");

//自定义样式
const custStyle = toRef(props, "style");

const modeBgColor = reactive({
  inactive: "#b8babf",
  processing: "#528eff",
  success: "#67c23a",
  active: "#2468f2",
  error: "#f23d3d",
  warning: "#ff9326",
});
//是否可关闭
const refClose = toRef(props, "closable");

const closeFlag = ref(true);

//隐藏标签
const close = () => {
  closeFlag.value = !closeFlag.value;
};
</script>

<template>
  <div :class="['c-tag','dnd-widget','dnd-common',refClassName]" :data-dnd-key="dndKey" :data-style-key="dndKey"  v-show="refVisible">
    <div>{{ t(refLabel) }}</div>
    <div
      :class="['contaion', refaDispalyMode]"
      v-show="closeFlag"
      :style="{
        backgroundColor:
          refaDispalyMode === 'normal' || !refaDispalyMode
            ? modeBgColor[color] || color
            : '',
        color: refaDispalyMode === 'rounded' ? modeBgColor[color] || color : '',
        ...custStyle,
      }"
    >
      <span v-if="icon" :class="['baseClass', 'icon-color', icon]"
          :style="{
            color:
              refaDispalyMode === 'status' ? modeBgColor[color] || color : '',
          }">
        <component :is="icon"></component>
      </span>
      <span>
        <slot class="tag-name">{{ scopedData[refName] }}</slot>
      </span>
      <el-icon v-show="refClose" @click="close">
        <Close />
      </el-icon>
    </div>
  </div>
</template>
