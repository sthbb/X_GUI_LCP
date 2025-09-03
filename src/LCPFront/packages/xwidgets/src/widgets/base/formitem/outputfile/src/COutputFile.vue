<script setup>
import { defineProps, toRef, ref, unref, defineExpose, toRaw } from "vue";
import { Hooks, Common } from "@lcp/xrenderer";
import { ButtonRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { ElNotification } from "element-plus";
import { Expression } from "@lcp/xrenderer/utils/index.js";

import * as XLSX from "xlsx";

const { Api, XEvtContext, WidgetAction } = Hooks;
const { getStyle } = Common;

//属性定义
const props = defineProps(Definition.propsDefinition);

//注册组件
const {
  dndKey,
  t, //翻译方法
  refVisible,
  refDisabled,
  refPlain,
  refRound,
  refCircle,
  refLink,
  refTitle,
  scopedData,
  refClassName,
  refPlacement,
  refTrigger,
  refEffect,
  refText,
  methods,
  events: { click: clickHandler },
} = ButtonRegister.registButton(Definition, props);

//actionHandler
//执行action所用的点击事件
// const actionHandler = WidgetAction.useActionHandler(props, {
//   refSelfNamespace: refNamespace,
//   scopedData,
//   instance: instance,
//   router: router,
// });
const refColumns = toRef(props, "columns");

const refFileName = toRef(props, "fileName");

const refType = toRef(props, "type");

const refButtonType = toRef(props, "buttonType");

const refDataName = toRef(props, "dataName");

//表头映射字段
const refMapField = toRef(props, "mapField");

//数据源
const refDataSource = toRef(props, "dataSource");

//直接导出的数据
const refSource = toRef(props, "source");

//是否需要预览
const refIsPreview = toRef(props, "isPreview");

//导出的是否是模板
const refIsTemplate = toRef(props, "isTemplate");

//导出的是否是模板
const refDownloadStream = toRef(props, "downloadFileStream");

//按钮图标
const refIcon = toRef(props, "icon");

const refRequireParams = toRef(props, "requireParams");

//是否使用文件原来的文件名
const refUseSelfFileName = toRef(props, "useSelfFileName");
const refLabel = toRef(props, "label");

//Excel文件类型
const fileTypes = ["csv", "xlsx", "xls"];

//需要导出的文件内容
const exportData = ref(null);
//获取要导出的数据
const {
  data,
  loading,
  p,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {
    records: [],
  },
  refVisible,
});

//表头字段映射
const dataMapping = (data) => {
  if (refMapField.value) {
    // 转换后的数组
    const transformedArray = data.map((obj) => {
      // 创建新的对象
      const newObj = {};

      // 遍历映射对象的属性
      for (let key in refMapField.value) {
        // 如果属性存在于原始数据中，则将值替换为原始数据中对应的值
        if (refMapField.value[key]) {
          newObj[t(refMapField.value[key])] = obj[key];
        }
        // 如果属性不存在于原始数中，则将其值设置为 null
        if (!(key in obj)) {
          newObj[t(refMapField.value[key])] = null;
        }
      }

      return newObj;
    });
    return transformedArray;
  } else {
    return data;
  }
};

//获取导出数据
const getExportData = async () => {
  if (refDataSource.value) {
    forceRefresh.value();
    //等待接口返回数据在往下执行
    await p.value;
    return data.value;
  } else if (refSource.value) {
    return scopedData.value[refSource.value];
  }
};

const handleClick = async (_event) => {
  //useEvtContext
  const evt = XEvtContext.useEvtContext({
    event: _event,
    data: {},
  });

  //执行后返回的结果
  const result = await clickHandler.value.handle(evt);
  if (result == false) return;
  console.log(result, "result...");
  for (let item of refRequireParams.value) {
    if (!scopedData.value[item]) {
      ElNotification({
        title: "Warning",
        message: t("tb_menu_pe_query1"),
        type: "warning",
      });
      return;
    }
  }

  //判断下载文件类型是
  fileTypes.includes(refType.value)
    ? downLoadExcelFile()
    : refDownloadStream.value
      ? downloadFileStream()
      : downLoadFile();
};

//直接下载文件流
const downloadFileStream = async () => {
  exportData.value = await getExportData();
  downloadFileHandler(exportData.value);
};

const downLoadFile = async () => {
  exportData.value = await getExportData();

  if ((unref(exportData.value) ?? "") == "") {
    ElNotification({
      title: "Warning",
      message: t("tb_no_data_not_export"),
      type: "warning",
    });
    return;
  }
  if (
    !refIsTemplate.value &&
    (exportData.value[refDataName.value]?.length == 0 ||
      exportData.value[refDataName.value] == "")
  ) {
    ElNotification({
      title: "Warning",
      message: t("tb_no_data_not_export"),
      type: "warning",
    });
    return;
  }
  //判断是否需要预览 暂时注释掉
  // refIsPreview.value ? window.open(exportData.value[refDataName.value]) : "";

  const hrefVal = getHrefValByFileType(toRaw(exportData.value));
  downloadFileHandler(hrefVal);
};

const downloadFileHandler = (hrefVal) => {
  var a = document.createElement("a");
  a.setAttribute("href", hrefVal);
  const fileName =
    Expression.evaluate(refFileName.value, scopedData.value) +
    (refDownloadStream.value ? "" : "." + refType.value);
  a.setAttribute(
    "download",
    refUseSelfFileName.value
      ? exportData.value[refDataName.value].split("/").pop() //获取url中的文件名
      : fileName
  ); // 自定义文件名
  document.body.appendChild(a);
  a.click();
  document.body.removeChild(a);
};

