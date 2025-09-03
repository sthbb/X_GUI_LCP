import { ElNotification } from "element-plus";

class CNotification {
  //错误提示
  static openFailed(msg) {
    ElNotification({
      title: "Error",
      message: msg,
      type: "error",
    });
  }
  //警告提示
  static openWarning(msg) {
    ElNotification({
      title: "Warning",
      message: msg,
      type: "warning",
    });
  }
  //成功提示
  static openSuccess(msg) {
    ElNotification({
      title: "Success",
      message: msg,
      type: "success",
    });
  }
  //执行成功提示
  static execSuccess() {
    ElNotification({
      title: "Success",
      message: "执行成功",
      type: "success",
    });
  }
}

export default CNotification;
