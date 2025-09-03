import { createApp } from "vue";
import App from "./App.vue";
// import './style.css'
import settings from "./settings.js";
// import bpmDesign from 'bpmdesign/index.js' 
// import bpmDesign from './widgets/BPMDesign/index.js' 

const app = createApp(App);
app.use(settings);
// app.use(bpmDesign); 

app.mount("#app");
