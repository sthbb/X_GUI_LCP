<script setup>
import {
  onMounted,
  onUnmounted,
  computed,
  ref,
  nextTick,
  watch,
  defineProps,
  defineEmits,
  defineExpose,
  toRaw,
  getCurrentInstance,
} from "vue";

import XHeadBar from "./XHeadBar.vue";
import XToolSideBar from "./XToolSideBar.vue";
import XWidgetTree from "./XWidgetTree.vue";
import XPropSettings from "./XPropSettings.vue";
import XRendererView from "./XRendererView.vue";
import XCodeMirror from "./XCodeMirror.vue";
import { DesignerContext } from "./hooks/index.js";

import { XRenderer, Utils } from "@lcp/xrenderer";
import { TreeUtils } from "./utils/TreeUtils.js";

import { useFrameLayout } from "./utils/useFrameLayout.js";
import { DomEvent } from "./utils/DomEvent.js";
import { NodeEleFinder } from "./utils/NodeEleFinder.js";
import { usePopper } from "./utils/usePopper.js";
import { useDraggingCursor } from "./utils/useDraggingCursor.js";
import { useNodeEleSelect } from "./utils/useNodeEleSelect.js";
import { useNodeEleModify } from "./utils/useNodeEleModify.js";
import { useNodeEleDragging } from "./utils/useNodeEleDragging.js";
import { useDraggingTool } from "./utils/useDraggingTool.js";
import { useRendererRefresh } from "./utils/useRendererRefresh.js";
import { SchemaUtils } from "./utils/SchemaUtils.js";
import { DRAGGING_MODE, DEFAULT_PAGE_SCHEMA } from "./utils/Constants.js";
import { useElementSize } from "./utils/useElementSize";

const { Identity } = Utils;

const props = defineProps({
  modelValue: {
    type: String,
    default: () => DEFAULT_PAGE_SCHEMA,
  },
});
//最大高度
const { height } = useElementSize(".x-tools");
const offsetHeight = 30;
const refMaxHeight = computed(() => height.value - offsetHeight);
const emits = defineEmits(["update:modelValue"]);

//动态适应布局
const { resizeLayout } = useFrameLayout();
//重绘大小
const handleCollapse = () => {
  resizeLayout();
};

//当前视点的dndKey
const viewPortDndKey = ref();
//数据结构准备
//根schema
const rootSchema = ref({});
//当根节点变动时同步若存在当前选择节点则同步当前选择节点
// watch(
//   rootSchema,
//   (newVal) => {
//     if (newVal && refCurrentSelectedSchema.value) {
//       SchemaUtils.syncCurrentSchema(refCurrentSelectedSchema.value, _finder);
//     }
//   },
//   {
//     //immediate: true,
//     deep: true,
//   }
// );

//所有的Id列表
const idList = ref([]);
//注入上下文
DesignerContext.createContext({
  idList,
  designerInstance: getCurrentInstance(),
});

//根代码
const rootCode = computed({
  set: (val) => {
    console.log(val, "setter");
    try {
      //清空数组
      idList.value = [];
      rootSchema.value = JSON.parse(val, (k, v) => {
        //自动附加dndKey
        if (v !== undefined && v !== null && typeof v === "object") {
          if (
            Object.keys(v).includes("ctype") &&
            !Object.keys(v).includes("dndKey")
          ) {
            v.dndKey = Identity.newDndKey();
          }

          //适配dialog更新
          if (v?.actionType === "dialog" && v.dialog && !v.dialog.ctype) {
            v.dialog.ctype = "c-dialog";
          }
          //提取id和ctype
          if (
            Object.keys(v).includes("id") &&
            Object.keys(v).includes("ctype")
          ) {
            //设置idList上下文
            idList.value.push({
              _id: v.id,
              _ctype: v.ctype,
            });
          }
        }
        return v;
      });
    } catch (err) {
      //转换失败
      //rootSchema.value = val;
    }
  },
  get: () => {
    console.log(rootSchema.value, "getter");
    try {
      return JSON.stringify(rootSchema.value, null, 2);
    } catch (err) {
      //转换失败
      //return rootSchema.value;
    }
  },
});

