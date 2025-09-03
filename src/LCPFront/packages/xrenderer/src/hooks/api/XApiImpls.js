import RestfulApi from "./restful";
import SQLApi from "./sql";

/**
 * @class XApiImpls
 */
export class XApiImpls {
  // apiImpl的映射map
  static apiImplMap = new Map();
  //注册api
  static registApiImpl(atype, apiImpl) {
    XApiImpls.apiImplMap.set(atype, apiImpl);
  }

  //注册所有的api实现
  static registApiImpls() {
    console.log("注册所有默认的api实现XApiImpls");
    XApiImpls.registApiImpl("restful", RestfulApi);
    XApiImpls.registApiImpl("sql", SQLApi);
  }

  //是否有对应Api的实现
  static hasApiImpl(atype) {
    return XApiImpls.apiImplMap.has(atype);
  }

  //获取对应的api实现
  static getApiImpl(atype) {
    return XApiImpls.apiImplMap.get(atype);
  }
}

//api实现注册器
XApiImpls.registApiImpls(); //注册所有的事件处理器
