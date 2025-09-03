<script setup>
/**
 * 1 功能是collaspe 折叠盒子子项
 * 2 支持的参数是 disabled禁用 key 标识  header标题  body 内容   showArrow 是否展示图标
 * 3 支持自定义class style
 * 4 容折叠盒子子项的header body，可以定义其他的元素类型
 */
import { computed, defineProps, ref } from "vue";
import { XSchemaNode, Common, Hooks } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";

const { getStyle } = Common;

const props = defineProps(Definition.propsDefinition);
const { WidgetRenderMode } = Hooks;
const { dndKey, dndProp, t, refClassName ,refVisible , renderMode} =
  WidgetRegister.registCommon(Definition, props);
const currentDom = ref({});
const hasActiveKey = Array.isArray(props.activeKey) ? props.activeKey.length > 0 : props.activeKey
const open = (e) => {
  if (props.disabled || renderMode.value === WidgetRenderMode.mode.design) {
    return;
  }
  const currentTarget = e.currentTarget;
  if (props.accordion) {
    // 手风琴效果
    const allDoms = [...currentTarget.parentNode.parentNode.children];
    allDoms.forEach((dom) => {
      if (dom.getAttribute("data-key") !== props.dataKey) {
        dom.classList.remove("is-active");
        const childDom = [...dom.children][1];
        childDom.classList.add("collapsed");
      }
    });
  }
  currentDom.value.classList.toggle("is-active");
  const isExpand = [...currentDom.value.classList].includes("is-active");
  const contentDom = [...currentDom.value.children][1];
  isExpand
    ? contentDom.classList.remove("collapsed")
    : contentDom.classList.add("collapsed");
  // const rootParentDom = getHeight(currentTarget);
  // if(rootParentDom){
  //   rootParentDom.style.maxHeight = rootParentDom.scrollHeight + "px";
  // }
};


// const getHeight = (dom = null) => {
//   const parentNode = dom?.parentNode?.parentNode;
//   if(!parentNode || parentNode?.classList?.length === 0){
//     return
//   }
//   const isRootDom = parentNode.getAttribute("ctype") === "c-collapse-group";
//   return isRootDom
//     ? [...dom.classList].includes("c-collapse-header")
//       ? dom.nextElementSibling
//       : dom
//     : getHeight(parentNode?.parentNode);
// };
</script>

<template>
  <div
    :class="[
      'c-collapse',
      'dnd-widget',
      'dnd-container',
      'dnd-area',
      className,
      refClassName,
      hasActiveKey ? (!props.activeKey.includes(props.dataKey) ? '' : 'is-active') : 'is-active',
      disabled ? 'c-collapse--disabled' : ''
    ]"
    :style="getStyle(style)"
    ref="currentDom"
    :data-key="dataKey"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :data-dnd-prop="dndProp('body')"
    v-show="refVisible"
  >
    <div
      class="c-collapse-header"
      @click="
        (e) => {
          open(e);
        }
      "
    >
      <div
        :class="['c-collapse-icon-box',expandIconPosition === 'right' ? 'float-right' : 'float-left']"
        v-if="showArrow"
      >
        <el-icon
          class="c-collapse-icon"
          v-if="
            !props.expandIcon ||
            Object.prototype.toString.call(props.expandIcon) ===
              '[object String]'
          "
        >
          <component :is="props.expandIcon || 'ArrowDown'" />
        </el-icon>
        <div
          v-else
          :class="[props.expandIcon?.class]"
          :style="getStyle(props.expandIcon?.style)"
        >
          <XSchemaNode :config="props.expandIcon?.body" />
        </div>
      </div>
      <XSchemaNode :config="header" />
    </div>
    <div
      :class="[
        dataKey,
        'c-collapse-content-wrapper',
        hasActiveKey ? !props.activeKey.includes(props.dataKey) ? 'collapsed' : '' : ''
      ]"
    >
      <div class="c-collapse-content">
        <XSchemaNode :config="body" />
      </div>
    </div>
  </div>
</template>
