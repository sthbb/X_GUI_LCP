import _ from "lodash-es";
import { ref, watch } from "vue";
import { XActionsExecutor } from "./action/XActionsExecutor.js";

/**
 *
 * WidgetAction
 */
export class WidgetAction {
  static useActionHandler(props, options = {}) {
    const _actionHandler = ref({ handle: () => {} });
    watch(
      () => JSON.stringify(props),
      (newVal) => {
        if (newVal === undefined || newVal === null) {
          return;
        }
        if (newVal.trim() === "") {
          return;
        }
        const schema = JSON.parse(newVal);
        if (schema === undefined || schema === null) {
          return;
        }

        //获取到 handlers
        const handlers = XActionsExecutor.getHandlers([schema], options);
        //执行器
        const executor = XActionsExecutor.getExecutor(handlers, options);
        _actionHandler.value = executor;
      },
      {
        immediate: true,
      }
    );

    return _actionHandler;
  }
}
