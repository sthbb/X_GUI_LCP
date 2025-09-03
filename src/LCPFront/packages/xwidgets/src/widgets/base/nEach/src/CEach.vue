<script setup>
import { ref, toRef, defineProps, computed } from "vue";

import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { XSchemaNode, Scoped, Hooks } from "@lcp/xrenderer";

const { XScopedDataCreateProvider } = Scoped;

const { WidgetExpressionProp, WidgetRenderMode } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  renderMode,
  dndKey,
  dndProp,
  refClassName,
  t, //翻译方法
  scopedData,
  refVisible
} = WidgetRegister.registCommon(Definition, props);

const refName = toRef(props, "name");
const refSource = toRef(props, "source");
const refItems = toRef(props, "body");

//数据
let data; //为空时默认[{}],防止设计器中拖拽时子元素消失
if (renderMode.value == WidgetRenderMode.mode.design) {
  data = refSource.value ? refSource : ref([{}]);
} else {
  data = WidgetExpressionProp.useExpressionProp(
    refName.value ? ref("${" + refName.value + "}") : refSource,
    scopedData,
    true //是否深拷贝、可避免递归循环问题
  ) ?? [{}];
}
</script>

<template>
  <div
    :data-dnd-key="dndKey"
    :class="[
      'dnd-widget',
      'dnd-common',
      'dnd-container',
      'dnd-area',
      refClassName,
    ]"
    :data-dnd-prop="dndProp('body')"
    v-show="refVisible"
  >
    <div
      v-for="(item, index) in data"
      :key="index"
      :class="[refClassName]"
      :data-style-key="dndKey"
    >
      <!-- {{ refItemValue }} -->
      <XScopedDataCreateProvider
        :scopedData="item"
        :canAccessSuperData="true"
      >
        <XSchemaNode :config="refItems"></XSchemaNode>
      </XScopedDataCreateProvider>
      <!-- <EachItem :itemValue="item" :itemFormat="refItems"></EachItem> -->
    </div>
  </div>
</template>
