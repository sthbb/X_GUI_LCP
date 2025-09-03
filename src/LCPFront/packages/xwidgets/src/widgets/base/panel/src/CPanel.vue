<script setup>
/**
 * 1 功能是panel面板布局
 * 2 支持的参数是 className headerClassName footerClassName bodyClassName title：标题 header：头部容器  body：内容容器 footer：底部容器 affixFooter：是否固定底部容器 toolbar：按钮区域
 * 3 支持自定义class style
 * 4 panel面板中的header、body、footer、action可自定义内容
 */
import { defineProps, nextTick, ref } from "vue";
import { XSchemaNode, Common } from "@lcp/xrenderer";

import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";
import { FormItemRegister } from "@/registers";

const { getStyle } = Common;
//注册组件
const {
  dndKey,
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refLabelWidth,
  refWidth,
  refReadonly,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const props = defineProps(Definition.propsDefinition);
const { dndProp } = WidgetRegister.registCommon(Definition, props);
// let footerWrap = ref(null)
// let footerHeight
// nextTick(()=>{
//   footerHeight = props.affixFooter ? footerWrap.value.scrollHeight + 10 + 'px' : 0
// })
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    :style="getStyle(style)"
    :class="[
      'dnd-widget',
      'dnd-container',
      'dnd-area',
      refClassName,
      {'m-b-0':!refIsFormItem}
    ]"
    :data-style-key="dndKey"
    :data-dnd-key="dndKey"
    :data-dnd-prop="dndProp('body')"
    v-show="refVisible"
  >
  <div class="c-panal" :style="{width:refWidth}">
      <div :class="['c-panal-header', headerClassName]">
        <div v-if="header">
          <XSchemaNode :config="header" />
        </div>
        <span v-else>{{ title }}</span>
      </div>
      <div :class="['c-panal-body', bodyClassName]">
        <XSchemaNode :config="body" />
      </div>
      <div
        :class="[
          'c-panel-footer-wrap',
          'w-100',
          'dnd-area',
          { 'footer-fixed': affixFooter },
        ]"
        :data-dnd-prop="dndProp('toolbar')"
      >
        <div
          :class="['c-panel-btn-toolbar', footerClassName]"
          v-if="toolbar.length > 0"
          v-for="toolbarItem in toolbar"
        >
          <XSchemaNode :config="toolbarItem" />
        </div>
      </div>
    </div>
  </el-form-item>
</template>
