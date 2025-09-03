<script setup>
import { ref, toRef, defineProps, computed } from "vue";
import EachItem from "./EachItem.vue";
import { Hooks } from "@lcp/xrenderer";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { WidgetExpressionProp } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  dndProp,
  t, //翻译方法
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

const refSource = toRef(props, "source");
const refItems = toRef(props, "items");

//数据
const data = WidgetExpressionProp.useExpressionProp(
  refName.value ? ref(scopedData.value[refName.value]) : refSource,
  scopedData,
  true //是否深拷贝、可避免递归循环问题
);
</script>

<template>
  <div v-show="refVisible">
    <div
      v-for="(item, index) in data"
      :key="index"
      :class="['dnd-widget', 'dnd-container', 'dnd-area', refClassName]"
      :data-dnd-key="dndKey"
      :data-style-key="dndKey"
      :data-dnd-prop="dndProp('body')"
    >
      <EachItem :itemValue="item" :itemFormat="refItems"></EachItem>
    </div>
  </div>
</template>