//属性设定
//set prop
watch(
  () => props.modelValue,
  (newVal, oldVal) => {
    if (newVal === oldVal) {
      return;
    }

    //默认值的处理
    if (newVal === undefined || newVal === null) {
      rootCode.value = SchemaUtils.CreatePageSchemaCode();
      return;
    }

    if (typeof newVal !== "string") {
      console.log(newVal, "传入的属性不是字符串类型");
      throw new Error("传入的属性不是字符串类型");
    }

    if (newVal.trim() === "") {
      rootCode.value = SchemaUtils.CreatePageSchemaCode();
      return;
    }

    rootCode.value = newVal;
  },
  {
    immediate: true,
    deep: true,
  }
);
//get prop
watch(
  () => rootCode.value,
  (newVal, oldVal) => {
    if (newVal === oldVal) {
      return;
    }

    //默认值的处理
    if (newVal === undefined || newVal === null || newVal?.trim() === "") {
      emits("update:modelValue", SchemaUtils.CreatePageSchemaCode());
      return;
    }

    emits("update:modelValue", newVal);
  },
  {
    immediate: true,
    deep: true,
  }
);

//设计器逻辑
//正在拖动的工具栏
const draggingTool = ref();
//json查找器
const _finder = new NodeEleFinder(rootSchema);

//当前选择的那个元素的信息
const refCurrentSelectedSchema = ref();
//当前选择元素变化时同步根元素
watch(
  refCurrentSelectedSchema,
  (newVal) => {
    if (newVal) {
      SchemaUtils.syncRootSchema(newVal, _finder);
    }
  },
  {
    immediate: true,
    deep: true,
  }
);
//当前选择元素的JSON
const refCurrentSelectedSchemaCode = computed({
  set: (val) => {
    if (
      refCurrentSelectedSchema.value === null ||
      refCurrentSelectedSchema.value === undefined
    ) {
      return;
    }
    try {
      const _sourceValue = JSON.parse(val);
      SchemaUtils.setSchema(
        refCurrentSelectedSchema.value,
        _sourceValue
        //_finder
      );
    } catch (err) {
      console.log(err, "JSON字符格式错误");
    }
  },
  get: () => {
    if (
      refCurrentSelectedSchema.value === null ||
      refCurrentSelectedSchema.value === undefined
    ) {
      return refCurrentSelectedSchema.value;
    }
    return JSON.stringify(refCurrentSelectedSchema.value, null, 2);
  },
});
const refCurrentSelectedSettings = ref();

//选中工具条
const popper = usePopper(".dnd-tooltip");
//拖拽跟随的游标
useDraggingCursor(".dnd-cursor", ".x-main", draggingTool);

//元素选择
const _selector = useNodeEleSelect(".dnd-selected", popper, _finder, {
  refCurrentSelectedSchema,
  refCurrentSelectedSettings,
});
//元素拖拽
const _nodeEleDragging = useNodeEleDragging(popper, _finder, { draggingTool });
//拖拽出界的hooks
const _draggingToolOperation = useDraggingTool(draggingTool, {
  _nodeEleDragging,
});
//元素修改
const _modifier = useNodeEleModify(_finder, _selector, {
  refCurrentSelectedSchema,
  refCurrentSelectedSettings,
  draggingTool,
  _draggingToolOperation,
});

//主要目的为刷新渲染器
const renderKey = useRendererRefresh(rootSchema, rootCode, {
  refCurrentSelectedSchema,
  _selector,
});

//组件点击时
const handleWidgetClick = function (_evt) {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  _evt.stopPropagation();
  //阻止默认事件
  _evt.preventDefault();
  //当前点击选择的元素
  const ele = this;
  console.log(ele, "ele");

  _selector.selectOneByEle(ele);
};

