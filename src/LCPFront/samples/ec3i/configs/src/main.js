import { createApp } from "vue";
import App from "./App.vue";
// import './style.css'
import settings from "./settings.js";
// import BpmDesign from 'BpmDesign/index.js' 
// import BpmDesign from './widgets/BpmDesign/index.js' 

const app = createApp(App);
app.use(settings);
// app.use(BpmDesign); 

app.mount("#app");
