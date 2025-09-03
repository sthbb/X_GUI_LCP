<script setup>
import { defineProps, toRef } from "vue";
import { useRoute } from "vue-router";
import { ElLoading } from "element-plus";
import { Hooks, Utils } from "@lcp/xrenderer";

import { useRouter } from "vue-router";
import Dashboard from "./Dashboard.vue";
import RoutePage from "./RoutePage.vue";

const { WidgetRouter } = Hooks;
const { request, SSO, Auth } = Utils;

//属性
const props = defineProps({
  auth: {},
  pages: {},
});

//认证相关
const refAuth = toRef(props, "auth", []);
//所有配置
const refPages = toRef(props, "pages", []);

//路由对象
const router = useRouter();
//当前路由对象
const route = useRoute();

//重定向到dashboard页
const setTokenAndInfoAndRedirect = async (tokenAndInfo) => {
  //认证登录成功
  await Auth.login(tokenAndInfo);
  //适配DNO登录凭证到低代码平台
  //tokenAndInfo = Auth.getToken();

  //适配未关联DNO的EC3I老接口(如：驰拓)
  const routerRefresh =
    tokenAndInfo.pages.length > 0 ? tokenAndInfo.pages : refPages.value;

  //设置路由storage
  WidgetRouter.setRoutes(routerRefresh);

  //设置路由
  WidgetRouter.syncRoutes(router, routerRefresh, {
    _dashboardDefinition: Dashboard,
    _routePageDefinition: RoutePage,
  });

  //扁平的路由参数
  const flattenRoutes = WidgetRouter.getFlattenRoutes(routerRefresh); //list

  //跳转
  //找到入口路由
  //默认DNO中HOME路由的URL
  //约定home作为第一个跳转的首页存在
  const DNO_HOME_URL = "home";
  const entry = flattenRoutes.find(
    (r) => (r.entry ?? false) || r.url === DNO_HOME_URL
  );
  if (entry) {
    //跳转至入口页面
    console.log(entry, "入口页面");
    router.replace({ name: entry.id });
  } else {
    //跳转至默认dashboard页面
    router.replace({ name: "dashboard_welcome" });
  }
};
//显示加载中
const showLoading = () => {
  //显示loading认证中
  ElLoading.service({ fullscreen: true });
};
//隐藏加载中
const hideLoading = () => {
  const instance = ElLoading.service({ fullscreen: true });
  instance.close();
};

//获取登录认证的Url
const getLoginUrl = async () => {
  let url = refAuth.value.loginUrlApi;
  if (url === null || url === undefined || url.trim() === "") {
    throw new Error("请设置获取登录接口的地址");
  }
  const result = await request({
    method: "get",
    url: url,
  });
  return result;
};
//设置登录的Url
const setLoginUrl = (url) => {
  SSO.setLoginUrl(url);
};

//获取首页的url
const getHomeUrl = async () => {
  let url = refAuth.value.homeUrlApi;
  if (url === null || url === undefined || url.trim() === "") {
    throw new Error("请设置获取首页接口的地址");
  }
  const result = await request({
    method: "get",
    url: url,
  });
  return result;
};
//设置首页的Url
const setHomeUrl = (url) => {
  SSO.setHomeUrl(url);
};

const getTokenAndInfo = async (code) => {
  let url = refAuth.value.tokenApi;
  if (url === null || url === undefined || url.trim() === "") {
    throw new Error("请设置获取Token接口的地址");
  }
  const result = await request({
    method: "get",
    url: url,
    reqData: {
      code: code,
    },
  });
  return result;
};

const handleSSOLogin = async () => {
  //加载中
  showLoading();
  //获取登录的链接地址
  let loginUrl = null;
  try {
    loginUrl = await getLoginUrl();
    setLoginUrl(loginUrl);
  } catch (err) {
    console.log(err);
    hideLoading();
    return; //终止后续执行
  }

  //获取返回首页的接口地址
  let homeUrl = null;
  try {
    homeUrl = await getHomeUrl();
    setHomeUrl(homeUrl);
  } catch (err) {
    console.log(err); //不终止后续执行
  }

  //判断是否存在auth code若不存在,则直接跳转
  const code = route.query.code;
  if (!code) {
    console.log("code is empty");
    //关闭loading
    hideLoading();
    //跳转并抵消后退
    window.location.replace(loginUrl);
    return;
  }

  try {
    //获取的tokenAndInfo
    const tokenAndInfo = await getTokenAndInfo(code);
    //设置token和信息并跳转
    setTokenAndInfoAndRedirect(tokenAndInfo);
  } catch (ex) {
    console.log(ex);
  } finally {
    //关闭loading
    hideLoading();
  }
};

const handleLocalLogin = async () => {
  let mockToken = refAuth.value.mockToken;
  if (mockToken === null || mockToken === undefined) {
    throw new Error("请设置模拟token用于本地调试");
  }
  setTokenAndInfoAndRedirect(mockToken);
};

//生产环境
if (window["_ENV_MODE_"] === "production") {
  console.log("生产环境...");
  handleSSOLogin();
} else {
  console.log("调试环境...");
  //调试环境
}
//环境变量
const _ENV_MODE_ = window["_ENV_MODE_"];
</script>
<template>
  <div class="c-ssologin">
    <div v-if="_ENV_MODE_ === 'production'">Loading...</div>
    <div v-else>
      <el-button @click="(evt) => handleSSOLogin()"> SSO登录</el-button>
      <el-button @click="(evt) => handleLocalLogin()"> 本地登录</el-button>
    </div>
  </div>
</template>
