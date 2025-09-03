import {
  mergeScopedData,
  mergeScopedDataRefreshSub,
  overrideScopedData,
  overrideScopedDataRefreshSub,
  assignScopedData,
  assignScopedDataRefreshSub,
} from "@/utils/index.js";

/**
 * @class 组件的一些通用方法
 */
export class WidgetMethods {
  /**
   * 设置scopedData的hooks
   * 合并数据域
   */
  static useSetValue(data, dataMergeMode, scopedData) {
    //const data = data;
    const mode = dataMergeMode;
    if (mode === "merge") {
      //合并数据域
      scopedData.value = mergeScopedData(scopedData.value, data);
    } else if (mode === "override") {
      //重写数据域
      scopedData.value = overrideScopedData(scopedData.value, data);
    } else if (mode === "assign") {
      //assign数据域-后覆盖前
      scopedData.value = assignScopedData(scopedData.value, data);
    } else {
      throw new Error("the mode is not supported!");
    }
  }

  //弹出框相关的hooks
  //弹出框的栈,用来维护弹出框的层级关系,进行诸如全部关闭等和层级有关的弹出框操作
  static _dialogStack = [];
}
