import { inject } from "vue";
import {
  SIGNAL_R_KEY,
  //SIGNAL_R_BUS_KEY
} from "./SignalRKeys.js";

/**
 * @class SignalR
 * SignalR的hooks
 */
export class SignalR {
  /**
   * 使用 useSignalR
   * @returns
   */
  static useSignalR() {
    const signalr = inject(SIGNAL_R_KEY, () => undefined,true);
    //检测空
    if (signalr === null || signalr === undefined) {
      const noSetup = (...p) => {
        throw new Error("signlar 信道尚未安装,请先安装");
      };
      return {
        invokeMethod: noSetup,
        startServiceMonitorListener: noSetup,
        stopServiceMonitorListener: noSetup,
        on: noSetup,
      };
    }
    return {
      invokeMethod: signalr.invokeMethod.bind(signalr),
      startServiceMonitorListener:
        signalr.startServiceMonitorListener.bind(signalr),
      stopServiceMonitorListener:
        signalr.stopServiceMonitorListener.bind(signalr),
      on: signalr.bus.on.bind(signalr.bus),
    };
  }
}