//areas配合鼠标移动的时候做背景颜色的区分
const handleAreaMouseenter = function (_evt) {
  if (!this.classList.contains("will-drop-area") && draggingTool.value) {
    this.classList.add("will-drop-area");
  }
};
const handleAreaMouseleave = function (_evt) {
  if (this.classList.contains("will-drop-area")) {
    this.classList.remove("will-drop-area");
  }
};

//dnd-common 配合鼠标拖拽事件
const handleAreaMouseup = function (_evt) {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  //阻止默认事件
  _evt.preventDefault();
  //当前有选择的元素
  if (!draggingTool.value) {
    return;
  }
  //当前放下的元素
  const area = this;
  console.log(area, "area");
  //结束移动元素的拖拽
  _nodeEleDragging.endMoveEleDraggingStyle();

  if (draggingTool.value?.mode === DRAGGING_MODE.MOVE) {
    //新增(area默认都是放置到最后)
    _modifier.moveEleDraggingToArea(area);
  } else {
    //移动(area默认都是放置到最后)
    _modifier.appendEleDraggingToArea(area);
  }

  //清空正在拖拽的工具
  _draggingToolOperation.clearDraggingTool();
};
//鼠标在中间滑动
const handleWidgetCommonMousemove = function (_evt) {
  //阻止冒泡
  _evt.stopImmediatePropagation();
  _evt.preventDefault();
  //当前有选择的元素
  if (!draggingTool.value) {
    return;
  }
  const _ele = this;
  //检测落点位置并高亮
  _nodeEleDragging.detectDropPositionHighlight(_ele, _evt);
};
//鼠标移出
const handleWidgetCommonMouseleave = function (_evt) {
  const _ele = this;
  _nodeEleDragging.clearDropPositionHighlight(_ele);
};

//注册WidgetDom的事件
const registWidgetDomEvents = () => {
  nextTick(()=>{
    const widgetList = window.document.querySelectorAll(`.dnd-widget`);
    for (const widget of widgetList) {
      //每次变化重新绑定事件监听
      DomEvent.setEventListener(widget, "click", handleWidgetClick, false);
    }
  })
};

//抬起排序
const handleWidgetCommonMouseup = function (_evt) {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  //阻止默认事件
  _evt.preventDefault();
  //当前有选择的元素
  if (!draggingTool.value) {
    return;
  }
  //当前放下的元素
  const _ele = this;
  console.log(_ele, "_ele");

  //当前方向
  const _direction = _nodeEleDragging.detectDropPositionHighlight(_ele, _evt);
  //结束移动元素的拖拽
  _nodeEleDragging.endMoveEleDraggingStyle();

  if (draggingTool.value?.mode === DRAGGING_MODE.MOVE) {
    //新增(area默认都是放置到最后)
    _modifier.moveEleDraggingBesideEle(_ele, _direction);
  } else {
    //移动(area默认都是放置到最后)
    _modifier.appendEleDraggingBesideEle(_ele, _direction);
  }

  //清空正在拖拽的工具
  _draggingToolOperation.clearDraggingTool();
};

//注册普通组件的事件
const registWidgetCommonDomEvents = () => {
  //针对普通组建的拖拽排序
  //widgetCommonList
  const widgetCommonList = window.document.querySelectorAll(`.dnd-common`);
  for (const widgetCommon of widgetCommonList) {
    DomEvent.setEventListener(
      widgetCommon,
      "mousemove",
      handleWidgetCommonMousemove,
      false
    );

    //抬起排序
    DomEvent.setEventListener(
      widgetCommon,
      "mouseup",
      handleWidgetCommonMouseup,
      false
    );

    DomEvent.setEventListener(
      widgetCommon,
      "mouseleave",
      handleWidgetCommonMouseleave,
      false
    );
  }
};

