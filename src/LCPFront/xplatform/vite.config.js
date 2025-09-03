
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import {resolve} from "path"

export default defineConfig({
  plugins: [vue()],
  build:{
    outDir:'../../LCPBack/XPlatform/publish/www/XPlatform'
  },
  resolve:{
    alias:[
      {
        find:'@',
        replacement:resolve(__dirname,"src"),
      },
      {
        find:'comps',
        replacement:resolve(__dirname,"src/components"),
      },
      {
        find:'apis',
        replacement:resolve(__dirname,"src/apis"),
      },
      /**
       * 去除警告提示
       * You are running the esm-bundler build of vue-i18n. It is recommended to configure your bundler to explicitly replace feature flag globals with boolean literals to get proper tree-shaking in the final bundle.
       * initFeatureFlags @ vue-i18n.esm-bundler.js:39
       */
      {  
        find: "vue-i18n",
        replacement: "vue-i18n/dist/vue-i18n.cjs.js",
      },
    ],
    /**
     * 增加后缀名识别
     */
    extensions:['.vue','.js','.json']
  },
  //配置服务代理
  server:{
    proxy:{
      "/api":{
        target:"http://127.0.0.1:5097/",
        changeOrigin:true,
        // rewrite:(path)=>path.replace(/^\/api/,''),
      }
    }
  }
})
