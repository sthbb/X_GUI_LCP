import { XUIAnnounce } from "./XUIAnnounce.js";
import { XExpressionFuncs } from "@/libs/formula-interpreter/XExpressionFuncs.ts";
import { XExpressionFilters } from "@/libs/formula-interpreter/XExpressionFilters.ts";
import { XActionHandlers } from "../hooks/action/XActionHandlers.js";
import { XApiImpls } from "../hooks/api/XApiImpls.js";

import {
  registerFunction as _registerFunction,
  registerFilter as _registerFilter,
} from "../libs/formula-interpreter/index.ts";

//map转换为object
const map2Object = (map) => {
  const obj = Array.from(map).reduce((obj, [key, value]) => {
    obj[key] = value;
    return obj;
  }, {});

  return obj;
};

/**
 * 每个
 */
const each = (obj, cb) => {
  if (obj === null || obj === undefined) {
    throw new Error("items can not be null");
  }
  if (typeof obj === "object" && !Array.isArray(obj)) {
    //回调
    for (const key in obj) {
      if (Object.hasOwnProperty.call(obj, key)) {
        const propValue = obj[key];
        cb(key, propValue);
      }
    }
  } else {
    throw new Error("not support data type");
  }
};

/**
 *
 * @class XRegister
 * 注册中心负责所有自定义组件的注册
 *
 */
class XRegister {
  static registWidget(app, key, widget) {
    if (!XUIAnnounce.hasWidget(key)) {
      XUIAnnounce.setWidget(key, widget);
    }
    app.component(key, widget);
  }
  static registWidgets(app, widgets) {
    each(widgets, (k, v) => {
      XRegister.registWidget(app, k, v);
    });
  }
  static getWidgets() {
    return map2Object(XUIAnnounce.getWidgets());
  }

  static registPage(app, key, page) {
    if (!XUIAnnounce.hasPage(key)) {
      XUIAnnounce.setPage(key, page);
    }
    app.component(key, page);
  }
  static registPages(app, pages) {
    each(pages, (k, v) => {
      XRegister.registPage(app, k, v);
    });
  }
  static getPages() {
    return map2Object(XUIAnnounce.getPages());
  }

  static registAction(actionType, handler) {
    XActionHandlers.registHandler(actionType, handler);
  }
  static registActions(actions) {
    each(actions, (k, v) => {
      XRegister.registAction(k, v);
    });
  }

  static registFunction(key, func) {
    //_registerFunction(key, func);
    XExpressionFuncs.setFunc(key, func);
  }
  static registFunctions(funcs) {
    each(funcs, (k, v) => {
      XRegister.registFunction(k, v);
    });
  }

  static registFilter(key, filter) {
    //_registerFilter(key, filter);
    XExpressionFilters.setFilter(key, filter);
  }
  static registFilters(filters) {
    each(filters, (k, v) => {
      XRegister.registFilter(k, v);
    });
  }

  static registApiImpl(atype, apiImpl) {
    XApiImpls.registApiImpl(atype, apiImpl);
  }
  static registApiImpls(apis) {
    each(apis, (k, v) => {
      XRegister.registApiImpl(k, v);
    });
  }
}

export default XRegister;