//注册区域组件的事件
const registWidgetAreasDomEvents = () => {
  //widgetAreas
  const widgetAreas = window.document.querySelectorAll(`.dnd-area`);
  for (const widgetArea of widgetAreas) {
    //每次变化重新绑定事件监听

    //响应移动元素
    DomEvent.setEventListener(widgetArea, "mouseup", handleAreaMouseup, false);

    //响应高亮显示
    DomEvent.setEventListener(
      widgetArea,
      "mouseenter",
      handleAreaMouseenter,
      false
    );
    DomEvent.setEventListener(
      widgetArea,
      "mouseleave",
      handleAreaMouseleave,
      false
    );
  }
};

//注册Dom事件
const registDomEvents = () => {
  //注册区域组件的事件
  registWidgetAreasDomEvents();

  //注册WidgetDom的事件
  registWidgetDomEvents();

  //注册普通组件的事件
  registWidgetCommonDomEvents();
};
watch(
  rootSchema,
  () => {
    nextTick(() => {
      //注册Dom事件
      registDomEvents();
    });
  },
  {
    immediate: true,
    deep: true,
  }
);

//正在拖拽
const handleToolItemMouseDown = (_tool) => {
  //设置正在拖拽的工具栏
  _draggingToolOperation.setDraggingTool(_tool);
};

const handleMoveMouseDownSelectedSchema = (_evt) => {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  //阻止默认事件
  _evt.preventDefault();
  //没选中任何元素直接返回
  draggingTool.value = {
    initSchema: refCurrentSelectedSchema.value,
    mode: DRAGGING_MODE.MOVE,
  };
  //开始移动元素的拖拽
  _nodeEleDragging.startMoveEleDraggingStyle();
};
const handleMoveForwardSelectedSchema = (_evt) => {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  //阻止默认事件
  _evt.preventDefault();
  //没选中任何元素直接返回
  if (!refCurrentSelectedSchema.value) {
    return;
  }
  const _dndKey = refCurrentSelectedSchema.value.dndKey;
  if (!_dndKey) {
    return;
  }
  _modifier.moveForwardByDndKey(_dndKey);
};
const handleMoveBackwardSelectedSchema = (_evt) => {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  //阻止默认事件
  _evt.preventDefault();
  //没选中任何元素直接返回
  if (!refCurrentSelectedSchema.value) {
    return;
  }
  const _dndKey = refCurrentSelectedSchema.value.dndKey;
  if (!_dndKey) {
    return;
  }
  _modifier.moveBackwardByDndKey(_dndKey);
};
const handleDeleteSelectedSchema = (_evt) => {
  //阻止事件冒泡
  _evt.stopImmediatePropagation();
  //阻止默认事件
  _evt.preventDefault();
  //没选中任何元素直接返回
  if (!refCurrentSelectedSchema.value) {
    return;
  }
  const _dndKey = refCurrentSelectedSchema.value.dndKey;
  if (!_dndKey) {
    return;
  }
  //根据_dndKey删除元素
  _modifier.deleteByDndKey(_dndKey);
};

//组件树变化时
const handleTreeWidgetSelectedChange = (_node) => {
  if (_node && _node.dndKey) {
    const topLevel = TreeUtils.findTopLevel(_node);
    if (topLevel && topLevel.dndKey !== viewPortDndKey.value) {
      viewPortDndKey.value = topLevel.dndKey;
    }
    if (_node.ctype === "c-dialog") {
      _selector.unSelectAll();
      viewPortDndKey.value = _node.dndKey;
      //此处修改renderKey是因为树状结构中有多个对话框的时候,需要更新渲染器
      renderKey.value = Identity.newRendererId();
    } else if (_node.ctype === "c-page") {
      _selector.unSelectAll();
      viewPortDndKey.value = _node.dndKey;
    }

    nextTick(() => {
      registDomEvents();
      _selector.selectOneByDndKey(_node.dndKey);
    });
    //_selector.selectOneByDndKey(_node.dndKey);
  } else {
    //未找到对应选择的组件
  }
};

