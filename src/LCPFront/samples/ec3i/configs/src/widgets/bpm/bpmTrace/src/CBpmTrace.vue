<script setup>
import { toRef, defineExpose } from "vue";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
const { WidgetRegister } = Registers;
import trace from "BpmDesign/components/trace.vue";

// 属性定义
const props = defineProps(Definition.propsDefinition);
// 注册组件
const {
  scopedData,
  Expr: { useExpressionPropScopedData },
  methods,
} = WidgetRegister.registCommon(Definition, props);

// 节点
const refProcMain = toRef(props, "procMain");
const exprProcMain = useExpressionPropScopedData(refProcMain);
// 流程步骤
const refProcSteps = toRef(props, "procSteps");
const exprProcSteps = useExpressionPropScopedData(refProcSteps);
// 流程是否结束
const refIsProcessEnd = toRef(props, "isProcessEnd");
const exprIsProcessEnd = useExpressionPropScopedData(refIsProcessEnd);

//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
});
</script>

<template>
  <div class="c-bpm-trace">
    <trace
      :procMain="exprProcMain"
      :procSteps="exprProcSteps"
      :isProcessEnd="exprIsProcessEnd"
    ></trace>
  </div>
</template>
<style scoped></style>
