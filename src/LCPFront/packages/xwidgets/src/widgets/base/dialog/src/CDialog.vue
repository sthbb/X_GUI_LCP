<script setup>
import {
  defineProps,
  defineExpose,
  defineEmits,
  onUnmounted,
  toRef,
  ref,
  watch,
  onMounted,
} from "vue";
import { XSchemaNode, Hooks } from "@lcp/xrenderer";

import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { XConfigProvider } from "@/providers";
import { isNumber } from "lodash-es";

const { XEvtContext, WidgetDialog, WidgetRenderMode } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t,
  route,
  renderMode,
  dndKey,
  dndProp,
  instance,
  scopedData,
  methods,
  Expr: { evaluateScopedData },
  events: { close: closeHandler },
} = WidgetRegister.registCommon(Definition, props);

//打开状态
const opened = ref(false);

//是否全屏
const refFullscreen = toRef(props, "fullscreen");
//是否在 Dialog 出现时将 body 滚动锁定
const refLockScroll = toRef(props, "lockScroll");
//宽度
const refWidth = toRef(props, "width");
//
const refTitle = ref(null);
//标题
onMounted(() => {
  refTitle.value = evaluateScopedData(props.title);
});

//事件
const emits = defineEmits(["opened", "closed"]);
// 关闭弹框时候,支持其他操作事件
const closeDialog = async ()=>{
  const evt = XEvtContext.useEvtContext({
    event: null,
    data: {},
  });
  const result = await closeHandler.value.handle(evt);
  if(result !== false){
    opened.value = false;
  }
}
defineExpose({
  //打开窗口
  open(_scopedData) {
    //此处可以做数据域的传递处理
    opened.value = true;
  },
  //关闭窗口
  async close() {
    closeDialog()
  },
});

//卸载方法
onUnmounted(() => {
  // console.log("onUnmounted");
  // //触发事件
  // const evt = XEvtContext.useEvtContext({
  //   event: null,
  //   data: {},
  // });
  // closeHandler.value.handle(evt);
});

//Provide Dialog
WidgetDialog.provideDialog(instance);

//watch,关闭窗口
watch(
  () => {
    return {
      fullPath: route?.fullPath,
      params: route?.params,
      query: route?.query,
    };
  },
  () => {
    console.log("路由变化,应当关闭窗口!");
    opened.value = false;
  },
  {
    deep: true,
  }
);
</script>
<template>
  <div
    v-if="renderMode === WidgetRenderMode.mode.design"
    class="c-dialog design-dialog dnd-widget dnd-container el-dialog"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :style="{
      width: /(\d+)$/g.test(refWidth) ? refWidth + 'px' : refWidth,
    }"
  >
    <header class="el-dialog__header">
      <span role="heading" aria-level="2" class="el-dialog__title">
        {{ t(refTitle) }}
      </span>
    </header>
    <div
      class="c-dialog-body dnd-area el-dialog__body"
      :data-dnd-prop="dndProp('body')"
    >
      <XSchemaNode :config="props.body" />
    </div>
  </div>
  <XConfigProvider v-else-if="opened">
    <el-dialog
      v-model="opened"
      :title="t(refTitle)"
      :lock-scroll="refLockScroll"
      :fullscreen="refFullscreen"
      :width="refWidth"
      destroy-on-close
      append-to-body
      :draggable="props.draggable"
      :close-on-click-modal="props.modalCanClick"
      align-center
      @opened="(evt) => emits('opened', evt)"
      @closed="(evt) => emits('closed', evt)"
      @close="closeDialog"
    >
      <template #default>
        <XSchemaNode :config="props.body" />
      </template>

      <template #footer>
        <span class="dialog-footer"> </span>
      </template>
    </el-dialog>
  </XConfigProvider>
</template>
