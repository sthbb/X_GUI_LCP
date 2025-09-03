import _ from "lodash-es";
import { ref, watch } from "vue";
import { XActionHandlers } from "./XActionHandlers.js";
import { XActionInterceptor } from "./XActionInterceptor.js";
import { Notification } from "@/utils/index.js";
import { MethodExecutor } from "./handlers/MethodExecutor.js";
import { XConfirm, XPrompt } from "./messages";
import { WidgetCenter } from "../WidgetCenter.js";

//空执行器
const NIL_EXECUTOR = {
  handle() {},
};
//动作执行器
export class XActionsExecutor {
  //讲actionJSON列表转换为handlers对象列表
  static getHandlers(handlersJSONList = [], options) {
    //执行顺序需要在这里控制
    const handlers = [];
    for (const handlerJSON of handlersJSONList) {
      const handler = _.cloneDeep(
        XActionHandlers.getHandler(handlerJSON?.actionType)
      );
      //注入配置选项
      handler.options = { ...options, schema: handlerJSON };

      handlers.push(handler);
    }
    return handlers;
  }
  //组装handlers对象列表,返回最终的执行器
  static getExecutor(handlers, options) {
    return {
      async handle(evt) {
        //执行顺序需要在这里控制
        for (const handler of handlers) {
          try {
            const { scopedData, instance, schema, refSelfNamespace } =
              handler.options;
            const {
              stopExpression = false,
              expression = true,
              stopAfterExpression = false,
              confirm = undefined,
              prompt = undefined,
              validate = undefined,
            } = schema;

            console.log(validate, "validate"); //验证功能
            console.log(scopedData, "scopedData");
            console.log(stopExpression, "stopExpression");
            console.log(expression, "expression");

            //已经声明了验证
            if (validate !== undefined && validate !== null) {
              //待验证的Id列表
              const _validateList = validate.split(",");
              try {
                //结果列表
                const promiseList = _validateList.map((v) =>
                  WidgetCenter.executeWithNameSpace(
                    v,
                    refSelfNamespace.value,
                    "validate",
                    {}
                  )
                );
                //结果
                const resultList = await Promise.allSettled(promiseList);
                for (const r of resultList) {
                  console.log(r, "_r");
                  if (
                    (r.status === "fulfilled" && r.value === false) ||
                    r.status === "rejected"
                  ) {
                    //任意一个验证失败则中断循环并直接返沪
                    return;
                  }
                }
              } catch (err) {
                //表单验证出错则输出错误并直接返回
                console.log(err, "err");
                return;
              }
            }

            //确认是否继续执行
            //确认框
            if (confirm) {
              const _cresult = await XConfirm.message(
                confirm,
                scopedData,
                instance,
                evt
              );
              if (!_cresult) {
                return;
              }
            }
            //带提示的确认框
            if (prompt) {
              const _presult = await XPrompt.message(
                prompt,
                scopedData,
                instance,
                evt
              );
              if (!_presult) {
                return;
              }
            }

            const shouldStop = MethodExecutor.evaluate(
              stopExpression,
              scopedData,
              evt
            );

            if (shouldStop) {
              console.warn(schema, "满足终止条件终止执行");
              return false;
            }

            const shouldExecute = MethodExecutor.evaluate(
              expression,
              scopedData,
              evt
            );

            if (!shouldExecute) {
              console.warn(schema, "执行条件不满足未执行");
              continue;
            }

            const result = await handler.handle(evt);
            if(schema.actionType === "submit"){
              scopedData.value.isValid = result
            }
            //每个handler执行后执行的一些方法
            XActionInterceptor._executeAfterActionHandle(
              result,
              evt,
              handler.options.refSelfNamespace,
              handler.options.schema,
              handler.options.instance,
              scopedData
            );

            //终止后续条执行可使用outputVar
            const shouldStopAfter = MethodExecutor.evaluate(
              stopAfterExpression,
              scopedData,
              evt
            );
            //一真则真
            if (shouldStopAfter || evt._shouldStopAfter_) {
              console.warn(schema, "满足终止后续条执行可使用outputVar");
              return false;
            }
          } catch (err) {
            //err
            console.error(err, "error");
            //执行异常直接弹出错误提示框,不进行后续提示处理
            Notification.notify({
              type: "error",
              title: "error",
              message: err?.toString() ?? "",
            });
            // XActionInterceptor._executeAfterActionHandle(
            //   err,
            //   evt,
            //   handler.options.refSelfNamespace,
            //   handler.options.schema,
            //   handler.options.instance
            // );
          }
        }
        //全部执行完毕后要做一些操作
        // console.log(options.cb, "cb1");
        // options?.cb?.();
      },
    };
  }

  /**
   * actions执行器
   * @param {*} refSchema
   * @returns
   */
  static useActionsExecutor(refSchema, options) {
    const _actionsExecutor = ref(null);

    watch(
      () => JSON.stringify(refSchema.value),
      (newVal) => {
        if (newVal === undefined || newVal === null) {
          _actionsExecutor.value = NIL_EXECUTOR;
          return;
        }
        if (newVal.trim() === "") {
          _actionsExecutor.value = NIL_EXECUTOR;
          return;
        }
        const schema = JSON.parse(newVal);
        if (schema === undefined || schema === null) {
          _actionsExecutor.value = NIL_EXECUTOR;
          return;
        }
        //处理器列表
        const handlersJSONList = [];
        if (!Array.isArray(schema)) {
          handlersJSONList.push(schema);
        } else {
          handlersJSONList.push(...schema);
        }
        const handlers = XActionsExecutor.getHandlers(
          handlersJSONList,
          options
        );
        const executor = XActionsExecutor.getExecutor(handlers, options);
        _actionsExecutor.value = executor;
      },
      {
        immediate: true,
      }
    );

    return _actionsExecutor;
  }
}
