import { ref, unref } from "vue";
import { XApiImpls } from "./XApiImpls.js";
import { WidgetRenderMode } from "../WidgetRenderMode.js"; //渲染模式

/**
 * {
      status: 0,
      msg: "",
      data: [],
    }
 */
export class Api {
  static useApi(refApi, scopedData, options = {}, events = {}) {
    //RenderMode
    const renderMode = WidgetRenderMode.useMode(); // run | design
    Object.assign(options, { renderMode });

    //组件是否可见
    const isVisible = unref(options?.refVisible) ?? true

    //默认值
    const defaultValue = unref(options?.refDefaultValue);
    //apif返回的可变结果和可以使用的功能函数
    const apiResult = {
      data: ref(defaultValue), //返回的数据
      loading: ref(false), //数据获取中
      p: ref(Promise.resolve({})), //当前请求的p-promise
      methods: {
        forceRefresh: ref(() => {}), //强制刷新数据的方法
        pauseRefresh: ref(() => {}), //停止数据刷新的方法
        resumeRefresh: ref(() => {}), //恢复数据刷新的方法
        unuse: ref(() => {}), //卸载api
      },
    };

    //当组件不可见时候, 设置不调用接口
    if(!isVisible){
      apiResult.data.value = defaultValue
      return apiResult;
    }
    //若未配置api项
    //则直接返回
    if (refApi.value === null || refApi.value === undefined) {
      console.warn("未设置数据源");
      apiResult.data.value = defaultValue;
      return apiResult;
    }

    //如果是静态则直接返回静态配置的数据
    if (refApi.value.atype === "static") {
      //配置静态数据
      apiResult.data.value = refApi.value.staticData ?? defaultValue;
      return apiResult;
    }

    //若不包含则抛出异常直接返回
    if (!XApiImpls.hasApiImpl(refApi.value.atype)) {
      throw new Error(`unsupported atype: ${refApi.value.atype}`);
    }

    //找到对应的api类型实现
    const _impls = XApiImpls.getApiImpl(refApi.value.atype);
    new _impls(refApi, scopedData, apiResult, options, events).useApiImpl();
    return apiResult;
  }
}
