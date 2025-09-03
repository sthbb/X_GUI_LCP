import { nextTick } from "vue";
import { WidgetCenter } from "../WidgetCenter.js";
import { WidgetNameSpace } from "../WidgetNameSpace.js";
import { TypeChecker, Notification } from "@/utils/index.js";
import { MethodExecutor } from "./handlers/MethodExecutor.js";

//action执行拦截器
export class XActionInterceptor {
  static _executeAfterActionHandle(
    result,
    evt,
    refSelfNamespace,
    schema,
    instance,
    scopedData
  ) {
    //_selfNamespace
    const _selfNamespace = refSelfNamespace.value;
    //_executeClose
    const _executeClose = () => {
      if (typeof schema.close === "string" && schema.close) {
        const closeIdList = schema.close.split(",");
        nextTick(() => {
          for (const id of closeIdList) {
            const _nameSpaceId = WidgetNameSpace.getNamespaceComponentId(
              id,
              _selfNamespace
            );
            WidgetCenter.execute(_nameSpaceId, "close", undefined); //无参数
          }
        });
      } else if (typeof schema.close === "boolean" && schema.close) {
        console.log(instance, "_instance");
        instance.exposed?.closeParentDialog?.();
      }
    };

    //_executeReload
    const _executeReload = () => {
      if (schema.reload) {
        const reloadIdList = schema.reload.split(",");
        nextTick(() => {
          for (const id of reloadIdList) {
            const _nameSpaceId = WidgetNameSpace.getNamespaceComponentId(
              id,
              _selfNamespace
            );
            WidgetCenter.execute(_nameSpaceId, "reload", undefined); //无参数
          }
        });
      }
    };

    //_executeFeedback
    const _executeFeedback = () => {
      if (schema.feedback && typeof schema.feedback === "string") {
        Notification.notify({
          message: schema.feedback ?? "",
        });
      } else if (schema.feedback && typeof schema.feedback === "object") {
        Notification.notify({
          ...schema.feedback,
        });
      }
    };

    //_executeMessage
    const _executeMessage = () => {
      //直接弹出提示框
      if (schema.message && typeof schema.message === "string") {
        const _message = MethodExecutor.render(
          schema.message ?? "",
          scopedData,
          evt
        );
        Notification.notify({
          message: _message,
        });
      }
      //弹出正确提示框
      else if (
        schema.message &&
        typeof schema.message === "object" &&
        schema.message.success &&
        typeof schema.message.success === "string"
      ) {
        //成功的code
        if (result?.code >= 2000 && result?.code < 3000) {
          const _message = MethodExecutor.render(
            schema.message.success ?? "",
            scopedData,
            evt
          );
          Notification.notify({
            type: "success",
            message: _message,
          });
        }
      }
      //弹出错误提示框(业务错误)
      else if (
        schema.message &&
        typeof schema.message === "object" &&
        schema.message.failed &&
        typeof schema.message.failed === "string"
      ) {
        //错误的code(业务错误)
        if (!(result?.code >= 2000 && result?.code < 3000)) {
          const _message = MethodExecutor.render(
            schema.message.success ?? "",
            scopedData,
            evt
          );
          Notification.notify({
            type: "warning",
            message: _message,
          });
        }
      }
      //弹出完全自定义提示框
      else if (schema.message && typeof schema.message === "object") {
        const _message = MethodExecutor.dataMapping(
          schema.message ?? {},
          scopedData,
          evt
        );
        //是否真正弹出对话框
        if (_message.visible ?? true) {
          Notification.notify({
            ..._message,
          });
        }
      }
      //暂未列出的选项
      else {
        //not impl - 未实现
      }
    };

    //_executeAll
    const _executeAll = () => {
      _executeClose();
      _executeReload();
      _executeFeedback();
      _executeMessage();
    };

    //根据actionType选择后续是否执行的执行策略
    const _switchActionTypeStrategy = (r) => {
      if (schema.actionType === "ajax") {
        //ajax结果返回为真的时候执行失败的时候不执行
        // if (r instanceof Error) {
        //   //执行异常
        //   _executeFeedback();
        //   _executeMessage();
        // } else {
        //   if (r?.code === 0) {
        //     //0代表成功
        //     _executeAll();
        //   } else {
        //     _executeFeedback();
        //     _executeMessage();
        //   }
        // }
        if (r instanceof Error) {
          //执行异常
          _executeFeedback();
          _executeMessage();
        } else {
          _executeAll();
        }
      } else if (schema.actionType === "submit") {
        //仅仅提交方法返回true时执行
        if (r instanceof Error) {
          //执行异常
          _executeFeedback();
          _executeMessage();
        } else {
          if (r) {
            _executeAll();
          } else {
            _executeFeedback();
            _executeMessage();
          }
        }
      } else {
        if (r instanceof Error) {
          //执行异常
          _executeFeedback();
          _executeMessage();
        } else {
          _executeAll();
        }
      }
    };

    console.log(result, "action_result...........");
    if (TypeChecker.isPromise(result)) {
      result
        .then((res) => {
          _switchActionTypeStrategy(res);
        })
        .catch((err) => {
          _switchActionTypeStrategy(err);
        });
    } else {
      _switchActionTypeStrategy(result);
    }
  }
}
