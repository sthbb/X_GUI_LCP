import { FilterMap } from "./types";

declare global {
  interface Window {
    _filters: FilterMap;
  }
}
if (!window._filters) {
  window._filters = {};
}

export class XExpressionFilters {
  static set filters(val: FilterMap) {
    window._filters = val;
  }
  static get filters(): FilterMap {
    return window._filters;
  }
  static setFilter(k, v) {
    XExpressionFilters.filters[k] = v;
  }
  static getFilters() {
    return XExpressionFilters.filters;
  }
}
