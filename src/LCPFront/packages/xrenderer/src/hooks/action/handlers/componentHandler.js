import { isReactive, toRaw, toRef, ref } from "vue";
import { MethodExecutor } from "./MethodExecutor.js";
import { TypeChecker } from "../../../utils/index.js";

export default {
  options: null,
  setOutputVar(result, schema, evt) {
    const { outputVar } = schema;
    if (TypeChecker.isPromise(result)) {
      return result.then((_d) => {
        if (outputVar) {
          evt.data[outputVar] = _d;
        }
        return _d;
      });
    } else {
      if (outputVar) {
        evt.data[outputVar] = result;
      }
      return result;
    }
  },
  handle(evt) {
    const {
      instance = {},
      schema = {},
      scopedData,
      refSelfNamespace, //当前命名空间
    } = this.options ?? {};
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

    //直接返回
    const result = MethodExecutor.exec(
      instance,
      componentId,
      refSelfNamespace.value,
      methodName,
      _args,
      _data,
      dataMergeMode,
      outputVar
    );

    //set evt outputVar
    //目前已知的方法只有submit和ajax为异步方法这两个方法都有单独处理
    //作为同步方法这样处理没什么问题
    //reload方法可能需要特别处理一下
    // if (outputVar) {
    //   evt.data[outputVar] = result;
    // }

    // return result;

    return this.setOutputVar(result, schema, evt);
  },
};
