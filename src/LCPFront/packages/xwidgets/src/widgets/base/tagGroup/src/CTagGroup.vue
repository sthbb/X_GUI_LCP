<script setup>
import { defineProps, ref, defineExpose, toRef } from "vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

//注册组件
const {
  t,
  dndKey,
  scopedData,
  refName,
  refLabel,
  refRules,
  refLabelWidth,
  refWidth,
  refVisible,
  refClassName,
  refIsFormItem,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
const common = WidgetRegister.registCommon(Definition, props);
//属性定义
const props = defineProps(Definition.propsDefinition);
const refClosable = toRef(props, "closable");
const handleClose = (item) => {
  scopedData.value[refName.value] = scopedData.value[refName.value].filter(
    (v) => v != item
  );
};
const tagOptions = ref(props.tagOptions || []);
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
    :class="['dnd-widget', 'dnd-common', refClassName, {'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      :class="['c-tag-group', { 'border': props.isBorder }]"
      :style="{ padding: 0, paddingLeft: '12px' }"
    >
      <div
        :key="item"
        v-for="item in ((scopedData[refName] || tagOptions) || [])"
      >
        <el-tag :closable="refClosable" @close="handleClose(item)"  :style="{ width: refWidth }">{{
          t(item)
        }}</el-tag>
      </div>
    </div>
  </el-form-item>
</template>
