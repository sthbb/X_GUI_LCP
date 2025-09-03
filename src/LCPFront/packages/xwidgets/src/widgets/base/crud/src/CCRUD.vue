<script setup>
import { defineProps, ref, toRaw, defineExpose, toRef } from "vue";
import { Hooks } from "@lcp/xrenderer";

import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

import MockCRUD from "./MockCRUD.vue";
import ServerCRUD from "./ServerCRUD.vue";
import ClientCRUD from "./ClientCRUD.vue";

const { WidgetRenderMode } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const common = WidgetRegister.registCommon(Definition, props);
const { scopedData, renderMode, dndKey, dndProp, methods, refClassName,refVisible } =
  common;

//子组件
const refSubCRUD = ref(null);

//分页模式
const refPageMode = toRef(props, "pageMode");

//对应列是否可排序
const refSortable = toRef(props, "sortable");

//判断是否有操作栏,有操作栏允许拖拽
const hasDndArea = ()=>{
  return props.columns.findIndex(v=>!v.prop && v?.render?.length >= 0) > -1
}

//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
  /**
   * 重新加载
   */
  reload() {
    return refSubCRUD.value.reload();
  },
  /**
   * 获取所有选择项
   */
  getSelectionRows() {
    return toRaw(refSubCRUD.value.getSelectionRows());
  },
  /**
   * 获取单选
   */
  getSingleSelection() {
    return toRaw(refSubCRUD.value.getSingleSelection());
  },
  /**
   * 获取表格数据
   */
  getTableData() {
    return toRaw(refSubCRUD.value.getTableData());
  },
  //获取当前选中行
  getCurrentSelection() {
    throw new Error("暂未实现");
    //return toRaw(refSubCRUD.value.getCurrentSelection());
  },
});
</script>
<template>
  <div
    :class="['c-crud', 'dnd-widget', 'dnd-container', refClassName,{'dnd-area':hasDndArea()}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="dndProp('body')"
    v-show="refVisible"
  >
    <MockCRUD
      ref="refSubCRUD"
      v-if="renderMode === WidgetRenderMode.mode.design"
      :common="common"
      :config="props"
      :sortable="refSortable"
    ></MockCRUD>
    <ServerCRUD
      ref="refSubCRUD"
      v-else-if="refPageMode === 'server'"
      :common="common"
      :config="props"
      :sortable="refSortable"
    />
    <ClientCRUD
      ref="refSubCRUD"
      v-else
      :common="common"
      :config="props"
      :sortable="refSortable"
    />
  </div>
</template>
