import { useStorage, createSharedComposable } from "@vueuse/core";
import { defineComponent, unref, toRaw, h } from "vue";
import { Storage } from "@/utils/index.js";

//Dashboard路由的名称
const DASHBOARD_ROUTE_NAME = "dashboard";
//ROUTE_KEYC存储在cookie中的ROUTE_KEY
const ROUTE_KEY = "ROUTE_KEY";

//是否存在面板路由项
const existDashboardRoute = (_router) => {
  return _router.hasRoute(DASHBOARD_ROUTE_NAME);
};

//添加面板路由项
const addDashboardRoute = (_router, _dashboardDefinition) => {
  _router.addRoute({
    name: DASHBOARD_ROUTE_NAME,
    path: DASHBOARD_ROUTE_NAME,
    component: defineComponent({
      name: DASHBOARD_ROUTE_NAME,
      extends: _dashboardDefinition,
    }),
  });
};

//是否可以添加到路由
const canAddPageRoute = (_router, _config) => {
  return _config && _config.id && !_router.hasRoute(_config.id);
};

//获取 route _url
const geRoutetUrl = (_config) => {
  let _url = _config.url ? _config.url : _config.id;
  _url = _url.startsWith("/") ? _url : `/${_url}`;
  _url = _url.startsWith(`/${DASHBOARD_ROUTE_NAME}`)
    ? _url
    : `/${DASHBOARD_ROUTE_NAME}${_url}`;
  return _url;
};

//添加页面路由
const addPageRoute = (_router, _config, _routePageDefinition) => {
  //根据配置获取使用的url
  const _url = geRoutetUrl(_config);
  //增加路由配置项
  _router.addRoute(DASHBOARD_ROUTE_NAME, {
    name: _config.id,
    path: _url,
    component: defineComponent({
      name: _config.id,
      render() {
        return h(_routePageDefinition, {
          page: _config,
        });
      },
    }),
  });
};

//遍历树节点
const visit = (nodes, cb) => {
  for (const node of nodes) {
    cb(node);
    if (node.subs && Array.isArray(node.subs)) {
      visit(node.subs, cb);
    }
  }
};

export class WidgetRouter {
  //该路由已经被同步过
  static hasSyncRoutes(_router) {
    //console.log(_router.getRoutes(),'_router.getRoutes()')
    return _router.getRoutes().length > 5;
  }

  //设置存储的routes
  static setRoutes(routes) {
    Storage.setItem(ROUTE_KEY, routes);
  }

  //获得存储的routes
  static getRoutes() {
    const routes = Storage.getItem(ROUTE_KEY);
    return routes;
  }

  //同步路由的配置
  static syncRoutes(
    _router,
    _configs,
    { _dashboardDefinition, _routePageDefinition }
  ) {
    if (!existDashboardRoute(_router)) {
      addDashboardRoute(_router, _dashboardDefinition);
    }

    visit(_configs, (_config) => {
      if (canAddPageRoute(_router, _config)) {
        addPageRoute(_router, _config, _routePageDefinition);
      }
    });

    //添加404或者其他通用匹配的路由信息
  }

  //返回扁平的menus
  static getFlattenRoutes(routes) {
    const result = [];
    visit(routes, (r) => {
      result.push(r);
    });
    return result;
  }
}
