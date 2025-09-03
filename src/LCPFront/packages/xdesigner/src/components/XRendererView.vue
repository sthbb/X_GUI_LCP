<script setup>
import { defineProps, toRef, computed } from "vue";
import { XRenderer } from "@lcp/xrenderer";
import { NodeEleFinder } from "./utils/NodeEleFinder.js";
const props = defineProps({
  renderKey: {},
  rootSchema: {},
  viewPortDndKey: {},
});
//视点的dndKey
const refViewPortDndKey = toRef(props, "viewPortDndKey");
//refRootSchema;
const refRootSchema = toRef(props, "rootSchema");
//视点的schema
const viewPortSchema = computed(() => {
  if (refRootSchema.value && refViewPortDndKey.value) {
    //返回对应视点的视图
    const viewPortNode = NodeEleFinder.findWidgetSchemaNodeByDndKey(
      refRootSchema.value,
      refViewPortDndKey.value
    );
    return viewPortNode;
  }
  //返回根节点的试图
  return refRootSchema.value;
});
</script>
<template>
  <XRenderer
    :key="props.renderKey"
    :schema="viewPortSchema"
    mode="design"
  />
</template>
