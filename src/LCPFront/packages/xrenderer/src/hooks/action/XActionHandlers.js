import componentHandler from "./handlers/componentHandler.js";
import dialogHandler from "./handlers/dialogHandler.js";
import submitHandler from "./handlers/submitHandler.js";
import ajaxHandler from "./handlers/ajaxHandler.js";
import broadcastHandler from "./handlers/broadcastHandler.js";
import closeDialogHandler from "./handlers/closeDialogHandler.js";
import resetHandler from "./handlers/resetHandler.js";
import toastHandler from "./handlers/toastHandler.js";
import scriptHandler from "./handlers/scriptHandler.js";
import linkHandler from "./handlers/linkHandler.js";
import promptHandler from "./handlers/promptHandler.js";

/**
 * @class 事件处理器
 */
export class XActionHandlers {
  static actionHandlerMap = new Map();

  static registHandler(actionType, handler) {
    XActionHandlers.actionHandlerMap.set(actionType, handler);
  }

  static getHandler(actionType) {
    if (XActionHandlers.actionHandlerMap.has(actionType)) {
      return XActionHandlers.actionHandlerMap.get(actionType);
    }
    return (...p) => {
      console.log("no actionType matched !");
    };
  }

  //注册所有的actionHandlers
  static registActionHandlers() {
    console.log("注册所有的默认actionHandlers");
    XActionHandlers.registHandler("component", componentHandler);
    XActionHandlers.registHandler("dialog", dialogHandler);
    XActionHandlers.registHandler("submit", submitHandler);
    XActionHandlers.registHandler("ajax", ajaxHandler);
    XActionHandlers.registHandler("broadcast", broadcastHandler);
    XActionHandlers.registHandler("closeDialog", closeDialogHandler);
    XActionHandlers.registHandler("reset", resetHandler);
    XActionHandlers.registHandler("toast", toastHandler);
    XActionHandlers.registHandler("script", scriptHandler);
    XActionHandlers.registHandler("link", linkHandler);
    XActionHandlers.registHandler("prompt", promptHandler);
  }
}

XActionHandlers.registActionHandlers(); //注册所有的事件处理器
