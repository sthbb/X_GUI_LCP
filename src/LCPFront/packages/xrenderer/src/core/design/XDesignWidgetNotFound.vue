<script setup>
import { toRef, defineProps } from "vue";
import { Identity } from "@/utils/index.js";

const props = defineProps({
  //拖拽
  dndKey: {
    type: String, //字符串
    required: false, //非必填
    default: () => Identity.newDefaultDndKey(), //默认值
  },
});
//拖拽相关设定
const dndKey = toRef(props, "dndKey");
//css in js 避免编译出新的样式文件
const _styled = {
  display: "inline-block", //块状
  width: "fit-content",
  minWidth: "120px",
  userSelect: "none",
};
</script>
<template>
  <span
    :style="_styled"
    class="x-widget-notfound dnd-widget dnd-common"
    :data-dnd-key="dndKey"
  >
    找不到该组件:自定义组件或者页面暂不支持
  </span>
</template>
<style lang="scss" scoped>
// .x-widget-notfound {
//   display: block;
//   user-select: none;
// }
</style>
