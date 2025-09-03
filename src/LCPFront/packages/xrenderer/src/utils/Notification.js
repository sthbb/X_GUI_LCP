import { ElNotification } from "element-plus";

//zIndex
const zIndex = 9000;
//duration
const duration = 0;

export class Notification {
  static notify(props) {
    return ElNotification({
      zIndex: zIndex,
      //duration: duration,
      type: "info", //default 默认
      appendTo: window.document.body,
      ...props,
    });
  }
}
