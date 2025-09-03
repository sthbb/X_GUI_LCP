import { useEventBus } from "@vueuse/core";
/**
 * @class SEventBus
 * Listeners registered inside of components setup will be unregistered
 * automatically when the component gets unmounted.
 * 组件卸载会自动解除订阅
 */
export class SEventBus {
  static _bus = useEventBus("_signalr_");
  static bus = {
    emit: (k, v) => {
      const msg = { k: k, v: v };
      return SEventBus._bus.emit(msg);
    },
    on: (k, action) => {
      return SEventBus._bus.on((msg) => {
        const { k: _k, v: v } = msg;
        if (k === _k) {
          action?.(v);
        }
      });
    },
  };

  
  // static emit(k, p) {
  //   const msg = { k: k, p: p };
  //   SEventBus.bus.emit(msg);
  // }
  // static on(k, action) {
  //   return SEventBus.bus.on((msg) => {
  //     const { k: _k, p: p } = msg;
  //     if (k === _k) {
  //       action?.(p);
  //     }
  //   });
  // }
}
