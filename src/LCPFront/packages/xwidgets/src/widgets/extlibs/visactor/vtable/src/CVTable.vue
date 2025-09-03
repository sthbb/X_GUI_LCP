<script setup>
import { defineProps, ref, toRaw, defineExpose, toRef, onMounted } from "vue";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

import * as VTable from "@visactor/vtable";

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const { scopedData, dndKey, methods } = WidgetRegister.registCommon(
  Definition,
  props
);

const refTable = ref();

onMounted(() => {
  console.log("fetch");
  let tableInstance;
  fetch(
    "https://lf9-dp-fe-cms-tos.byteorg.com/obj/bit-cloud/VTable/North_American_Superstore_data.json"
  )
    .then((res) => res.json())
    .then((data) => {
      console.log(data, "fetch");
      const columns = [
        {
          field: "Order ID",
          title: "Order ID",
          width: "auto",
        },
        {
          field: "Customer ID",
          title: "Customer ID",
          width: "auto",
        },
        {
          field: "Product Name",
          title: "Product Name",
          width: "auto",
        },
        {
          field: "Category",
          title: "Category",
          width: "auto",
        },
        {
          field: "Sub-Category",
          title: "Sub-Category",
          width: "auto",
        },
        {
          field: "Region",
          title: "Region",
          width: "auto",
        },
        {
          field: "City",
          title: "City",
          width: "auto",
        },
        {
          field: "Order Date",
          title: "Order Date",
          width: "auto",
        },
        {
          field: "Quantity",
          title: "Quantity",
          width: "auto",
        },
        {
          field: "Sales",
          title: "Sales",
          width: "auto",
        },
        {
          field: "Profit",
          title: "Profit",
          width: "auto",
        },
      ];

      const option = {
        records: data,
        columns,
        widthMode: "standard",
      };
      tableInstance = new VTable.ListTable(refTable.value, option);
    });
});
</script>
<template>
  <div
    :class="['c-vchart', 'dnd-widget', 'dnd-common','border-box']"
    :data-dnd-key="dndKey"
    style="height: 500px"
  >
  <div ref="refTable" style="height: 100%"></div>
  </div>
</template>
