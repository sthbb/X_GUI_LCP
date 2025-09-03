<script setup>
import { defineProps, toRef, computed, watch } from "vue";
import CApproval from "./CApproval.vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { Hooks } from "@lcp/xrenderer";

const { Api } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  refName,
  refLabel,
  scopedData,
} = FormItemRegister.registFormItem(Definition, props);

//审核人员
const refApprovers = toRef(props, "approvers");

const refDataSource = toRef(props, "dataSource");

const refShowState = toRef(props, "showState");

const refType = toRef(props, "type");

const refStyle = toRef(props, "style");

//获取所有审核人员
const {
  data: approvalUsers,
  loading: initLoading,
  methods: { forceRefresh: initForceRefresh },
} = Api.useApi(refApprovers, scopedData, {
  defaultDefaultValue: {
    total: 0,
    records: [],
  },
});

const approvalVal = computed(() => {
  // scopedData.value[refName.value] 的值不等于null undefined ""(空字符串)时 取自身的值 否则取默认值
  return (scopedData.value[refName.value] ?? "") !== ""
    ? scopedData.value[refName.value]
    : [];
});

const updateValue = (val) => {
  scopedData.value[refName.value] = val;
};

//初始化组件信息
const {
  data,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [],
});

watch(data, (newVal, oldVal) => {
  scopedData.value[refName.value] = newVal.records?.APPROVE_CONFIG ?? undefined;
});
</script>

<template>
  <div>
    <el-form-item :label="t(refLabel)">
      <div :style="refStyle">
        <CApproval
          :modelValue="scopedData[refName]"
          @update:modelValue="updateValue"
          :settings="approvalVal"
          :approvalUsers="approvalUsers.list"
          :type="refType"
          :showState="refShowState"
        />
      </div>
    </el-form-item>
  </div>
</template>
