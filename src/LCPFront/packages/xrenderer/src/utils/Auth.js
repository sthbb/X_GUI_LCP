import { Storage } from "./Storage.js";

// 对适配后的菜单数组进行排序
const sortMenus = (menus) => {
  // 对菜单数组进行排序
  const sortedMenus = menus.sort((a, b) => a.seq - b.seq);

  // 遍历菜单数组
  sortedMenus.forEach((subMenu) => {
    // 如果菜单存在子菜单项，则递归调用该函数对子菜单进行排序
    if (subMenu.subs && subMenu.subs.length > 0) {
      subMenu.subs = sortMenus(subMenu.subs);
    }
  });

  // 返回排序后的菜单数组
  return sortedMenus;
};

const traverseMenus = (menus, routers) => {
  let routerMap = new Map();
  let pages = [];
  // 构建router的Map减少不必要的遍历,提高性能
  routers &&
    routers.forEach((router) => {
      // routerMap[router["id"]] = router;
      routerMap.set(router["id"], router);
    });

  for (let index = 0; index < menus.length; index++) {
    let menu = menus[index];
    let page = {};
    // 适配未关联DNO的EC3I老接口(如：驰拓)
    if (!menu["menu_id"]) {
      continue;
    }
 
    page["id"] = menu["menu_id"]; // menu_id
    page["label"] = menu["i18n_key"]; // 国际化标识
    page["subs"] = []; // 子页面
    page["seq"] = menu["index"];//菜单排序

    let routerData = routerMap.get(menu["menu_id"]);
    if (routerData) {
      page["url"] = routerData["path"];
      page["schemaUrl"] = routerData["view"];
    }

    if (menu["subs"] && menu["subs"].length !== 0) {
      const subPages = traverseSubMenus(menu["subs"], routerMap);
      page["subs"] = page["subs"].concat(subPages);
    }
    pages.push(page);
  }
  return pages;
};

// 专门用于处理子页面的方法
const traverseSubMenus = (subMenus, routerMap) => {
  let pages = [];
  subMenus &&
    subMenus.forEach((subMenu) => {
      const subPage = {};
      subPage["id"] = subMenu["menu_id"];
      subPage["label"] = subMenu["i18n_key"];
      subPage["seq"] = subMenu["index"];
      
      let routerData = routerMap.get(subMenu["menu_id"]);
      if (routerData) {
        subPage["url"] = routerData["path"];
        subPage["schemaUrl"] = routerData["view"];
      }

      if (subMenu["subs"] && subMenu["subs"].length !== 0) {
        subPage["subs"] = traverseSubMenus(subMenu["subs"], routerMap);
      }

      pages.push(subPage);
    });
  return pages;
};

//TOKEN_KEY
export class Auth {
  static TOKEN_KEY = "__TOKEN__";
  // //设置认证的token同步登录的token
  // static setHttpAuthorization(token, routes) {
  //   const _bearerToken = "Bearer " + token;
  //   console.log(token, "tokentokentoken");
  //   RequestObj.token = _bearerToken;
  // }
  static login(tokenAndInfo) {
    if (!!tokenAndInfo) {
      //适配DNO登录凭证到低代码平台
      const pages = traverseMenus(
        tokenAndInfo["menus"],
        tokenAndInfo["router"]
      );
      tokenAndInfo["pages"] = sortMenus(pages);
    }

    //设置登录使用的TOKEN
    Storage.setItem(this.TOKEN_KEY, tokenAndInfo);
    //Auth.setHttpAuthorization(tokenAndInfo.token);
  }
  static logout() {
    Storage.removeItem(this.TOKEN_KEY);
    //Auth.setHttpAuthorization(undefined);
  }
  // //同步登录的token
  // static syncStoreToken() {
  //   const tokenAndInfo = Storage.getItem(this.TOKEN_KEY);
  //   if (tokenAndInfo !== null && tokenAndInfo !== undefined) {
  //     Auth.setHttpAuthorization(tokenAndInfo.token);
  //   }
  // }

  static getAuthorization() {
    const token = Auth.getToken()?.token;
    const auth = token ? { Authorization: "Bearer " + token } : {};
    return auth;
  }
  static getToken() {
    const tokenAndInfo = Storage.getItem(this.TOKEN_KEY);
    return tokenAndInfo;
  }
}
