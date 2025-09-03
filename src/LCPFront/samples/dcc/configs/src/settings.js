//内核注册器
import { XRegister } from "@lcp/xrenderer";

//基本组件库
import XWidgets from "@lcp/xwidgets";
import "@lcp/xwidgets/src/style/index.scss";
import "@fortawesome/fontawesome-free/css/all.css";

//自定义内容
import pages from "./pages/index.js";
import widgets from "./widgets/index.js";
import funcs from "./funcs/index.js";
import actions from "./actions/index.js";
import apis from "./apis/index.js";

const settings = {
  install(app, options) {
    //基本组件库
    app.use(XWidgets);

    //注册各种自定义的插件
    XRegister.registPages(app, pages);
    XRegister.registWidgets(app, widgets);
    XRegister.registFunctions(funcs);
  },
};
export default settings;
