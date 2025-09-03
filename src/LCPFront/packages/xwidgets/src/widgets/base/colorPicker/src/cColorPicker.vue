<script setup>
import { defineProps, toRef, ref, watch, onMounted, onBeforeMount } from "vue";
import tinycolor from "tinycolor2";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t, //翻译方法
  scopedData,
  refName,
  refLabel,
  refDisabled,
  refVisible,
  methods,
  refLabelWidth,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

//	写入 v-model 的颜色的格式
const refFormat = toRef(props, "format");
//预定义颜色
const refPreSetColors = toRef(props, "presetColors");

//颜色数据验证 防止数据为颜色的英文名称时 颜色显示出错
const validColor = (data) => {
  return tinycolor(data).isValid() ? tinycolor(data).toHexString() : "";
};

watch(
  () => scopedData.value[refName.value],
  () => {
    scopedData.value[refName.value] = validColor(
      scopedData.value[refName.value]
    );
  },
  { immediate: true }
);
</script>
<template>
  <el-form-item
    :prop="refName"
    :label="t(refLabel)"
    :labelWidth="refLabelWidth"
    :class="['dnd-widget', 'dnd-common', refClassName, {'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
  >
    <el-color-picker
      v-model="scopedData[refName]"
      :color-format="refFormat"
      :disabled="refDisabled"
      :predefine="refPreSetColors"
    />
  </el-form-item>
</template>
