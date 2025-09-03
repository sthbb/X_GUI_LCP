<script setup>
import { VAceEditor } from "vue3-ace-editor";
import ace from "ace-builds";
import { ref, toRef, onMounted, defineProps, defineExpose } from "vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

ace.config.set(
  "basePath",
  "../../../../../node_modules/ace-builds/src-noconflict"
);

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t, //翻译方法
  scopedData,
  refName,
  refLabel,
  refDisabled,
  refVisible,
  methods,
  refLabelWidth,
  refClassName,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const name = toRef(props, "dataValue");
const refIsFormItem = toRef(props, "isFormItem");
const format = toRef(props, "format");
const aceEditor = ref();
const editor = ref();
const keyword = ref();
const searchResult = ref(false);
onMounted(() => {
  editor.value = aceEditor.value._editor;

  editor.value.session.setMode(`ace/mode/${format.value}`);
});

const searchEvent = (data) => {
  if (keyword.value === data.args.data.keyword) {
    searchResult.value = false;
  } else {
    keyword.value = data.args.data.keyword;
    editor.value.find(data.args.data.keyword, {
      backwards: data.args.data.backwards,
      wrap: true,
      caseSensitive: false,
      wholeWord: false,
      regExp: false,
    });
    searchResult.value = true;
  }
};

const searchNextEvent = (data) => {
  searchEvent(data);
  if (!searchResult.value) {
    editor.value.findNext();
  }
};
const searchPreviousEvent = (data) => {
  searchEvent(data);
  if (!searchResult.value) {
    editor.value.findPrevious();
  }
};

defineExpose({
  ...methods, //通用函数导出
  searchEvent,
  searchNextEvent,
  searchPreviousEvent,
});
</script>
<template>
  <el-form-item v-if="refIsFormItem" v-show="refVisible" :prop="refName" :label="t(refLabel)"
    :labelWidth="refLabelWidth"
    :class="['c-ace-editor', 'dnd-widget', 'dnd-common', refClassName, { 'm-b-0': !refIsFormItem }]"
    :data-dnd-key="dndKey" :data-style-key="dndKey">
    <v-ace-editor ref="aceEditor" v-model:value="scopedData[name]" theme="sqlserver" :print-margin="false" :options="{
      enableBasicAutocompletion: true,
      enableSnippets: true,
      enableLiveAutocompletion: true,
    }" style="
        height: 100%;
        min-height: 100px;
        width: 100%;
        font-size: 16px;
        overflow-y: hidden !important;
        background-color: var(--el-bg-color);
      "></v-ace-editor>
  </el-form-item>
  <div v-else :class="['dnd-widget', 'dnd-common', refClassName]" :data-dnd-key="dndKey" :data-style-key="dndKey"
    style="width: 100%; height: 100%; min-height: 300px" v-show="refVisible">
    <v-ace-editor ref="aceEditor" v-model:value="scopedData[name]" theme="sqlserver" :print-margin="false" :options="{
      enableBasicAutocompletion: true,
      enableSnippets: true,
      enableLiveAutocompletion: true,
    }" style="
        height: 100%;
        min-height: 300px;
        width: 100%;
        font-size: 16px;
        overflow-y: hidden !important;
        background-color: var(--el-bg-color);
      "></v-ace-editor>
  </div>
</template>
