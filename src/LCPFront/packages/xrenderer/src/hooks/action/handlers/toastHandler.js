import { ElMessage } from "element-plus";
import { MethodExecutor } from "./MethodExecutor.js";

export default {
  options: null,
  handle(evt) {
    const { instance = {}, schema = {}, scopedData } = this.options ?? {};
    const {
      componentId,
      methodName,
      args = {},
      data = {},
      dataMergeMode = "merge",
      outputVar,
    } = schema;
    //针对目标的data属性做特殊处理
    const _args = MethodExecutor.dataMapping(args, scopedData, evt);
    const _data = MethodExecutor.dataMapping(data, scopedData, evt);

    if (
      typeof _args === "object" &&
      !Array.isArray(_args) &&
      _args !== null &&
      _args !== undefined
    ) {
      ElMessage({
        message: _args?.message,
        type: _args?.type,
      });
    } else {
      //弹出toast
      ElMessage({
        message: _args,
        type: "success",
      });
    }

    //直接返回
    //set evt outputVar
  },
};
