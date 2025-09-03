import { createApp } from 'vue'
import { createPinia } from 'pinia'

import ElementPlus from 'element-plus'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import 'element-plus/dist/index.css'
import VXETable from 'vxe-table'
import 'vxe-table/lib/style.css'
import 'normalize.css/normalize.css' // A modern alternative to CSS resets
import '@/styles/index.scss' // global css
import languageSetting from './utils/languageSetting'
import i18n from './utils/i18n'
import api from './apis'
import localData from './utils/localData'
import {provideNames,resCode} from './common'

import App from './App.vue'
import router from './router'
languageSetting.lang.setLanguage('zh_CN');//默认中文
const app = createApp(App)
app.use(ElementPlus)
//加载elementPlus图标
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
    app.component(key, component)
}
//刷新时读取会话存储中的路由表
let user = localData.user.get();
if (user && user.router) {
    router.refreshRouter(user.router)
}

app.use(i18n);
app.use(VXETable)
app.use(createPinia())
app.use(router)
//将api注入全局
app.provide(provideNames.apiName,api)
//将storage注入全局
app.provide(provideNames.storageName,localData)
//将响应code注入全局
app.provide(provideNames.resCodeName,resCode)

app.mount('#app')
