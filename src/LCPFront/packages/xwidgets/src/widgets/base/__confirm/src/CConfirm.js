import { ElMessageBox } from "element-plus";
import { Utils } from "@lcp/xrenderer";
const { Expression } = Utils;

class CConfirm {
  static useConfirm(refConfirm, scopedData, cb) {
    if (refConfirm.value) {
      const confirm = refConfirm.value;
      ElMessageBox.confirm(
        Expression.render(confirm.message ?? "", scopedData.value),
        "Warning",
        {
          // confirmButtonText: "OK",
          // cancelButtonText: "Cancel",
          type: "warning",
        }
      )
        .then(() => {
          cb();
        })
        .catch((err) => {
          console.log(err, "click cancel");
        });
    } else {
      cb();
    }
  }
}
export default CConfirm;
