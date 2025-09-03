import { createApp } from "vue";
import App from "./App.vue";
import settings from "./settings.js";

// import { createI18n } from "vue-i18n";

// import ElementPlus from "element-plus";
// import "element-plus/dist/index.css";
// import "./styles/style.css";
// import App from "./App.vue";
// import * as ElementPlusIconsVue from "@element-plus/icons-vue";

// const i18n = createI18n({
//   legacy: false,
//   //allowComposition: true,
//   fallbackLocale: "en",
//   locale: "ja",
//   messages: {
//     en: {
//       headbar_title: "abcde",
//     },
//     ja: {
//       headbar_title: "こんにちは、世界",
//     },
//   },
// });

// const app = createApp(App);

// app.use(ElementPlus);
// app.use(i18n);

// for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
//   app.component(key, component);
// }

const app = createApp(App);
app.use(settings);
app.mount("#app");
