import { ElMessageBox } from "element-plus";
import { MethodExecutor } from "../handlers/MethodExecutor.js";

export class XConfirm {
  static async message(_msg, scopedData, instance, evt) {
    return new Promise((resolve, reject) => {
      const { appContext } = instance;
      const { message = "" } = _msg ?? {};
      const _message = MethodExecutor.render(message, scopedData, evt);
      ElMessageBox.confirm(
        _message,
        "Warning",
        {
          // confirmButtonText: "OK",
          // cancelButtonText: "Cancel",
          type: "warning",
        },
        appContext
      )
        .then(() => {
          resolve(true);
        })
        .catch(() => {
          resolve(false);
        });
    });
  }
}
