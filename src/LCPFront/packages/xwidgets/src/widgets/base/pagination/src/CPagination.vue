<script setup>
/**
 * 1 功能是分页
 * 2 支持的参数与element-plus中分页保持一致
 * 3 page-count和sizes属性同时使用时 需要有事件辅助  否则页面会出不来
 * 4 暂时不支持slots的配置  后续可以考虑添加
 */
import { defineProps, ref, defineEmits, toRef } from "vue";
import { ArrowLeft, ArrowRight } from "@element-plus/icons-vue";
import { Hooks } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";

const { ScopedData } = Hooks;
const props = defineProps(Definition.propsDefinition);

//获取数据域链(formData)
let scopedData = ScopedData.useScopedData();

const currentPage = ref(props.defaultCurrentPage || 1);
const pageSize = ref(props.defaultPageSize || 10);

const pageChange = (e, type) => {
  // 1是当前页页数 2是页码
  currentPage.value = type === 2 ? 1 : e;
  pageSize.value = type === 2 ? e : pageSize.value;
  scopedData.value = {
    ...scopedData.value,
    currentPage: currentPage.value,
    pageSize: pageSize.value,
  };
};
</script>
<template>
  <el-pagination
    v-bind="props"
    @size-change="(e) => pageChange(e, 2)"
    @current-change="(e) => pageChange(e, 1)"
    @prev-click="currentPage.value--"
    @next-click="currentPage.value++"
    v-model:current-page="currentPage"
    v-model:page-size="pageSize"
    :layout="layout.join(',')"
    :prevIcon="prevIcon || ArrowLeft"
    :nextIcon="nextIcon || ArrowRight"
  />
</template>
