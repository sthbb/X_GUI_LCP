<script setup>
import { defineProps, defineExpose, ref, onMounted } from "vue";
import { Hooks } from "@lcp/xrenderer";

import { ButtonRegister } from "@/registers";
import { Definition } from "../Definition.js";

import CConfirm from "@/widgets/base/__confirm";

const { XEvtContext, XActionInterceptor, WidgetAction } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t,
  instance,
  scopedData,
  router,
  refNamespace,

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
  //events: { click: clickHandler },
} = ButtonRegister.registButton(Definition, props);
//actionHandler
//执行action所用的点击事件
const actionHandler = WidgetAction.useActionHandler(props, {
  refSelfNamespace: refNamespace,
  scopedData,
  instance: instance,
  router: router,
});

//点击事件
const handleClick = (_event) => {
  //点击按钮前默认清除验证
  //可以进一步扩展清除验证功能同reload、close
  methods?.clearParentFormValidate?.();
  // CConfirm.useConfirm(refConfirm, scopedData, () => {
  //   //useEvtContext
  //   const evt = XEvtContext.useEvtContext({
  //     event: _event,
  //     data: {},
  //   });
  //   //执行后返回的结果
  //   const result = actionHandler.value.handle(evt);
  //   //做一些点击的后续处理,action执行完毕后的一些特殊属性动作
  //   console.log(result, "result...");
  //   //XActionInterceptor._executeAfterActionHandle(result, evt, props, instance);
  // });

  //useEvtContext
  const evt = XEvtContext.useEvtContext({
    event: _event,
    data: {},
  });
  //执行后返回的结果
  const result = actionHandler.value.handle(evt);
  //做一些点击的后续处理,action执行完毕后的一些特殊属性动作
  console.log(result, "result...");
};

//导出所有暴露的函数
defineExpose({
  ...methods, //通用函数导出
  /**
   * 主动触发click事件
   */
  doClick() {
    handleClick(null);
  },
});
</script>
<template>
  <span
    class="c-action dnd-widget dnd-common"
    :data-dnd-key="dndKey"
    v-show="refVisible"
  >
    <el-tooltip
      v-if="refTitle"
      :content="t(refTitle)"
      :placement="refPlacement"
      :trriger="refTrigger"
      :effect="refEffect"
    >
      <el-button
        v-if="(refIcon ?? '').startsWith('fa-')"
        @click.stop="handleClick"
        :class="refClassName"
        :data-style-key="dndKey"
        :text="refText"
        :type="refType"
        :plain="refPlain"
        :round="refRound"
        :link="refLink"
        :circle="refCircle"
        :disabled="refDisabled"
        ><i :class="[refIcon, 'el-icon']"></i
        ><span>{{ t(refContent) }}</span></el-button
      >
      <el-button
        v-else
        @click.stop="handleClick"
        :class="refClassName"
        :data-style-key="dndKey"
        :text="refText"
        :type="refType"
        :plain="refPlain"
        :round="refRound"
        :link="refLink"
        :circle="refCircle"
        :disabled="refDisabled"
        :icon="refIcon"
        >{{ t(refContent) }}
      </el-button>
    </el-tooltip>
    <template v-else>
      <el-button
        v-if="(refIcon ?? '').startsWith('fa-')"
        @click.stop="handleClick"
        :class="refClassName"
        :data-style-key="dndKey"
        :text="refText"
        :type="refType"
        :plain="refPlain"
        :round="refRound"
        :link="refLink"
        :circle="refCircle"
        :disabled="refDisabled"
        ><i :class="[refIcon, 'el-icon']"></i
        ><span>{{ t(refContent) }}</span></el-button
      ><el-button
        v-else
        @click.stop="handleClick"
        :class="refClassName"
        :data-style-key="dndKey"
        :text="refText"
        :type="refType"
        :plain="refPlain"
        :round="refRound"
        :link="refLink"
        :circle="refCircle"
        :disabled="refDisabled"
        :icon="refIcon"
        >{{ t(refContent) }}
      </el-button></template
    >
  </span>
</template>
<style scoped>
.c-action {
  display: inline-block;
}
</style>
