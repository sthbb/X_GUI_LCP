<script setup>
import { defineProps, toRef, ref, watch, computed } from "vue";
import { Hooks } from "@lcp/xrenderer";

import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { I18n, ScopedData } = Hooks;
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
  refReadonly,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

//主题
const refTitle = toRef(props, "title");

//说明
const refDesc = toRef(props, "description");

//缩略图状态下图片默认宽度
const imgWidth = toRef(props, "imgWidth");
//图片样式（原始尺寸）
const avatar = ref({
  display: "flex",
  width: undefined,
  height: undefined,
});
//根据比列计算图片大小
const refThumbSize = toRef(props, "thumbSize");

const arr = refThumbSize.value.split(":");
if (props.imageMode === "thumb") {
  //缩略图尺寸
  const picWidth = imgWidth.value + "px";
  const picHeight = (imgWidth.value * arr[1]) / arr[0] + "px";
  avatar.value.height = picHeight;
  avatar.value.width = picWidth;
}

const imgUrl = ref(null);
function getBase64() {
  if (base64.value === "" || base64.value == null) {
    imgUrl.value = "";
  } else {
    imgUrl.value =
      "data:image/png;base64," + base64.value.replace(/[\r\n]/g, "");
  }
}

const base64 = computed(() => {
  return scopedData.value[props.name] ?? "";
});

watch(base64, () => {
  if (props.urlFormate === "Base64") {
    getBase64();
  } else {
    imgUrl.value = scopedData.value[props.name];
  }
});
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div class="container">
      <li class="center">{{ t(refTitle) }}</li>
      <img :src="imgUrl" :style="avatar" />
      <li class="center">{{ t(refDesc) }}</li>
    </div>
  </el-form-item>
</template>
