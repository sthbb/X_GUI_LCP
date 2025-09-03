/**
 * 对axios进行全局设置以及请求和响应拦截器设置
 */
import Axios from "axios";
import { ElLoading, ElNotification } from "element-plus";
import i18n from "../utils/i18n";
//设置基地址
Axios.defaults.baseURL = "api/";
//设置请求头的Content-Type
Axios.defaults.headers.post["Content-Type"] = "application/json";
let loadinginstace;
//请求拦截器
Axios.interceptors.request.use(
  (config) => {
    // element ui Loading方法
    let requestUrl = config.url;
    let queryParams = queryParse(requestUrl.slice(requestUrl.indexOf("?")));
    if (!queryParams.unload) {
      loadinginstace = ElLoading.service({
        lock: true,
        text: "Loading",
        spinner: "el-icon-loading",
        background: "rgba(0, 0, 0, 0.3)",
        customClass: "osloading",
        fullscreen: true,
      });
    }
    return config;
  },
  (error) => {
    loadinginstace.close();
    ElNotification({
      title: i18n.t("a_error"),
      message: i18n.t("a_error_checknetwork "),
      type: "error",
    });
    return Promise.reject(error);
  }
);

//响应拦截器
Axios.interceptors.response.use(
  (response) => {
    loadinginstace?.close();
    // 如果返回的状态码为200，说明接口请求成功，可以正常拿到数据
    // 否则的话抛出错误
    if (response.status === 200) {
      return Promise.resolve(response);
    } else {
      return Promise.reject(response);
    }
  },
  // 服务器状态码不是2开头的的情况
  // 这里可以跟你们的后台开发人员协商好统一的错误状态码
  // 然后根据返回的状态码进行一些操作，例如登录过期提示，错误提示等等
  // 下面列举几个常见的操作，其他需求可自行扩展
  (error) => {
    loadinginstace?.close();
    console.log(error);
    if (error.response.status) {
      switch (error.response.status) {
        //400 密码错误
        case 400:
          ElNotification({
            title: i18n.t("a_error"),
            message: error.response.data
              ? error.response.data
              : i18n.t("a_error_400"),
            type: "error",
          });
          break;
        // 401: 未登录
        case 401:
          // 只有在当前路由不是登录页面才跳转
          router.currentRoute.name !== "/ssologin" &&
            router.replace({
              path: "ssologin",
              query: { redirect: router.currentRoute.path },
            });
          break;
        // 403 授权验证失败,多种情况, 如:token过期, 当前接口无授权
        case 403:
          ElNotification({
            title: i18n.t("a_error"),
            message:
              error.response.status === 401
                ? i18n.t("a_error_401")
                : i18n.t("a_error_403"),
            type: "error",
          });
          // // 只有在当前路由不是登录页面才跳转
          // router.currentRoute.name !== '/ssologin' &&
          //     router.replace({
          //         path: 'ssologin',
          //         query: { redirect: router.currentRoute.path },
          //     });
          break;

        // 404请求不存在
        case 404:
          ElNotification({
            title: i18n.t("a_error"),
            message: i18n.t("a_error_404"),
            type: "error",
          });
          break;
        case 500:
          ElNotification({
            title: i18n.t("a_error"),
            message: i18n.t("a_error_500"),
            type: "error",
          });
          break;
        // 其他错误，直接抛出错误提示
        default:
          console.log(error.response.data);
      }
      return Promise.reject(error.response);
    }
  }
);

//转换请求参数方法
let queryParse = function (queryStr) {
  var res = {};
  new URLSearchParams(queryStr).forEach((v, k) => (res[k] = v));
  return res;
};

export default Axios;
