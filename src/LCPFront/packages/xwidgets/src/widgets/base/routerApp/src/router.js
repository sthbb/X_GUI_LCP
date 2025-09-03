import { createRouter, createWebHashHistory, useRoute } from "vue-router";

import { Hooks, Utils } from "@lcp/xrenderer";

import NotFound from "./views/NotFound.vue";
import SSOLogin from "./views/SSOLogin.vue";
import Dashboard from "./views/Dashboard.vue";
import Weclome from "./views/Weclome.vue";
import RoutePage from "./views/RoutePage.vue";
import { emptyRouter } from "./emptyRouter/index.js";

const { WidgetRouter } = Hooks;
const { Auth } = Utils;

//router
//默认路由
export const router = createRouter({
  history: createWebHashHistory(),
  routes: [
    {
      name: "index",
      path: "/",
      redirect: "/ssologin",
    },
    {
      name: "ssologin",
      path: "/ssologin",
      component: SSOLogin,
    },
    {
      name: "dashboard",
      path: "/dashboard",
      component: Dashboard,
      redirect: {
        name: "dashboard_welcome",
      },
      children: [
        {
          name: "dashboard_welcome",
          path: "/dashboard/welcome",
          component: Weclome,
        },
      ],
    },
    {
      name: "notfound",
      path: "/:pathMatch(.*)*",
      component: NotFound,
    },
  ],
});

//是否处在登录界面
const isSSOLoginPage = () => {
  return window.location.href.includes("ssologin");
};

//重定向到登录界面
const redirect2LoginPage = () => {
  window.setTimeout(() => {
    router.replace({
      name: "ssologin",
    });
  }, 0);
};

//同步存储的路由
const syncStoreRoutes = () => {
  //判断下是否有可用的路由
  if (!WidgetRouter.hasSyncRoutes(router)) {
    //未同步过
    const routes = WidgetRouter.getRoutes();
    if (routes !== null && routes !== undefined) {
      //本地存储中有路由
      //同步本地存储路由
      WidgetRouter.syncRoutes(router, routes, {
        _dashboardDefinition: Dashboard,
        _routePageDefinition: RoutePage,
      });
    } else {
      //isSSOLoginPage
      if (isSSOLoginPage()) {
        //若当前处在单点登录的登录页面则无需特殊处理
      } else {
        //否则
        //说明未登录或已退出
        //说明未登录则重定向到登陆页面
        redirect2LoginPage();
      }
    }
  }
};

//同步登录的token
// const syncStoreToken = () => {
//   Auth.syncStoreToken();
// };

//同步存储的路由
syncStoreRoutes();
//同步登录的token
// syncStoreToken();

//权限检测token等
const checkPermission = () => {
  //判断下是否有可用的路由
  if (!WidgetRouter.hasSyncRoutes(router)) {
    //未同步过
    const routes = WidgetRouter.getRoutes();
    if (routes === null || routes === undefined) {
      //token或者路由的检查未通过
      //说明未登录或已退出重定向到登陆页面
      redirect2LoginPage();
    }
  }
};

//每个路由
router.beforeEach(async (to, from, next) => {
  if (to.name === "ssologin") {
    //若访问的是登录页面
    return next();
  } else {
    //其他页面
    //权限检测token等
    checkPermission();
    //返回原跳转页面
    return next();
  }
});

export { emptyRouter };
