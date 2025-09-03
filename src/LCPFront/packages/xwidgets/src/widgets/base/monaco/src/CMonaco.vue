<script setup>
import { ref, defineProps, computed, onMounted, onUnmounted, watch } from "vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import * as monaco from "monaco-editor";

// 异步加载worker的代码已经放到壳里面去了
// import editorWorker from 'monaco-editor/esm/vs/editor/editor.worker?worker'
// import jsonWorker from 'monaco-editor/esm/vs/language/json/json.worker?worker'
// import cssWorker from 'monaco-editor/esm/vs/language/css/css.worker?worker'
// import htmlWorker from 'monaco-editor/esm/vs/language/html/html.worker?worker'
// import tsWorker from 'monaco-editor/esm/vs/language/typescript/ts.worker?worker'
// window.MonacoEnvironment = {
//   getWorker(_, label) {
//     if (label === "json") {
//       return new JsonWorker();
//     }
//     if (label === "css" || label === "scss" || label === "less") {
//       return new CssWorker();
//     }
//     if (label === "html" || label === "handlebars" || label === "razor") {
//       return new HtmlWorker();
//     }
//     if (label === "typescript" || label === "javascript") {
//       return new TsWorker();
//     }
//     return new EditorWorker();
//   },
// };
// monaco.languages.typescript.typescriptDefaults.setEagerModelSync(true);

const props = defineProps(Definition.propsDefinition);
const readOnly = computed(() => props.readOnly);
const wordWrap = computed(() => props.wordWrap);
const isFormat = computed(() => props.isFormat);
const isCompare = computed(() => props.isCompare);
const refOldName = ref(props.oldName);
const editorContainer = ref(null);
const refIsFormItem = ref(props.isFormItem);
//注册组件
const {
  dndKey,
  t, //翻译方法
  scopedData,
  refName,
  refLabel,
  refVisible,
  methods,
  refLabelWidth,
  refClassName,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

let editor = null;

// 缩放
const resize = () => {
  editor.layout && editor.layout();
};

//设置值
const setValue = (value = "") => {
  //记录光标位置
  const position = editor.getPosition();

  editor && editor.setValue && editor.setValue(value);
  //非只读模式下且需要格式化时候,进行格式化
  !readOnly.value &&
    isFormat.value &&
    editor.getAction("editor.action.formatDocument").run();
  //移动光标到那个位置
  editor.setPosition(position);
};

//对比
const compareModels = (oldValue = scopedData.value[refOldName.value], newValue = scopedData.value[refName.value]) => {
  const originalModel = monaco.editor.createModel(
    oldValue,
    props.language
  );
  const modifiedModel = monaco.editor.createModel(
    newValue,
    props.language
  );
  editor &&
    editor.setModel({
      original: originalModel,
      modified: modifiedModel,
    });
};

watch(
  [
    () => scopedData.value[refOldName.value],
    () => scopedData.value[refName.value],
  ],
  (
    [newOriginalValue, newModifiedValue]
  ) => {
    isCompare.value ? compareModels(newOriginalValue, newModifiedValue) : setValue(newModifiedValue);
  }
);

//初始化编辑器
const initEditor = () => {
  editor = monaco.editor.create(editorContainer.value, {
    language: props.language,
    value: scopedData.value[refName.value] || "",
    theme: props.theme,
    readOnly: readOnly.value,
    wordWrap: wordWrap.value,
    automaticLayout: true,
  });
  let model = null;
  model = editor.getModel();
  // 监听值改变
  model.onDidChangeContent((e) => {
    scopedData.value[refName.value] = editor.getValue();
  });
};

//初始化对比编辑器
const initDiffEditor = () => {
  editor = monaco.editor.createDiffEditor(editorContainer.value, {
    language: props.language,
    theme: props.theme,
    readOnly: true,
  });
  compareModels();
};

onMounted(() => {
  isCompare.value ? initDiffEditor() : initEditor();
  window.addEventListener("resize", resize);
});

onUnmounted(() => {
  editor && editor.dispose();
  editor = null;
  window.removeEventListener("resize", resize);
});
defineExpose({
  ...methods,
  setValue
})
</script>

<template>
  <el-form-item v-if="refIsFormItem" :prop="refName" :label="t(refLabel)" :labelWidth="refLabelWidth"
    :class="['dnd-widget', 'dnd-common', refClassName, { 'm-b-0': !refIsFormItem }]" :data-dnd-key="dndKey"
    :data-style-key="dndKey" v-show="refVisible">
    <div ref="editorContainer" style="width: 100%; height: 100%; min-height: 300px"></div>
  </el-form-item>
  <div v-else :class="['dnd-widget', 'dnd-common', refClassName]" :data-dnd-key="dndKey" :data-style-key="dndKey"
    style="width: 100%; height: 100%; min-height: 300px" v-show="refVisible">
    <div ref="editorContainer" style="width: 100%; height: 100%; min-height: 300px"></div>
  </div>
</template>
