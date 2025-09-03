<script setup>
import { toRef, ref, watch } from "vue";

import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
import { Utils } from "@lcp/xrenderer";
import CStripHistModal from "./CStripHistModal.vue";

const { WidgetRegister } = Registers;

const { Expression } = Utils;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const common = WidgetRegister.registCommon(Definition, props);
const { scopedData, methods } = common;

const lotId = ref("");
const stripId = ref("");

const refStripId = toRef(props, "stripId");
const refLotId = toRef(props, "lotId");

const refId = toRef(props, "id");

//接收父组件传过来的批次编号
watch(
  scopedData.value,
  (newVal) => {
    stripId.value = Expression.evaluate(refStripId.value, newVal);
    lotId.value = Expression.evaluate(refLotId.value, newVal);
  },
  { deep: true, immediate: true }
);
</script>

<template>
  <!-- strip履历弹框中的内容 -->
  <div>
    <CStripHistModal
      :stripId="stripId"
      :lotId="lotId"
      :id="refId"
    ></CStripHistModal>
  </div>
</template>
