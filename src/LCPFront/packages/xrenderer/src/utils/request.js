import { cloneDeep } from "lodash-es";
import axios from "axios";
import { Auth } from "./Auth.js";
import { SSO } from "./SSO.js";
import { Notification } from "./Notification.js";
const instance = axios.create();

const request = (
  p,
  options = {
    headers: {},
    responseType: "",
  }
) => {
  const { responseType } = options;
  const _loginUrl = SSO.getLoginUrl();
  const _authHeader = Auth.getAuthorization();
  const _defaultHeaders = {
    "Cache-Control": "no-cache",
    Pragma: "no-cache",
    Expires: "0",
    "Content-Type": "application/json",
  };
  const headers = Object.assign(
    {},
    _defaultHeaders,
    _authHeader,
    options.headers
  );
  const {
    url = "",
    method = "get",
    reqData = {},
    file = false, //是否支持上传file
    blob = false, //返回二进制流
  } = p;
  const _mehtod = method.toLocaleLowerCase();

  const formData = file ? new FormData() : null;
  if (file) {
    headers["Content-Type"] = "application/x-www-form-urlencoded";
    for (const key in reqData) {
      if (Object.hasOwnProperty.call(reqData, key)) {
        const element = reqData[key];
        formData.append(key, element);
      }
    }
  }
  console.log(reqData, "_reqData_");

  return instance
    .request({
      headers,
      method: _mehtod,
      url,
      responseType: responseType ? responseType : blob ? "blob" : "json",
      [file ? "data" : method === "get" ? "params" : "data"]: file
        ? formData
        : method === "put"
        ? reqData
        : cloneDeep(reqData),
    })
    .then((res) => {
      console.log("-------xrenderer request success---------");
      console.log(res);
      const { data = {} } = res;
      const { code = "", msg = "" } = data;
      if (blob && data instanceof Blob) {
        return Promise.resolve(res);
      }
      if (code >= 2000 && code < 3000) {
        return Promise.resolve(res);
      } else if (code === 6666) {
        // 如果业务系统需要自己处理回调逻辑建议使用code=6666
        return Promise.resolve(res);
      } else if (code >= 6000) {
        // if (msg) {
        //   Notification.notify({
        //     title: "error",
        //     type: "error",
        //     message: msg,
        //   });
        // }
        return Promise.resolve(res);
      } else {
        return Promise.resolve(res);
      }
    })
    .then((res) => res.data)
    .catch((err) => {
      console.log("-------xrenderer request failed---------");
      console.log(err);
      const { response: res } = err;
      const { data = {} } = res;
      const { code = "", msg = "" } = data;
      if (code === 5401) {
        Notification.notify({
          title: "error",
          type: "error",
          message: "Token失效",
          onClose: () => {
            _loginUrl && window.location.replace(_loginUrl);
          },
        });
      } else if (code === 5403) {
        Notification.notify({
          title: "error",
          type: "error",
          message: "没有权限",
        });
      } else {
        //console.error(err.response.data, "error");
        if (msg) {
          Notification.notify({
            title: "error",
            type: "error",
            message: msg,
          });
        } else {
          Notification.notify({
            title: "error",
            type: "error",
            message: err?.toString() ?? "error",
          });
          throw err;
        }
      }
    });
};
export { request as request };
