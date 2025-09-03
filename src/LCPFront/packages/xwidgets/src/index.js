import ElementPlus from "element-plus";

import VXETable from "vxe-table";

import "./style/index.scss";

import icons from "./icons";
import { router, emptyRouter } from "@/widgets/base/routerApp/src/router.js";
import widgets, { components } from "@/widgets";
import { Hooks } from "@lcp/xrenderer";

import { XConfigProvider } from "@/providers";
import * as Registers from "@/registers";
import * as Definitions from "@/registers/definitions";
import * as Utils from "@/utils";

export { XConfigProvider };
export { Registers };
export { Definitions };
export { components };
export { Utils };

const { I18n, WidgetSwaggerApi } = Hooks;

//导出router
export { router as router };
//指定一个全局的router
window._router = router;
//enableRouter,_router 来自 options
//插件安装
export default {
  install(app, options = {}) {
    console.log("regist2....................");
    //解析选项参数
    const {
      autoUseElementPlus = true,
      autoUseVXETable = true,
      autoUseElementPlusIcon = true,
      autoUseRouter = "auto", //auto | empty | none
      autoSetupI18n = true,
      router: _router = null,
      i18nApi = I18n.DEFAULT_I18N_API, //i18n多国语言的接口地址
      swaggerApi = WidgetSwaggerApi.DEFAULT_SWAGGER_API, //swagger接口的地址
    } = options;

    if (autoUseElementPlus) {
      app.use(ElementPlus);
    }
    if (autoUseVXETable) {
      app.use(VXETable);
    }
    if (autoUseElementPlusIcon) {
      app.use(icons);
    }

    //是否启用路由
    if (autoUseRouter === "auto") {
      app.use(_router ?? router);
    } else if (autoUseRouter === "empty") {
      //空路由消除警告
      app.use(emptyRouter);
    } else {
      //none
    }

    //组件库
    app.use(widgets);

    //注入配置项
    I18n.provideI18nApi(app, i18nApi);
    WidgetSwaggerApi.provideSwaggerApi(app, swaggerApi);

    //是否自动安装I18n
    if (autoSetupI18n) {
      // 安装i18n
      const i18n = I18n.setupI18n({
        i18nApi: i18nApi,
      });
      app.use(i18n);
    }
  },
};
