<script setup>
import { defineProps, ref, toRef, defineExpose, getCurrentInstance } from "vue";
import { XSchemaNode, Utils, Hooks } from "@lcp/xrenderer";

import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { cloneDeep, overrideScopedData } = Utils;
const { WidgetForm } = Hooks;

//buttons工具栏
import CFormButtonBar from "./CFormButtonBar.vue";

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  dndProp,
  refClassName,
  t,
  refNamespace,
  instance,
  scopedData: form,
  methods,
  refVisible
} = WidgetRegister.registCommon(Definition, props);

const inlineRef = toRef(props, "inline");

//initApi
const refInitApi = toRef(props, "initApi");
const {
  data: initData,
  loading: initLoading,
  methods: { forceRefresh: loadFormData }, //init为true默认加载表单数据
} = WidgetForm.useInitApi(refInitApi, form);

//submitApi
const refSubmitApi = toRef(props, "submitApi");
const {
  data: submitData,
  loading: submitLoading,
  p: submitPromise,
  methods: { forceRefresh: doSubmit },
} = WidgetForm.useSubmitApi(refSubmitApi, form);

//refTarget
const refTarget = toRef(props, "target");

//ref Form
const refForm = ref();
defineExpose({
  ...methods,
  /**
   * 验证表单
   */
  async validate() {
    const _result = await refForm.value.validate();
    console.log(_result, "验证结果");
    return _result;
  },
  /**
   * 重置表单reset Form
   */
  reset(retain = {}) {
    // return refForm.value.resetFields();
    //仍有问题,这里很难找到一个很好的方案除非保留字段通过参数进行传入
    const { curUser, query } = form.value;
    return (form.value = overrideScopedData(form.value, { curUser, query }));
  },
  /**
   * 清除验证
   */
  clearValidate() {
    //清除验证
    return refForm.value.clearValidate();
  },
  /**
   * 表单提交
   */
  async submit() {
    //表单提交
    const valid = await refForm.value.validate((valid, fields) => {
      if (valid) {
        console.log("validate success!", fields);
      } else {
        console.log("validate failed!", fields);
      }
    });
    if (valid) {
      //确认是提交到目标组件还是后台api
      if (refTarget.value) {
        console.log("submit2target");
        //formData
        const formData = cloneDeep(form.value);
        //投递到目标组件
        WidgetForm.useSend2Target(
          refNamespace.value,
          refTarget.value,
          formData
        );
        return true;
      } else if (refSubmitApi.value) {
        console.log("submit2api");
        doSubmit.value();
        const result = await submitPromise.value;
        console.log(result, "submit success");
        return result;
      } else {
        throw new Error("没有设置 合法的提交目标");
      }
    } else {
      return false;
    }
  },
});

const refLabelWidth = toRef(props, "labelWidth");

//form instance provide
//注入form的实例
WidgetForm.provideForm(instance);
</script>
<template>
  <div
    :class="['dnd-widget', 'dnd-container', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-form
      ref="refForm"
      v-loading="initLoading || submitLoading"
      :inline="inlineRef"
      :model="form"
      :label-width="refLabelWidth"
    >
      <span class="dnd-area" :data-dnd-prop="dndProp('body')">
        <XSchemaNode :config="props.body" />
      </span>
      <span class="dnd-area" :data-dnd-prop="dndProp('buttons')">
        <CFormButtonBar
          v-if="props.buttons?.length > 0"
          :buttons="props.buttons"
          :buttonLabelWidth="props.buttonLabelWidth"
          :buttonPosition="props.buttonPosition"
        />
      </span>
    </el-form>
  </div>
</template>
