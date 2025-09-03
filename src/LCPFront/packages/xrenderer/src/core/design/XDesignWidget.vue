<script setup>
import { defineProps, computed, resolveComponent } from "vue";
import { Identity } from "../../utils/index.js";
import XDesignWidgetNotFound from "./XDesignWidgetNotFound.vue";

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

//是否存在已注册组件
const _existComponent = computed(() => {
  if (settings.value.ctype === null || settings.value.ctype === undefined) {
    return true;
  }
  return typeof resolveComponent(settings.value.ctype) === "string"
    ? false
    : true;
});
</script>
<template>
  <component
    v-if="_existComponent"
    :key="id_key"
    :is="settings.ctype"
    v-bind="settings"
  ></component>
  <XDesignWidgetNotFound
    v-else
    :key="`not_found_${id_key}`"
    :is="settings.ctype"
    v-bind="settings"
  />
</template>
