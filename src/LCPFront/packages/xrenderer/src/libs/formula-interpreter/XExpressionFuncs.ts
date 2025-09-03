import { FunctionMap } from "./types";

declare global {
  interface Window {
    _funcs: FunctionMap;
  }
}
if (!window._funcs) {
  window._funcs = {};
}

export class XExpressionFuncs {
  static set funcs(val: FunctionMap) {
    window._funcs = val;
  }
  static get funcs(): FunctionMap {
    return window._funcs;
  }
  static setFunc(k, v) {
    XExpressionFuncs.funcs[`fn${k}`] = v;
  }
  static getFuncs() {
    return XExpressionFuncs.funcs;
  }
}
