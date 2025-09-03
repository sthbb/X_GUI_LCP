//内核注册器
import { XRegister, Hooks } from "@lcp/xrenderer";

//import VueKonva from "vue-konva";

//基本组件库
import XWidgets from "@lcp/xwidgets";

//引入Bpmn组件
import "BpmDesign/style.css";
import "@lcp/3dfmb/style.css";
import BpmDesign from "BpmDesign/index.js";

import "@lcp/xwidgets/es/style.css";

import "./styles/vxevar.css";
import "@fortawesome/fontawesome-free/css/all.css";

//自定义内容
import pages from "./pages/index.js";
import widgets from "./widgets/index.js";
import funcs from "./funcs/index.js";
// import actions from "./actions/index.js";
// import apis from "./apis/index.js";

const { SignalRSetup } = Hooks;

const settings = {
  install(app, options) {
    //使用signalr插件
    app.use(SignalRSetup, options);

    //app.use(VueKonva);

    //基本组件库
    app.use(XWidgets);

    app.use(BpmDesign);

    console.log("regist1....................");

    //注册各种自定义的插件
    XRegister.registPages(app, pages);
    XRegister.registWidgets(app, widgets);
    XRegister.registFunctions(funcs);
  },
};
export default settings;
