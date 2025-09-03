<script setup>
import { defineProps, toRef, ref, defineExpose, watch } from "vue";
import { Hooks, Common } from "@lcp/xrenderer";
import { ButtonRegister } from "@/registers";

import { Definition } from "../Definition.js";

import * as XLSX from "xlsx";

const { Api, XEvtContext } = Hooks;
const { getStyle } = Common;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t,
  instance,
  scopedData,
  refDisabled,
  refVisible,
  refText,
  refType,
  refContent,
  refConfirm,
  refPlain,
  refRound,
  refCircle,
  refLink,
  refTitle,
  refPlacement,
  refTrigger,
  refEffect,
  refIcon,
  refClassName,
  methods,
  events: { click: clickHandler },
} = ButtonRegister.registButton(Definition, props);

//excel文件类型
const fileType = [
  "text/csv",
  "application/vnd.ms-excel",
  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
];

//表头映射字段
const refMapField = toRef(props, "mapField");
//是否解析文件
const refIsHandle = toRef(props, "isHandle");
//指定文件格式
const refAccept = toRef(props, "accept");
//文件名
const refFileName = toRef(props, "fileName");

const refName = toRef(props, "name");
const refLabel = toRef(props, "label");
let jsonData;
//表头字段映射
const dataMapping = (data) => {
  return data.map((obj) =>
    Object.fromEntries(
      Object.entries(obj).map(([key, value]) => [
        refMapField.value[key] || key,
        value,
      ])
    )
  );
};

//文件导入功能
const handleFileChange = (event) => {
  if (!event) {
    //取消上传,不走以下逻辑
    return;
  }
  const file = event.raw;
  const reader = new FileReader();
  //判断是否需要解析文件
  if (refIsHandle.value) {
    if (fileType.includes(file.type)) {
      handleExcelFile(file, reader);
    } else {
      handleTxtFile(file, reader);
    }
  } else {
    scopedData.value[refName.value] = file;
  }
  if (refFileName.value) {
    scopedData.value[refFileName.value] = file.name;
  }
};

//处理Excel文件
const handleExcelFile = (file, reader) => {
  reader.onload = (event) => {
    const fileContent = new Uint8Array(event.target.result);
    const workbook = XLSX.read(fileContent, { type: "array" });
    const worksheet = workbook.Sheets[workbook.SheetNames[0]];
    jsonData = XLSX.utils.sheet_to_json(worksheet);

    //refMapField有值 使用 map() 方法遍历数组，并将每个对象的 key 值替换为新的值
    var modifiedArray = refMapField.value ? dataMapping(jsonData) : jsonData;
    scopedData.value[refName.value] = JSON.stringify(modifiedArray, null, 2);
  };
  reader.readAsArrayBuffer(file);
};

//处理txt文件
const handleTxtFile = (file, reader) => {
  reader.onload = () => {
    const fileContent = reader.result;
    scopedData.value[refName.value] = fileContent;
  };
  reader.readAsText(file);
};

watch(
  () => scopedData.value[refName.value],
  (newVal) => {
    const evt = XEvtContext.useEvtContext({
      event: newVal,
      data: {},
    });
    //执行后返回的结果
    clickHandler.value.handle(evt);
  }
);
</script>

<!-- 导入功能 -->
<template>
  <span :class="['display-inline', 'c-action', 'dnd-widget', 'dnd-common']" v-show="refVisible" :data-dnd-key="dndKey">
    <el-tooltip v-if="refTitle" :content="t(refTitle)" :placement="refPlacement" :trriger="refTrigger"
      :effect="refEffect">
      <el-upload :accept="refAccept" :on-change="handleFileChange" :auto-upload="false" :disabled="refDisabled"
        :show-file-list="false" class="c-input-file">
        <el-button v-if="(refIcon ?? '').startsWith('fa-')" :class="[
          'display-inline',
          'dnd-widget',
          'dnd-common',
          { 'is-disabled': refDisabled },
          refClassName,
        ]" :style="{
          backgroundColor: props.backgroundColor,
          color: props.color,
          borderColor: props.borderColor,
          ...getStyle(props.style),
        }" :data-style-key="dndKey" :text="refText" :type="refType" :plain="refPlain" :round="refRound" :link="refLink"
          :circle="refCircle">
          <i :class="[refIcon, 'el-icon']"></i>
          <span>{{ t(refLabel) }}</span></el-button>
        <el-button v-else :class="[
          'display-inline',
          'dnd-widget',
          'dnd-common',
          { 'is-disabled': refDisabled },
          refClassName,
        ]" :style="{
          backgroundColor: props.backgroundColor,
          color: props.color,
          borderColor: props.borderColor,
          ...getStyle(props.style),
        }" :data-style-key="dndKey" :text="refText" :type="refType" :plain="refPlain" :round="refRound" :link="refLink"
          :circle="refCircle" :disabled="refDisabled" :icon="refIcon">{{ t(refLabel) }}
        </el-button>
      </el-upload>
    </el-tooltip>
    <el-upload v-else :accept="refAccept" :on-change="handleFileChange" :auto-upload="false" :disabled="refDisabled"
      :show-file-list="false" class="c-input-file">
      <el-button v-if="(refIcon ?? '').startsWith('fa-')" :class="[
        'display-inline',
        'dnd-widget',
        'dnd-common',
        { 'is-disabled': refDisabled },
        refClassName,
      ]" :style="{
        backgroundColor: props.backgroundColor,
        color: props.color,
        borderColor: props.borderColor,
        ...getStyle(props.style),
      }" :data-style-key="dndKey" :text="refText" :type="refType" :plain="refPlain" :round="refRound" :link="refLink"
        :circle="refCircle">
        <i :class="[refIcon, 'el-icon']"></i>
        <span>{{ t(refLabel) }}</span></el-button>
      <el-button v-else :class="[
        'display-inline',
        'dnd-widget',
        'dnd-common',
        { 'is-disabled': refDisabled },
        refClassName,
      ]" :style="{
        backgroundColor: props.backgroundColor,
        color: props.color,
        borderColor: props.borderColor,
        ...getStyle(props.style),
      }" :data-style-key="dndKey" :text="refText" :type="refType" :plain="refPlain" :round="refRound" :link="refLink"
        :circle="refCircle" :disabled="refDisabled" :icon="refIcon">{{ t(refLabel) }}
      </el-button>
    </el-upload>
  </span>
</template>