//树的结构被拖拽改变后
const handleTreeSchemaChange = (_evt) => {
  console.log("拖拽导致树改变", _evt);
  const { dropType, draggingNode, dropNode } = _evt;
  switch (dropType) {
    case "pre":
      //移动到对应的节点前
      _modifier.movePre(draggingNode, dropNode);
      break;
    case "after":
      //移动到对应的节点后
      _modifier.moveAfter(draggingNode, dropNode);
      break;
    case "inner":
      //移动到对应的节点内
      _modifier.moveInner(draggingNode, dropNode);
      break;
    default:
      break;
  }
};

//设置导出函数
defineExpose({
  handleTreeWidgetSelectedChange,
});
</script>

<template>
  <div class="x-designer">
    <div class="x-header" style="display: none">
      <XHeadBar />
      <span>正在拖动:{{ draggingTool }}</span>
      <span>idList:{{ idList }}</span>
    </div>
    <div class="x-container">
      <div class="x-tool-sidebar-box">
        <XToolSideBar
          @toolitemmousedown="(_tool) => handleToolItemMouseDown(_tool)"
          @collapse="handleCollapse"
        >
          <template #second>
            <XWidgetTree
              :rootSchema="rootSchema"
              :currentSchema="refCurrentSelectedSchema"
              @currentWidgetSelectedChange="handleTreeWidgetSelectedChange"
              @treeSchemaChange="handleTreeSchemaChange"
            />
          </template>
          <template #third>
            <XCodeMirror v-model="rootCode" :height="refMaxHeight" />
          </template>
        </XToolSideBar>
      </div>
      <div
        class="x-main"
        :style="{ cursor: draggingTool ? 'move' : 'default' }"
      >
        <!-- <div class="x-title">页面</div> -->
        <div class="x-draw">
          <XRendererView
            :renderKey="renderKey"
            :rootSchema="rootSchema"
            :viewPortDndKey="viewPortDndKey"
          />
          <div class="floating-ui-ele">
            <div class="dnd-cursor">游标</div>
            <div
              :class="{
                'dnd-tooltip':
                  refCurrentSelectedSchema?.ctype !== 'c-page' ?? false,
                'reset-popper': !refCurrentSelectedSchema,
              }"
            >
              <div v-if="refCurrentSelectedSchema">
                <!-- <div v-if="refCurrentSelectedSchema.ctype === 'c-page'">
                  <span>页面</span>
                </div> -->
                <div v-if="refCurrentSelectedSchema.ctype === 'c-dialog'">
                  <span>对话框</span>
                </div>
                <div v-else-if="refCurrentSelectedSchema.ctype !== 'c-page'">
                  <span @mousedown="handleMoveMouseDownSelectedSchema"
                    >移动</span
                  >
                  <span>|</span>
                  <span @click="handleMoveForwardSelectedSchema">前移</span>
                  <span>|</span>
                  <span @click="handleMoveBackwardSelectedSchema">后移</span>
                  <span>|</span>
                  <span @click="handleDeleteSelectedSchema">删除</span>
                </div>
              </div>
              <div v-else>
                <span> 未选中任何元素 </span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="x-props">
        <XPropSettings
          :key="`props_settings_${refCurrentSelectedSchema?.dndKey}_${refCurrentSelectedSchema?.ctype}`"
          v-model:rootCode="rootCode"
          v-model:rootSchema="rootSchema"
          v-model:currentCode="refCurrentSelectedSchemaCode"
          v-model:currentSchema="refCurrentSelectedSchema"
        />
      </div>
    </div>
  </div>
