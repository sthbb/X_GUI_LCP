<script setup>
import { defineProps, toRef, watch, ref, onMounted } from "vue";
import { Api, XEvtContext } from "@lcp/xrenderer/hooks/index.js";

import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
const { FormItemRegister } = Registers;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refPlaceholder,
  refName,
  refLabel,
  refLabelWidth,
  refRules,
  refReadonly,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const refOptions = ref([]);
//是否可清空
const refClearable = toRef(props, "clearable");
const refTargetName = toRef(props, "targetName");
//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
const {
  data,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [], //此处配置的是defaultValue的默认值,defaultValue也可在dataSource的JSON中做配置
});
//参数组改变事件
const paramGroupchange = (selectedOption) => {
  if (selectedOption == "") {
    scopedData.value[refTargetName.value] = null;
    scopedData.value[refName.value] = null;
  } else {
    let selectedData = selectedOption.split("_");
    scopedData.value[refName.value] = selectedData[0];
    scopedData.value[refTargetName.value] = selectedData[1];
  }
};

defineExpose({
  ...methods,

  reload: () => {
    forceRefresh.value();
  },
});
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :rules="refRules"
    :prop="refName"
    :labelWidth="refLabelWidth"
    v-if="refVisible"
  >
    <el-select
      filterable
      :loading="loading"
      :clearable="refClearable"
      :disabled="refDisabled"
      :readonly="refReadonly"
      v-model="scopedData[refName]"
      :class="['c-select', className]"
      :placeholder="t(refPlaceholder)"
      @change="paramGroupchange"
      popperClass="c-select-pop-custom"
    >
      <el-option
        v-for="item in data.list"
        :key="item[refName] + '_' + item[refTargetName]"
        :value="item[refName] + '_' + item[refTargetName]"
        :label="item[refName] + '(' + item[refTargetName] + ')'"
        :disabled="item.disabled"
      >
      </el-option>
    </el-select>
  </el-form-item>
</template>
