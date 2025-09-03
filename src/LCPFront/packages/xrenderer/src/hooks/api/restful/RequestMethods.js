import _ from "lodash-es";
import { request, Expression } from "../../../utils/index.js";
import { ResponseMethods } from "./ResponseMethods.js";

//延迟时间
const DEBOUNCE_TIME = 300;
const DEBOUNCE_SIGN = "$$__$$debounce$$__$$"; //防抖标志

/**
 * @class 请求方法
 */
export class RequestMethods {
  //响应数据处理器
  responseMethods = null;
  constructor() {
    this.responseMethods = new ResponseMethods();
  }

  //防抖函数(不同的对象需要有不同的防抖实例)
  debounceRequest = _.debounce(request, DEBOUNCE_TIME, {
    leading: true,
    trailing: false,
  });
  //防抖函数包装器(不同的对象需要有不同的防抖实例)
  debounceRequestWrapper = (...p) =>
    new Promise((resolve, reject) => {
      //检测返回值
      const result = this.debounceRequest(...p);
      if (result !== null && result !== undefined) {
        //返回promise说明真正调用了
        resolve(result);
      } else {
        //返回空说明函数并未被真正调用
        reject(DEBOUNCE_SIGN);
      }
    });

  //创建通用的请求包含防抖和不防抖
  makeGeneralRequest(reqApi) {
    if (reqApi?.debounce ?? false) {
      return this.debounceRequestWrapper;
    }
    return request;
  }

  //发起请求
  doRequest(_api, _scopedData, data, loading) {
    //请求用的reqApi
    const reqApi = _.cloneDeep(_api);
    //请求的reqScopedData
    const reqScopedData = _.cloneDeep(_scopedData);
    //URL做个替换
    reqApi.url = Expression.render(reqApi.url, reqScopedData);
    //做个模板替换
    reqApi.reqData = Expression.dataMapping(reqApi.reqData, reqScopedData);

    //创建通用的请求包含防抖和不防抖
    const generalRequest = this.makeGeneralRequest(reqApi);

    //修改loading状态
    loading.value = true;

    //发出请求
    return generalRequest(reqApi)
      .then((d) => {
        //处理返回data的格式问题
        data.value = this.responseMethods.handleRepData(d, reqApi);

        //修改loading状态
        loading.value = false;

        return d;
      })
      .catch((err) => {
        //这里可以用来弹出警告
        loading.value = false;

        //防抖标志中断后续执行
        if (err === DEBOUNCE_SIGN) {
          //防抖标志中断后续执行
          console.log("*触发防抖机制*");
        } else {
          throw err;
          //return err;
        }
      });
  }
}
