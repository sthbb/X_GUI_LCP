import { XEventBus } from "./XEventBus.js";
import { XEvent } from "../event/XEvent.js";
export class XBroadCast {
  static sendBroadCast(p) {
    XEventBus.emit(p);
  }
  static registBroadCastReceiver(instance, props, scopedData) {
    return XEventBus.on((p) => {
      const { eventName, srcData } = p;
      const actionsHandler = XEvent.useEventHandler(props, eventName, {
        scopedData,
        instance: instance,
      });
      //这里需要添加evt参数
      actionsHandler.value.handle();
    });
  }
}
