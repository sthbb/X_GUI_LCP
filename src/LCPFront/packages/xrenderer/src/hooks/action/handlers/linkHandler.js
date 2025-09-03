import { isReactive, toRaw, toRef, ref } from "vue";
import { Api } from "../../api/Api.js";
import { request, Expression } from "@/utils/index.js";
import { MethodExecutor } from "./MethodExecutor.js";

export default {
  options: null,
  handle(evt) {
    const {
      instance = {},
      schema = {},
      scopedData,
      refSelfNamespace, //当前命名空间
      router, //路由
    } = this.options ?? {};
    const {
      componentId,
      methodName,
      args = {},
      data = {},
      dataMergeMode = "merge",
      outputVar,
    } = schema;
    //针对目标的data属性做特殊处理
    console.log(args, "args");
    if (args?.href) {
      const _args = MethodExecutor.dataMapping(args, scopedData, evt);
      console.log(_args, "链接跳转");
      router.push({
        path: _args.href,
        query: _args?.query,
      });
    } else {
      console.error("请指定需要跳转的链接地址");
    }
  },
};
