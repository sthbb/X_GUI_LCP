import { isReactive, toRaw, toRef, ref } from "vue";
import { Api } from "../../api/Api.js";
import { request, Expression } from "@/utils/index.js";
import { MethodExecutor } from "./MethodExecutor.js";
import { ElMessage, ElMessageBox } from "element-plus";

export default {
  options: null,
  handle(evt) {
    const {
      schema: { api = {}, outputVar },
      scopedData,
    } = this.options;

    ElMessageBox.prompt("Please input your e-mail", "Tip", {
      confirmButtonText: "OK",
      cancelButtonText: "Cancel",
      inputErrorMessage: "Invalid Email",
    });
  },
};
