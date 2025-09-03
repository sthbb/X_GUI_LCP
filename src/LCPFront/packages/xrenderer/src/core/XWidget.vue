<script setup>
import { defineProps, computed } from "vue";
import { Identity } from "../utils/index.js";

//配置属性声明
const props = defineProps({
  config: {
    type: Object, //对应XWidget的配置项
    required: true,
  },
});

//生成组件的唯一Id供使用
const uniqueId = Identity.newId();
//id_组件的key
const id_key = computed(() => {
  const id = props.config.id?.trim?.();
  if (id === null || id === undefined || id === "") {
    return uniqueId;
  }
  return id;
});

//对settings做加工处理符合动态组件的设置要求
const settings = computed(() => {
  const { id, ...rest } = props.config;
  return { id: id_key.value, ...rest };
});
</script>
<template>
  <component :key="id_key" :is="settings.ctype" v-bind="settings"></component>
</template>
