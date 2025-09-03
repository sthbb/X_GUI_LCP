<script setup>
import { defineProps, watch, ref } from "vue";
import { useStorage } from "@vueuse/core";
import { useRouter } from "vue-router";
import CI18nSelect from "@/widgets/base/i18nselect";
import { ElMessageBox } from "element-plus";
import { XSchemaNode, Hooks, Utils } from "@lcp/xrenderer";

import { AccessResource } from "@/utils";
import home from "@/assets/default/home.svg";
import fullscreen from "@/assets/default/fullscreen.svg";
import loginOut from "@/assets/default/login-out.svg";
import avatar from "@/assets/default/avatar.svg";
import doList from "@/assets/default/do-list.svg";

const { I18n } = Hooks;
const { request, Auth, SSO } = Utils;

const { t } = I18n.useTranslate();
const props = defineProps({
  hidden: Boolean,
  title: String,
  version: String,
  logo: String,
  headerSlot: Object,
});
// let title = ref(props.title);
const emits = defineEmits(["collapseClick"]);
// watch(
//   () => props.title,
//   (newValue, oldValue) => {
//     title.value = newValue;
//   }
// );
// token
const token = useStorage(Auth.TOKEN_KEY).value
  ? ref(JSON.parse(useStorage(Auth.TOKEN_KEY).value))
  : ref({});
// 本地资源
const defaultLogo = ref(
  AccessResource.getAssetsResource("/assets/default/logo.png")
);
//router
const router = useRouter();
//切换
const onToggle = () => {
  emits("collapseClick");
};

//增加回到DNO首页功能
const handleBackDNOHome = (_evt) => {
  const _dnoHomeUrl = SSO.getHomeUrl();
  if (_dnoHomeUrl && _dnoHomeUrl.trim() !== "") {
    window.location.href = _dnoHomeUrl;
  } else {
    console.error("未设置获取返回DNO首页的接口或处于调试模式");
  }
};

// 全屏操作
const handleFullScreen = () => {
  document.fullscreenElement ? exitFullScreen() : fullScreen();
};

//全屏
const fullScreen = () => {
  const element = document.documentElement;
  element.requestFullscreen?.() ||
    element.webkitRequestFullScreen?.() ||
    element.mozRequestFullScreen?.() ||
    element.msRequestFullscreen?.();
};

// 退出全屏
const exitFullScreen = () => {
  document.exitFullscreen?.() ||
    document.webkitCancelFullScreen?.() ||
    document.mozCancelFullScreen?.() ||
    document.msExitFullscreen?.();
};

//退出登录
const handleLogout = () => {
  ElMessageBox.confirm("确认退出?", {
    type: "warning",
  })
    .then(() => {
      //退出逻辑
      Auth.logout();
      //跳转到登录页面
      router.push({
        name: "ssologin",
      });
      //删除登录时产生的路由记录
      //重置所有动态添加的路由记录

      //清除登录时设置的登录链接地址和首页返回地址
      SSO.removeLoginUrl();
      SSO.removeHomeUrl();
    })
    .catch(() => {});
};
const bpmPedding = () => {
  router.push({
    path: "/dashboard/bpmTask",
    query: {},
  });
};
// 获取是否有代办事项
const showUnRead = ref(false);
const getDoTask = async () => {
  const res = await request({
    method: "get",
    url: "/api/Bpm/GetProcessTaskList",
    reqData: {
      bpmTaskType: "TODO",
      processName: null,
      ownerName: null,
      startTime: null,
      endTime: null,
      Page: 1,
      Size: 10,
    },
  });
  showUnRead.value = res?.data?.IsOk && res?.data?.RecordsTotal > 0;
};
getDoTask();
</script>

<template>
  <div class="c-header">
    <div class="flex-box">
      <div class="c-header-menu m-r-10" @click="onToggle">
        <Menu />
      </div>
      <div class="c-header-logo m-r-10">
        <img
          :src="props.logo ? props.logo : defaultLogo"
          :alt="t(props.title)"
          :title="t(props.title)"
        />
      </div>
      <div class="m-r-16 flex-box">
        {{ t(props.title) }}
        <div class="version">{{ props.version }}</div>
      </div>
    </div>
    <div class="flex-box" v-if="!hidden">
      <div
        v-if="props.headerSlot && props.headerSlot.ctype"
        class="c-header-slot"
      >
        <XSchemaNode :config="props.headerSlot" />
      </div>

      <!-- BPM待办事项 -->
      <div class="c-header-bpm m-r-10">
        <el-tooltip effect="dark" content="待办事项" placement="bottom">
          <!-- <Bell @click="bpmPedding" width="25" /> -->
          <img :src="doList" @click="bpmPedding" width="25" alt="" />
        </el-tooltip>
        <span class="unread-point" v-if="showUnRead"></span>
      </div>
      <div class="c-header-fullscreen m-r-10">
        <el-tooltip effect="dark" content="返回" placement="bottom">
          <!-- <House @click="handleBackDNOHome" width="25" /> -->
          <img :src="home" @click="handleBackDNOHome" width="24" alt="" />
        </el-tooltip>
      </div>
      <div class="c-header-fullscreen m-r-10">
        <el-tooltip effect="dark" content="全屏" placement="bottom">
          <img :src="fullscreen" @click="handleFullScreen" width="23" alt="" />
          <!-- <Rank style="transform: rotate(-45deg)" @click="handleFullScreen" width="29" /> -->
        </el-tooltip>
      </div>
      <div class="c-header-username m-r-10">
        <!-- <Avatar width="25" /> -->
        <img :src="avatar" width="20" alt="" />
        <CI18nSelect> {{ token?.tokenClaim?.userName }}</CI18nSelect>
      </div>
      <div class="c-header-logout">
        <el-tooltip effect="dark" content="退出" placement="bottom">
          <!-- <SwitchButton @click="handleLogout" width="25" /> -->
          <img :src="loginOut" @click="handleLogout" width="24" alt="" />
        </el-tooltip>
      </div>
    </div>
  </div>
</template>
