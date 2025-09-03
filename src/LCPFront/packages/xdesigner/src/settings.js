//内核注册器
import { XRegister } from "@lcp/xrenderer";
import { Hooks } from "@lcp/xrenderer";

//import VueKonva from "vue-konva";

//基本组件库
import XWidgets from "@lcp/xwidgets";

//引入Bpmn组件
import "BpmDesign/style.css";
import BpmDesign from "BpmDesign/index.js";

import "@lcp/xwidgets/es/style.css";
// import "./styles/vxevar.css";
import "@fortawesome/fontawesome-free/css/all.css";

const {SignalRSetup}=Hooks;
//自定义内容
// import pages from "./pages/index.js";
// import widgets from "./widgets/index.js";
// import funcs from "./funcs/index.js";
// import actions from "./actions/index.js";
// import apis from "./apis/index.js";

const settings = {
  install(app, options) {
    //使用signalr插件
    app.use(SignalRSetup, options);

    //app.use(VueKonva);

    //基本组件库
    app.use(XWidgets, {
      autoUseRouter: "empty",
    });

    app.use(BpmDesign);

    console.log("xdesigner");

    //注册各种自定义的插件
    // XRegister.registPages(app, pages);
    // XRegister.registWidgets(app, widgets);
    // XRegister.registFunctions(funcs);
  },
};
export default settings;
