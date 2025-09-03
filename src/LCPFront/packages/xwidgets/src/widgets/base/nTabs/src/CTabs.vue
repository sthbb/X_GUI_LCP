<script setup>
/**
 * 1、不支持 mountOnEnter、mountOnExit
 * 2、不支持 tabs[x] reload  unmountOnExit
 * 3、目前tab的相关事件均未向外暴露,后期可以补充
 * 4、tabs功能项可参考amis的tabs
 */
import { computed, nextTick, ref, watch, toRef, getCurrentInstance, defineExpose } from "vue";
import { XSchemaNode, Hooks, Utils, Common } from "@lcp/xrenderer";

import { Definition } from "../../nTabs/Definition.js";
import { WidgetRegister } from "@/registers";
import CContainer from "@/widgets/base/container";

const { Api, I18n, ScopedData, XEvtContext } = Hooks;
const { Identity } = Utils;
const { getStyle, swapArr, getSourceData } = Common;

const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  dndProp,
  refClassName,
  refVisible,
  events: { tabclick: tabClickHandler },
} = WidgetRegister.registCommon(Definition, props);

const { t } = I18n.useTranslate();
const emit = defineEmits();
let initSource;
// if (props.arr && props.arr.length > 0) {
//   // 初始化获取不需要走接口的数据
//   initSource = props.arr.map((v) => {
//     return {
//       ...v,
//       ...getSourceData(props.tabs.length > 0 ? props.tabs[0] : {}, v),
//     };
//   });
// }
let initTabs = ref(
  props.dataSource && Object.keys(props.dataSource).length > 0 ? [] : props.tabs
);
//获取数据域
const scopedData = ScopedData.useScopedData();
//数据源
const refDataSource = ref(props.dataSource);
//配置数据源
let { data = [] } =
  (refDataSource.value && Object.keys(refDataSource.value).length > 0 &&
    Api.useApi(refDataSource, scopedData, {refVisible})) ||
  {};
