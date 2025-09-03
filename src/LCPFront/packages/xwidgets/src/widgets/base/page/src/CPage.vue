<script setup>
import {
  defineProps,
  defineExpose,
  watch,
  ref,
  inject,
  onActivated,
  computed,
  toRef,
  onMounted,
} from "vue";
import { XSchemaNode, Hooks, Utils } from "@lcp/xrenderer";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { XEvtContext, XActionInterceptor } = Hooks;
const { mergeScopedData, cloneDeep } = Utils;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  dndProp,
  methods,
  scopedData,
  refClassName,
  route,
  events: { refresh: refreshHandler, loaded: loadedHandler },
} = WidgetRegister.registCommon(Definition, props);
//page中还需要添加一个definitions属性

//是否重新加载
const refLoading = ref(false);
//当前激活的id
// const activedId = inject("activedId", () => undefined, true);
//注入全局路由参数,以便在模板中使用
//观察某个特定属性否则会使线上环境直接崩溃
console.log(route, "route");
if (route) {
  watch(
    () => route.query,
    (newVal) => {
      scopedData.value = mergeScopedData(scopedData.value, { query: newVal });
    },
    {
      immediate: true,
      deep: true,
    }
  );
}

//有页面激活变化的时候判断要不要重新加载
//首次无需,第二次判断是否需要重新加载
// watch(
//   activedId,
//   (newVal) => {
//     window.setTimeout(() => {
//       if (newVal === route.name && route.query["forceRefresh"] === "true") {
//         console.log("强制刷新页面");
//         refLoading.value = true;
//         window.setTimeout(() => {
//           refLoading.value = false;
//           //重定向
//         });
//       }
//     });
//   },
//   {
//     immediate: false,
//     deep: true,
//   }
// );

onMounted(() => {
  //触发事件
  const evt = XEvtContext.useEvtContext({
    event: null,
    data: {},
  });
  loadedHandler.value.handle(evt);
});
onActivated(() => {
  //触发事件
  const evt = XEvtContext.useEvtContext({
    event: null,
    data: {},
  });
  refreshHandler?.value.handle(evt);
});

if (route) {
  onMounted(() => {
    if (route.query["forceRefresh"] === "true") {
      console.log("强制刷新页面");
      refLoading.value = true;
      window.setTimeout(() => {
        refLoading.value = false;
        //重定向
        //重新reload Api
        //触发事件
        const evt = XEvtContext.useEvtContext({
          event: null,
          data: {},
        });
        loadedHandler.value.handle(evt);
      });
    }
  });

  onActivated(() => {
    if (route.query["forceRefresh"] === "true") {
      console.log("强制刷新页面");
      // refLoading.value = true;
      // window.setTimeout(() => {
      // refLoading.value = false;
      //重定向
      //重新reload Api
      //触发事件
      const evt = XEvtContext.useEvtContext({
        event: null,
        data: {},
      });
      refreshHandler.value.handle(evt);
      // });
    }
  });
}

//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
  //重新加载,未实现
  reload() {},
  //调用页面方法
  loaded() {
    const evt = XEvtContext.useEvtContext({
      event: null,
      data: {},
    });
    loadedHandler.value.handle(evt);
  },
});
</script>

<template>
  <div
    :class="['c-page', 'dnd-widget', 'dnd-container', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-if="!refLoading"
  >
    <!-- 标题栏 -->
    <div v-if="props.title" class="c-page-title">
      <XSchemaNode :config="props.title" />
    </div>
    <!-- 工具栏 -->
    <div
      v-if="props.toolbar"
      class="c-page-toolbar dnd-area"
      :data-dnd-prop="dndProp('toolbar')"
    >
      <template v-if="Array.isArray(props.toolbar)">
        <XSchemaNode
          :config="child"
          v-for="child in props.toolbar"
          :key="child.id"
        />
      </template>
      <XSchemaNode :config="props.toolbar" v-else />
    </div>
    <!-- 分隔符 -->
    <!-- <div v-if="props.toolbar">
      <el-divider />
    </div> -->
    <!-- 页面体 -->
    <div
      :class="['c-page-body', 'dnd-area', { 'display-flex': props.isFlex }]"
      :data-dnd-prop="dndProp('body')"
    >
      <XSchemaNode :config="props.body" />
    </div>
  </div>
</template>
