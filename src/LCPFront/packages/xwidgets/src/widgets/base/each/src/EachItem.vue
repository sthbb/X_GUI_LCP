<script setup>
import { toRef, defineProps } from "vue";
import { XSchemaNode, Scoped } from "@lcp/xrenderer";
const { XScopedDataTransparentProvider } = Scoped;

const props = defineProps({
  itemValue: {
    //Item值
    type: Object,
    default: {},
  },
  itemFormat: {
    //Item格式
    type: Object,
    default: {},
  },
});

const refItemValue = toRef(props, "itemValue");
const refItemFormat = toRef(props, "itemFormat");
</script>

<template>
  <div>
    <el-row>
      <!-- {{ refItemValue }} -->
      <XScopedDataTransparentProvider
        :scopedData="refItemValue"
        :canAccessSuperData="true"
      >
        <XSchemaNode :config="refItemFormat"></XSchemaNode>
      </XScopedDataTransparentProvider>
    </el-row>
  </div>
</template>
