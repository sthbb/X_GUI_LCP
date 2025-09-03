<script setup>
import { defineProps, reactive, ref, watch } from "vue";
import { Utils } from "@lcp/xrenderer";
import { Registers } from "@lcp/xwidgets";

const { FormItemRegister } = Registers;
const { request } = Utils;
//属性定义
const props = defineProps({});
//注册组件
const {
  t, //翻译方法
  scopedData,
} = FormItemRegister.registFormItem({}, props);
const form = reactive({
  RECIPE_ID: scopedData.value.RECIPE_ID,
  PROD_TYPE: scopedData.value.PROD_TYPE,
});
const getProdType = async () => {
  const { data } = await request({
    method: "get",
    url: "/api/EqpManagement/GetProdTypeList",
    reqData: {},
  });
  propTypes.value = data.list || [];
};
const getOldData = () => {
  const needParams = [
    "TOTAL",
    "RECIPE_ID",
    "EQP_ID",
    "MODEL_ID",
    "PROD_TYPE",
    "RECIPE_VER",
    "RECIPE_DATA",
    "RECIPE_STATE",
    "UPDATE_USER",
    "UPDATE_TIME",
  ];
  return needParams.reduce((prev, item) => {
    if (scopedData.value[item]) {
      prev[item] = scopedData.value[item];
    }
    return prev;
  }, {});
};
const orignalData = getOldData();
scopedData.value.oldData = orignalData;
let propTypes = ref(getProdType());
watch(
  () => form,
  (newValue) => {
    scopedData.value.newData = { ...orignalData, ...newValue };
  },
  { deep: true, immediate: true }
);
</script>
<template>
  <el-form-item :label="t('tb_recipe_id')">
    <el-input v-model="form.RECIPE_ID" />
  </el-form-item>
  <el-form-item :label="t('tb_prod_type')">
    <el-select v-model="form.PROD_TYPE">
      <el-option
        v-for="item in propTypes"
        :value="item.ENUM_VAL"
        :label="item.ENUM_VAL"
      />
    </el-select>
  </el-form-item>
</template>
