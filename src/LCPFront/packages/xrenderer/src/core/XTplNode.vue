<script setup>
import { computed, defineProps } from "vue";
import { Expression, Identity } from "../utils/index";
import { ScopedData } from "../hooks/index.js";

//配置属性声明
const props = defineProps({
  config: {
    type: Object, //对应XTplNode的配置项
    required: true,
  },
});

//数据域链的数据
const scopedData = ScopedData.useScopedData();

//需要渲染出的renderer
const renderer = computed(() => {
  return {
    wrapper: props.config.wrapper ?? "span", //默认span包裹
    text: Expression.render(props.config.tpl, scopedData.value),
    dndKey: props.config.dndKey ?? Identity.newDefaultDndKey(),
    style: props.config.style ? Expression.dataMapping(props.config.style,scopedData.value) : {}
  };
});
</script>
<template>
  <component
    :is="renderer.wrapper"
    v-html="renderer.text"
    :data-dnd-key="renderer.dndKey"
    class="dnd-widget dnd-common"
    :style="{...renderer.style}"
  >
  </component>
</template>
