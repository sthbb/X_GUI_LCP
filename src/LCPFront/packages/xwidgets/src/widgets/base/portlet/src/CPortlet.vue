<script setup>
import { defineProps, ref, watch } from "vue";
import { XSchemaNode, Hooks, Common } from "@lcp/xrenderer";

import CTabs from "@/widgets/base/tabs";
import { Definition } from "../Definition.js";

const { ScopedData } = Hooks;
const { getStyle, getSourceData } = Common;

const props = defineProps(Definition.propsDefinition);
let scopedData = ScopedData.useScopedData();
const getData = getSourceData(props, scopedData.value);
const { className, style, description, toolbar, ...restProps } = getData;
let initTabs = ref([]);
//配置数据源
let { data = [] } =
  (props.dataSource && Object.keys(props.dataSource).length > 0 &&
    Api.useApi(props.dataSource, scopedData, {})) ||
  {};
watch(data, (newVal) => {
  initTabs.value =
    newVal && newVal.length > 0
      ? newVal.map((v) => {
          return {
            ...v,
            ...getSourceData(props.tabs.length > 0 ? props.tabs[0] : {}, v),
          };
        })
      : [];
});
const isActive = ref(0);
const tabChange = (index) => {
  isActive.value = index;
};
</script>
<template>
  <div
    :class="[
      'c-portlet',
      className,
      { 'no-header': hideHeader, 'no-divider': divider },
    ]"
    :style="getStyle(getData.style)"
  >
    <CTabs v-bind="restProps" @change="tabChange">
      <template v-slot:description v-if="description">
        <span class="des">{{ getData.description }}</span>
      </template>
      <template v-slot:toolbar v-if="toolbar.length > 0">
        <XSchemaNode :config="toolbar" />
      </template>
      <template
        v-slot:childToolbar
        v-if="
          tabs.length > 0 &&
          tabs[isActive].toolbar &&
          tabs[isActive].toolbar.length > 0
        "
      >
        <XSchemaNode :config="tabs[isActive].toolbar" />
      </template>
    </CTabs>
  </div>
</template>
