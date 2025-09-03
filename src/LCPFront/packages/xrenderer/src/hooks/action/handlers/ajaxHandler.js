import { isReactive, toRaw, toRef, ref } from "vue";
import { Api } from "../../api/Api.js";
import { request, Expression } from "@/utils/index.js";
import { MethodExecutor } from "./MethodExecutor.js";

export default {
  options: null,
  handle(evt) {
    const {
      schema: { api = {}, outputVar },
      scopedData,
    } = this.options;
    console.log(evt, "ajaxHandle");
    //针对目标的url和data属性做特殊处理
    const { url: rawUrl, reqData: templateReqData } = api;
    const _url = MethodExecutor.dataMapping(rawUrl, scopedData, evt);

    const _reqData = MethodExecutor.dataMapping(
      templateReqData,
      scopedData,
      evt
    );

    //返回当前请求的p-promise
    return request({ ...api, url: _url, reqData: _reqData }).then((data) => {
      if (outputVar) {
        evt.data[outputVar] = data;
      }
      return data;
    });
  },
};
