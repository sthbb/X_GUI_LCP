import { toRef } from "vue";
import { XActionsExecutor } from "../action/XActionsExecutor.js";

/**
 *
 * XEvent
 */

export class XEvent {
  static useEventHandler(props, eventName, options = {}) {
    //事件
    const refEvents = toRef(props, "events", {});

    //点击事件
    const refEventSchema = toRef(refEvents.value, eventName, {});
    const refEventActions = toRef(refEventSchema.value, "actions", []);
    const refEventExecutor = XActionsExecutor.useActionsExecutor(
      refEventActions,
      options
    );

    return refEventExecutor;
  }
}
