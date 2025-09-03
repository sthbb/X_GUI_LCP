import { createApp } from "vue";
import "./style.css";
import App from "./App.vue";
import ElementPlus from "element-plus";
import "element-plus/dist/index.css";
import "@fortawesome/fontawesome-free/css/all.css";
import * as ElementPlusIconsVue from "@element-plus/icons-vue";

import { Hooks } from "@lcp/xrenderer";

const { SignalRSetup } = Hooks;

const app = createApp(App);
app.use(ElementPlus);
app.use(SignalRSetup);
//加载elementPlus图标
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component);
}
app.mount("#app");
