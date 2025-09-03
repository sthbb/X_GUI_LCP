<script setup>
/**
 * 1 功能是transfer
 * 2 支持的参数是 filterable 是否可搜索
 * 3 filter-placeholder  搜索框占位符
 * 4 target-order 左边添加到右边的顺序
 * 5 titles 自定义列表标题
 * 6 button-texts 自定义按钮文案
 * 7 format 列表顶部勾选状态文案
 * 8 props 数据源的字段别名
 * 9 left-default-checked 初始状态下左侧列表的已勾选项的 key 数组
 * 10 right-default-checked 初始状态下右侧列表的已勾选项的 key 数组
 */
import { ref, toRef, defineExpose, computed, watch } from "vue";
import { Definition } from "../Definition.js";
import { FormItemRegister } from "@/registers";
import { Hooks } from "@lcp/xrenderer";
import { WidgetRegister } from "@/registers";

const { Api, WidgetRenderMode } = Hooks;

//注册组件
const {
  t, //翻译方法
  dndKey,
  scopedData,
  refName,
  refLabel,
  refRules,
  refLabelWidth,
  refVisible,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
const props = defineProps(Definition.propsDefinition);
const value = ref([]);

//注册组件
const common = WidgetRegister.registCommon(Definition, props);
const { scopedData: ScopedData, renderMode, methods } = common;
//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
const {
  data,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {
    total: 0,
    records: [],
  },
  refVisible
});
const filterMethod = (query, item) => {
  return item.label.toLowerCase().includes(query.toLowerCase());
};
const mockData = () => {
  let mockdatas = [];
  for (let i = 1; i < 20; i++) {
    mockdatas.push({ value: i + 1, label: `option${i + 1}` });
  }
  return mockdatas;
};
let getData = ref([]);
watch(
  () => data,
  (newData, oldData) => {
    let res =
      renderMode.value === WidgetRenderMode.mode.design
        ? mockData()
        : Array.isArray(newData?.value)
        ? newData?.value
        : newData?.value?.records;
    getData.value = (res || []).map((v) => {
      return { ...v, key: v.value };
    });
  },
  {
    immediate: true,
    deep: true,
  }
);
const rightChange = (data) => {
  scopedData.value[refName.value] = data;
};
const change = (data) => {
  scopedData.value[refName.value] =
    scopedData.value[refName.value] &&
    scopedData.value[refName.value].reduce((prev, element) => {
      if (data.includes(element)) {
        prev.push(element);
      }
      return prev;
    }, []);
};
defineExpose({
  ...methods,
  /**
   * 刷新
   */
  reload() {
    forceRefresh.value();
  },
  /**
   * 设置右侧列表数据为空
   */
  reset() {
    value.value = [];
    scopedData.value[refName.value] = []
  },
});
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-transfer
      v-model="value"
      :filterPlaceholder="t(filterPlaceholder)"
      :filterable="filterable"
      :left-default-checked="leftDefaultChecked"
      :right-default-checked="rightDefaultChecked"
      :titles="titles"
      :button-texts="buttonTexts"
      :format="format"
      :data="getData"
      :props="propsAlias"
      :targetOrder="targetOrder"
      :filter-method="filterMethod"
      @rightCheckChange="rightChange"
      @change="change"
    />
  </el-form-item>
</template>