//获取不同文件类型的href值
const getHrefValByFileType = (data) => {
  if (refType.value == "txt" || refType.value == "sfm") {
    return "data:text/plain;charset=utf-8," + encodeURIComponent(data.value);
  } else if (refType.value == "xml") {
    return "data:text/xml;charset=utf-8," + encodeURIComponent(data.value);
  } else if (refType.value == "json") {
    return (
      "data:application/json;charset=utf-8," + encodeURIComponent(data.value)
    );
  } else if (refType.value == "pdf") {
    return "data:application/pdf;charset=utf-8;base64," + data.value;
  } else if (refType.value == "html") {
    return "data:text/html;charset=utf-8," + encodeURIComponent(data.value);
  } else {
    console.error(`暂不支持${refType.value}类型文件导出`);
  }
};

//不通过后端接口获取数据 直接给出导出数据 下载文件
const downloadSourceData = () => {
  const href = getHrefValByFileType(refSource);
  downloadFileHandler(href);
};

//Excel文件下载
const downLoadExcelFile = async () => {
  exportData.value = await getExportData();
  if (exportData.value == undefined) {
    ElNotification({
      title: "Warning",
      message: t("tb_no_data_not_export"),
      type: "warning",
    });
    return;
  }
  if (
    !refIsTemplate.value &&
    (exportData.value[refDataName.value].length == 0 ||
      exportData.value[refDataName.value] == "")
  ) {
    ElNotification({
      title: "Warning",
      message: t("tb_no_data_not_export"),
      type: "warning",
    });
    return;
  }
  //需要导出的数据  未指定导出列 则导出全部数据
  const outputFile =
    refColumns?.value?.length == 0
      ? exportData.value[refDataName.value]
      : JSON.parse(
        JSON.stringify(exportData.value[refDataName.value], refColumns.value)
      );
  downloadExcel(outputFile);
};

const downloadExcel = (outputFile) => {
  console.log(outputFile, "exportData");
  //导出数据为空
  // if (outputFile.length == 0) {
  //   return;
  // }
  const exportResult = refMapField.value ? dataMapping(outputFile) : outputFile;
  //创建一个新的工作簿
  const workbook = XLSX.utils.book_new();
  //生成工作表
  const worksheet = XLSX.utils.json_to_sheet(exportResult, { cellDates: true });
  // const worksheet = XLSX.utils.aoa_to_sheet(exportResult);
  // 将工作表添加到工作簿中
  XLSX.utils.book_append_sheet(workbook, worksheet, "Sheet1");
  const fileName =
    Expression.dataMapping(refFileName.value, scopedData.value) +
    "." +
    refType.value;
  // 将工作簿写入文件
  XLSX.writeFile(workbook, fileName, { cellDates: true });
};

//不通过后端接口获取数据 直接给出导出数据
const downloadSourceData2Excel = () => {
  downloadExcel(toRaw(scopedData.value[refSource.value]));
};

defineExpose({
  ...methods, //通用方法导出
  downloadSourceData2Excel,
  downloadSourceData,
});
</script>

<template>
  <span :class="['display-inline', 'c-action', 'dnd-widget', 'dnd-common']" v-show="refVisible" :data-dnd-key="dndKey">
    <el-tooltip v-if="refTitle" :content="t(refTitle)" :placement="refPlacement" :trriger="refTrigger"
      :effect="refEffect">
      <el-button v-if="(refIcon ?? '').startsWith('fa-')" @click.stop="handleClick" :class="refClassName"
        :data-style-key="dndKey" :text="refText" :type="refButtonType" :plain="refPlain" :round="refRound"
        :link="refLink" :circle="refCircle" :disabled="refDisabled">
        <i :class="[refIcon, 'el-icon']"></i>
        <span>{{ t(refLabel) }}</span></el-button>
      <el-button v-else @click.stop="handleClick" :class="refClassName" :data-style-key="dndKey" :text="refText"
        :type="refButtonType" :plain="refPlain" :round="refRound" :link="refLink" :circle="refCircle"
        :disabled="refDisabled" :icon="refIcon">{{ t(refLabel) }}
      </el-button>
    </el-tooltip>

    <template v-else>
      <el-button v-if="(refIcon ?? '').startsWith('fa-')" @click.stop="handleClick" :class="refClassName"
        :data-style-key="dndKey" :text="refText" :type="refButtonType" :plain="refPlain" :round="refRound"
        :link="refLink" :style="{
    backgroundColor: props.backgroundColor,
    color: props.color,
    borderColor: props.borderColor,
    ...getStyle(props.style),
  }" :circle="refCircle" :disabled="refDisabled">
        <i :class="['el-icon', refIcon]"></i>
        <span>{{ t(refLabel) }}</span>
      </el-button>
      <el-button v-else @click.stop="handleClick" :class="refClassName" :data-style-key="dndKey" :text="refText"
        :type="refButtonType" :plain="refPlain" :round="refRound" :link="refLink" :circle="refCircle"
        :disabled="refDisabled" :icon="refIcon" :style="{
    backgroundColor: props.backgroundColor,
    color: props.color,
    borderColor: props.borderColor,
    ...getStyle(props.style),
  }">{{ t(refLabel) }}
      </el-button></template>
  </span>
</template>
