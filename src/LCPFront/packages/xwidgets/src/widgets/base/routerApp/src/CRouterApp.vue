<script setup>
import { defineProps, onMounted, toRef, watch, h } from "vue";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

//路由组件根容器

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const common = WidgetRegister.registCommon(Definition, props);

//认证相关
const refAuth = toRef(props, "auth", []);
//所有配置
const refPages = toRef(props, "pages", []);
//是否启用皮肤设计器
const refEnabledTheme = toRef(props, "enabledTheme");
// 系统logo
const refLogo = toRef(props, "logo");
// header区域插槽支持
const refHeaderSlot = toRef(props, "headerSlot");
</script>
<template>
  <div class="c-router-app">
    <router-view v-slot="{ Component, route }">
      <component
        :is="Component"
        :auth="refAuth"
        :pages="refPages"
        :title="props.title"
        :version="props.version"
        :enabledTheme="refEnabledTheme"
        :logo="refLogo"
        :header-slot="refHeaderSlot"
        :common="common"
      />
    </router-view>
  </div>
</template>
