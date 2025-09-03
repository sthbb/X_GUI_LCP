import { ElMessageBox } from "element-plus";
import { MethodExecutor } from "../handlers/MethodExecutor.js";

export class XPrompt {
  static async message(_msg, scopedData, instance, evt) {
    return new Promise((resolve, reject) => {
      const { appContext } = instance;
      const { message = "", title = "", outputVar = undefined } = _msg ?? {};
      const _message = MethodExecutor.render(message, scopedData, evt);
      const _title = MethodExecutor.render(title, scopedData, evt);

      ElMessageBox.prompt(
        _message,
        _title,
        {
          inputValidator: (s) => {
            if (s === undefined || s === null || s.trim() === "") {
              return false;
            }
            return true;
          },
        },
        appContext
      )
        .then(({ value }) => {
          if (outputVar) {
            evt.data[outputVar] = value;
          }
          resolve(true);
        })
        .catch(() => {
          resolve(false);
        });
    });
  }
}