</template>
<style lang="scss">
// //解决F12设计器会溢出的问题
// #app {
//   display: table;
// }
//拖拽逻辑样式
$borderBox: border-box !default;
$borderStyle: dotted !default;
$borderWidth: 1px !default;
$borderColor: 1px !default;
.x-main {
  //工具栏
  .dnd-tooltip {
    width: max-content;
    position: fixed;
    top: 0;
    left: 0;
    background: #205dd9;
    color: white;
    font-weight: bold;
    padding: 2px;
    border-radius: 4px;
    font-size: 12px;
    //display: none;
  }
  .reset-popper {
    display: none;
    left: 0px;
    right: 0px;
  }
  //所有组件
  .dnd-widget {
    box-sizing: $borderBox;
    // border-style: $borderStyle;
    // border-width: $borderWidth;
    // border-color: $borderColor;

    // min-height: 25px;
    // margin: 10px;
    // padding: 10px;
    //user-select: none;
  }
  //普通组件
  .dnd-common {
    select,
    input,
    button,
    .el-form-item__content * {
      user-select: none;
      pointer-events: none;
    }
  }
  .dnd-area {
    // box-sizing: border-box;
    // border-style: dotted;
    // border-width: 1px;
    // border-color: transparent;

    // min-height: 25px;
    // display: block !important;
    // margin: 10px;
    box-sizing: border-box;
    // padding: 10px;
    border: 1px solid transparent;
  }
  .dnd-widget:hover {
    border-color: blue;
  }
  .dnd-area:hover {
    //background-color: lightblue;
    border: 1px solid red;
  }
  .dnd-selected,
  .dnd-selected:hover {
    border-style: solid;
    border-color: blue;
    border-width: 1px;
  }

  //第一种区域内放下
  .will-drop-area {
    background-color: rgba($color: #8bc4fe, $alpha: 0.1);
  }

  //第二种组件放下
  .will-drop-sibling {
    border-style: solid !important;
    border-width: 1px !important;
    border-color: blue !important;
  }
  .will-drop-sibling-top {
    @extend .will-drop-sibling;
    border-top-color: red !important;
  }
  .will-drop-sibling-left {
    @extend .will-drop-sibling;
    border-left-color: red !important;
  }
  .will-drop-sibling-bottom {
    @extend .will-drop-sibling;
    border-bottom-color: red !important;
  }
  .will-drop-sibling-right {
    @extend .will-drop-sibling;
    border-right-color: red !important;
  }

  //组件移动时
  .source-dragging-ele {
    //opacity: 0.2;
    opacity: 0.3;
    user-select: none;
    pointer-events: none;
    //background-color: #333333;
    border-style: dashed !important;
    border-color: black !important;
    border-width: 1px !important;
  }
  .source-tooltip-ele {
    opacity: 0.3;
  }

  //拖拽跟随的游标
  .dnd-cursor {
    position: fixed;
    top: 0px;
    left: 0px;
    border-style: solid;
    border-width: 1px;
    border-color: red;
    z-index: 99999;
    cursor: move;
    pointer-events: none;
    user-select: none;
    display: none;
  }
  // 设计器渲染模块没有元素时候显示占位符
  .dnd-area .el-form-item .c-panal-body {
    &:empty {
      margin: 10px 0;
    }
  }
  .dnd-area{
    .c-collapse:not(:last-child){
      border-bottom:1px solid blue;
    }
    .c-collapse-content {
      &:empty {
        margin: 10px 0 0;
      }
    }
    .out .c-collapse-content {
      &:empty {
        margin: 0;
        min-height: 0;
      }
    }
  }
  .el-form {
    > .dnd-area {
      display: block;
      overflow-x: auto;
    }
    .dnd-area + .dnd-area:empty {
      margin-top: 10px;
    }
  }
  .dnd-area,
  .dnd-area > *:empty,
  .dnd-area > * > *:empty {
    &:empty {
      background-color: rgba(10, 19, 37, 0.05);
      min-height: 30px;
      display: block;
      min-width: 300px;
    }
  }
  .dnd-area.c-page-toolbar,
  .dnd-area.c-page-body {
    &:empty {
      background-color: #fff;
    }
    // min-height: 100%;
    // margin-top: 0 !important;
  }
}
.c-dialog.design-dialog{
  margin: 10vh auto !important;
  height:calc(100% - 20vh);
  display: flex;
  flex-direction: column;
  .c-dialog-body{
    flex:1;
  }
}
</style>
<style lang="scss" scoped>
//页面整体框架样式
@import "../styles/frame.scss";
</style>
