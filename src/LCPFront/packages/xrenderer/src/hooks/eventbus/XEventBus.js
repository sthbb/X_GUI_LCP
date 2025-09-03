import { useEventBus } from "@vueuse/core";
/**
 * @class XEventBus
 * Listeners registered inside of components setup will be unregistered
 * automatically when the component gets unmounted.
 * 组件卸载会自动解除订阅
 */
export class XEventBus {
  static get bus() {
    if (!window._xeventbus) {
      window._xeventbus = useEventBus("_broadcast_");
    }
    return window._xeventbus;
  }
  static emit(p) {
    XEventBus.bus.emit(p);
  }
  static on(action) {
    return XEventBus.bus.on((p) => {
      action?.(p);
    });
  }

  static send(_type, _msg) {
    const channel = useEventBus(_type);
    channel.emit(_msg);
  }

  static subcribe(_type, _callback) {
    if (_callback === null || _callback === undefined) {
      throw new Error("_callback can not be null or undefined");
    }
    const channel = useEventBus(_type);
    return channel.on((_data) => {
      return _callback(_data);
    });
  }
}