// 接听数据变化  获取到接口返回的数据后 需要根据tabs中配置来显示title和tab
watch(data, (newVal) => {
  initTabs.value =
    newVal && newVal.length > 0
      ? newVal.map((v) => {
          return {
            ...v,
            ...getSourceData(props.tabs.length > 0 ? props.tabs[0] : {}, v),
          };
        })
      : [];
});
let initActiveKey = ref(null);
let tabContent = ref(null);
const getInitActiveKey = () => {
  const value = props.activeKey || props.defaultKey;
  const findIndex = (props.tabs || []).findIndex((v, i) =>
    v.hash ? v.hash === value : i === value
  );
  initActiveKey.value = findIndex > -1 ? findIndex : 0;
};
getInitActiveKey();
const outTabs = computed(() => {
  return initTabs.value.slice(
    0,
    props.collapseOnExceed || initTabs.value.length
  );
});
//  切换tab
const tabsClick = (index=initActiveKey.value, inside = false) => {
  if (
    initTabs.value[index].disabled ||
    props.disabled ||
    (!inside && props.collapseOnExceed && index === outTabs.value.length - 1)
  ) {
    return;
  }
  initActiveKey.value = index;
  // emit('change',initActiveKey.value)
  /**
   * 这块可具体填写点击切换tab时候  需要执行的方法
   * 1、定义执行器
   * 2、找到对应的执行方法
   * 3、当前页面中需要有执行器要执行的方法 比如 打开dialog tabs页面需要定义dialog页面  以及暴露相应的方法
   */
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    data: {activeKey:initActiveKey.value}
  });
  tabClickHandler.value.handle(evt);
};
props.isInitData && tabsClick();
let isOpen = ref(false);
// 根据是否点击展开图标来展示展开与收缩的图标
const handleVisible = (visible) => {
  isOpen.value = visible;
};
// tab双击编辑操作
const inputRefs = {};
const tabsDbClick = (index, isEdit = true) => {
  if (props.editable && !initTabs.value[index].disabled && !props.disabled) {
    initTabs.value[index].editable = isEdit;
    nextTick(() => {
      inputRefs[index]?.select();
    });
  }
};
//新增tab
const addTab = () => {
  initTabs.value.push({
    title: `Tab-${initTabs.value.length + 1}`,
    body: [],
    dndKey: Identity.newDndKey(),
  });
};
//关闭tab
const closeTab = (index, isCollapse = false) => {
  if (initTabs.value[index].disabled || props.disabled) {
    return;
  }
  initTabs.value.splice(
    isCollapse ? index + props.collapseOnExceed - 1 : index,
    1
  );
};
let startIndex;
const dragstart = (event) => {
  startIndex = event.currentTarget.id.split("-")[1];
};
const dragover = (event) => {
  event.preventDefault();
};
const dragenter = (event) => {
  const endIndex = event.currentTarget.id.split("-")[1];
  if (startIndex === endIndex) {
    return;
  }
  initTabs.value = swapArr(initTabs.value, endIndex, startIndex);
  startIndex = endIndex;
};
//导出所有暴露的函数
defineExpose({
  //主动触发click事件
  reloadTabs() {
    tabsClick();
  },
});
</script>
<template>
  <div
    :style="getStyle(style)"
    :class="[
      'c-tabs',
      'dnd-widget',
      'dnd-container',
      tabsClassName,
      refClassName,
      `c-tabs-${tabsMode}`,
      { 'sidebar-right': tabsMode === 'sidebar' && sidePosition === 'right','c-tabs-flex':isFlex },
    ]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      class="c-tabs-title-box"
      :style="{ position: outTabs.length === 0 ? 'static' : 'relative' }"
      v-if="!hideHeader"
    >
      <ul class="c-tabs-title">
        <li
          v-for="(tab, index) in outTabs"
          :key="tab.hash"
          :id="'tab-' + index"
          :class="[
            'c-tabs-title-item',
            {
              'is-active':
                initActiveKey === index ||
                (index === outTabs.length - 1 && initActiveKey >= index),
              'is-disabled': tab.disabled || disabled,
            },
            tab.className,
          ]"
          @click="(event) => tabsClick(index)"
          @dblclick="tabsDbClick(index)"
          :disabled="tab.disabled"
          :draggable="draggable"
          @dragstart="dragstart"
          @dragover="dragover"
          @dragenter="dragenter"
        >
          <!-- 折叠 展示更多 -->
          <el-dropdown
            v-if="
              collapseOnExceed &&
              collapseOnExceed < initTabs.length &&
              index === outTabs.length - 1
            "
            class="dropdown-box"
            @visible-change="handleVisible"
            trigger="click"
            popper-class="c-tabs-popper"
          >
            <span>
              {{ collapseBtnLabel ? t(collapseBtnLabel) : t("see_more") }}
              <el-icon>
                <component :is="isOpen ? 'arrow-up' : 'arrow-down'" />
              </el-icon>
            </span>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item
                  v-for="(item, index) in initTabs.slice(
                    collapseOnExceed - 1,
                    initTabs.length
                  )"
                  :key="item.id"
                  :class="[
                    'c-tabs-title-item',
                    item.className,
                    {
                      'is-active':
                        initActiveKey === index + (collapseOnExceed - 1),
                      'is-disabled': item.disabled || disabled,
                    },
                  ]"
                  @click.stop="
                    (event) =>
                      tabsClick(index + collapseOnExceed - 1, true)
                  "
                >
                  <el-tooltip
                    :content="t(item.title)"
                    :popper-class="[showTip && showTipClassName]"
                    :disabled="!showTip"
                  >
                    <div class="title-box">
                      <el-icon
                        v-if="item.icon"
                        :class="{ 'is-right': item.iconPosition === 'right' }"
                      >
                        <component :is="item.icon" />
                      </el-icon>
                      <a href="javascript:void(0);">{{ t(item.title) }}</a>
                      <el-icon
                        class="icon-close"
                        v-if="tab.closable ?? closable"
                        @click.stop="closeTab(index, true)"
                        ><Close
                      /></el-icon>
                    </div>
                  </el-tooltip>
                </el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
          <template v-else>
            <template v-if="tab.editable">
              <el-input
                :ref="
                  (el) => {
                    inputRefs[index] = el;
                  }
                "
                v-model="tab.title"
                class="tabs-input"
                @blur="tabsDbClick(index, false)"
                @keydown.enter="tabsDbClick(index, false)"
              />
            </template>
            <template v-else>
              <el-tooltip
                :content="t(tab.title)"
                :popper-class="[showTip && showTipClassName]"
                :disabled="!showTip"
              >
                <div class="title-box">
                  <el-icon
                    v-if="tab.icon"
                    :class="{ 'is-right': tab.iconPosition === 'right' }"
                  >
                    <component :is="tab.icon" />
                  </el-icon>
                  <a href="javascript:void(0)">{{ t(tab.title) }}</a>
                  <el-icon
                    class="icon-close"
                    v-if="tab.closable ?? closable"
                    @click.stop="closeTab(index)"
                    ><Close
                  /></el-icon>
                </div>
              </el-tooltip>
            </template>
          </template>
        </li>
        <div
          v-if="isToolbar > 0"
          :class="[
            'toorbar-box',
            'dnd-area',
            toolbarClassName,
            { 'm-l-0': outTabs.length === 0 },
          ]"
          :data-dnd-prop="dndProp('toolbar')"
        >
          <div
            v-for="toolbarItem in toolbar"
            :key="toolbarItem.id"
            :class="[toolbarItem.className]"
          >
            <XSchemaNode :config="toolbarItem" />
          </div>
        </div>
        <div v-if="addable">
          <el-button type="primary" text icon="Plus" @click="addTab">{{
            t(addBtnText) || t("btn_enum_insert")
          }}</el-button>
        </div>
        <slot name="description" />
        <slot name="toolbar" />
        <slot name="childToolbar" />
      </ul>
    </div>
    <div :class="['c-tabs-content', contentClassName]">
      <template :key="contentIndex" v-for="(item, contentIndex) in initTabs">
        <div class="c-tabs-content-body" v-show="initActiveKey == contentIndex">
          <CContainer
            :body="item.body"
            :newDndKey="item.dndKey || Identity.newDndKey() + contentIndex"
          />
        </div>
      </template>
    </div>
  </div>
</template>
