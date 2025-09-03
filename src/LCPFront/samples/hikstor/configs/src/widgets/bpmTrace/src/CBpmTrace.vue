<script setup>

import { onMounted, ref, reactive, toRef, provide, watch } from "vue";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
const { WidgetRegister } = Registers;
import CTrace from "bpmdesign/components/trace.vue";


// 属性定义
const props = defineProps(Definition.propsDefinition);
// 注册组件
const {
  scopedData,
  methods,
  Expr:{
    evaluateScopedData
  }
} = WidgetRegister.registCommon(Definition, props);


const abc= evaluateScopedData("dfsad")

// 节点
const refProcMain = toRef(props, "procMain");
// 流程步骤
const refProcSteps = toRef(props, "procSteps")
// 流程是否结束
const refisProcessEnd = toRef(props, "isProcessEnd")


const data = ref({})
const refData = toRef(props, "data")


onMounted(() => {
  console.log(refProcSteps.value,11111)
  console.log(refProcMain.value,222)
  console.log(refisProcessEnd.value,555)
});

</script>
  
<template>
  <div>
  <p>流程追踪</p>
  <CTrace :procSteps="procSteps" :isprocessEnd="isProcessEnd" :procMain="procMain" id="dsfsdafsdafsdafdsafsdafsdf"></CTrace>

</div>
</template>
<style scoped></style>
  