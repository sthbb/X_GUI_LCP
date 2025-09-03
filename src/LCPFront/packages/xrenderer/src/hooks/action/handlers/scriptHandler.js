import { XActionsExecutor } from "../XActionsExecutor.js";
import { MethodExecutor } from "./MethodExecutor.js";
// import { Expression, TypeChecker } from "@/utils/index.js";

const AsyncFunction = Object.getPrototypeOf(async function () {}).constructor;

const str2AsyncFunction = function (contents, ...args) {
  try {
    let fn = new AsyncFunction(...args, contents);
    return fn;
  } catch (e) {
    console.warn(e);
    return null;
  }
};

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
    // const _args = MethodExecutor.dataMapping(args, scopedData, evt);
    // const _data = MethodExecutor.dataMapping(data, scopedData, evt);

    const scriptStrFunc = args.script;
    const fn = str2AsyncFunction(
      scriptStrFunc,
      "context",
      "dataMapping",
      "evaluate",
      "doAction",
      "setData",
      "stopAfter",
      "evt"
    );

    //脚本语法错误未顺利生成执行函数
    if (fn === null || fn === undefined) {
      console.log(scriptStrFunc, "脚本");
      throw new Error("脚本语法错误,请借助IDE工具仔细检查");
    }

    //执行环境
    const executeEnv = {};
    //执行动作的上下文组件
    const context = instance;
    //映射方法
    const dataMapping = (tplData) => {
      return MethodExecutor.dataMapping(tplData, scopedData, evt);
    };
    //执行条件
    const evaluate = (expr) => {
      return MethodExecutor.evaluate(expr, scopedData, evt);
    };
    //执行动作
    const doAction = (_schema) => {
      const handlers = XActionsExecutor.getHandlers([_schema], this.options);
      const executer = XActionsExecutor.getExecutor(handlers, this.options);
      return executer.handle(evt);
    };
    //停止后续执行
    const stopAfter = () => {
      evt._shouldStopAfter_ = true;
    };
    //设置上下文数据
    const setData = (k, v) => {
      evt.data[k] = v;
    };
    //execute script 执行脚本
    const result = fn.call(
      executeEnv,
      context,
      dataMapping,
      evaluate,
      doAction,
      setData,
      stopAfter,
      evt
    );

    //设置输出变量
    if (outputVar) {
      if (TypeChecker.isPromise(result)) {
        return result.then((r) => {
          evt.data[outputVar] = r;
        });
      } else {
        evt.data[outputVar] = result;
        return result;
      }
    } else {
      return result;
    }
  },
};
