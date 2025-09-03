import { createApp } from "vue";
import App from "./App.vue";
import settings from "./settings.js";

const app = createApp(App);
app.use(settings);
app.mount("#app");
