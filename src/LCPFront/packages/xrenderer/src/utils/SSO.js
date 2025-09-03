import { Storage } from "./Storage.js";

// 单点登录
export class SSO {
  static LOGIN_URL_KEY = "__LOGIN_URL__";
  static HOME_URL_KEY = "__HOME_URL__";

  static setLoginUrl(url) {
    Storage.setItem(SSO.LOGIN_URL_KEY, url);
  }

  static getLoginUrl() {
    return Storage.getItem(SSO.LOGIN_URL_KEY) || "";
  }

  static removeLoginUrl() {
    return Storage.removeItem(SSO.LOGIN_URL_KEY);
  }

  static setHomeUrl(url) {
    Storage.setItem(SSO.HOME_URL_KEY, url);
  }

  static getHomeUrl() {
    return Storage.getItem(SSO.HOME_URL_KEY) || "";
  }

  static removeHomeUrl() {
    return Storage.removeItem(SSO.HOME_URL_KEY);
  }
}
