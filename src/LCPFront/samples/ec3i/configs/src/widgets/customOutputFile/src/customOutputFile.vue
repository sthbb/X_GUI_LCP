<script setup>
import { defineProps, toRef, ref } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
import { ElNotification } from "element-plus";
import recipeUtil from "./recipeStrUtils.js";

const { Api } = Hooks;
const { FormItemRegister } = Registers;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  refVisible,
  scopedData,
  refLabel,
  methods,
  events: {},
} = FormItemRegister.registFormItem(Definition, props);

//数据源
const refDataSource = toRef(props, "dataSource");

//按钮图标
const refIcon = toRef(props, "icon");

//转换时间格式
const Format = (fmt, date) => {
  let o = {
    "M+": date.getMonth() + 1, //月份
    "d+": date.getDate(), //日
    "h+": date.getHours(), //小时
    "m+": date.getMinutes(), //分
    "s+": date.getSeconds(), //秒
    "q+": Math.floor((date.getMonth() + 3) / 3), //季度
    S: date.getMilliseconds(), //毫秒
  };
  if (/(y+)/.test(fmt))
    fmt = fmt.replace(
      RegExp.$1,
      (date.getFullYear() + "").substr(4 - RegExp.$1.length)
    );
  for (let k in o)
    if (new RegExp("(" + k + ")").test(fmt))
      fmt = fmt.replace(
        RegExp.$1,
        RegExp.$1.length == 1 ? o[k] : ("00" + o[k]).substr(("" + o[k]).length)
      );
  return fmt;
};
//获取要导出的数据
const {
  data,
  p,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {
    records: [],
  },
});

const handleClick = async () => {
  forceRefresh.value();
  await p.value;

  let nowP = new Date();
  if (data.value.IsOk) {
    let timeFmt = Format("yyyyMMddHHmm", nowP);
    const fileName = `RECIPE_${scopedData.value.rowData.MODEL_ID}_${scopedData.value.rowData.RECIPE_VER}_${timeFmt}`;
    let recipeBase64Str = JSON.parse(data.value.Dict);
    recipeUtil.saveAsFile(recipeBase64Str, fileName);
  } else {
    ElNotification({
      title: "warning",
      message: data.value.Msg,
      type: "warning",
    });
  }
};
</script>

<!-- 导入功能 -->
<template>
  <span class="c-action" v-show="refVisible">
    <el-button @click="handleClick" :icon="refIcon">
      {{ t(refLabel) }}
    </el-button>
  </span>
</template>
