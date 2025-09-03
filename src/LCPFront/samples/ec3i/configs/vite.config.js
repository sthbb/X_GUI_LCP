import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import { resolve } from "path";

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  //设置反向代理，跨域
  server: {
    fs: {
      strict: false,
    },
    // host: '0.0.0.0',//设置地址：http://localhost
    //port: 4500, // 设置服务启动端口号
    // open: true, // 设置服务启动时是否自动打开浏览器
    // cors: true, // 允许跨域
    proxy: {
      "/api": {
        // target: "http://192.168.1.163:5001/", //代理的地址 V2
        // target: "http://192.168.1.163:5009/", // V3
        target: "http://192.168.1.163:5009/", //
        // target: "http://localhost:5006/", //
        changeOrigin: true,
        //rewrite: (path) => path.replace(/^\/api/, '')//这里的/需要转义
        //rewrite: (path) => path.replace(/^\/api\//, '/newapi/new')//这里的/需要转义
        rewrite: (path) => path.replace(/^\/api\//, "/api/"), //这里的/需要转义
      },
      "/signalr": {
        target: "http://192.168.1.163:5009/", // V3
        changeOrigin: true,
        ws: true,
      },
    },
  },
  resolve: {
    alias: {
      "@": resolve(__dirname, "./src"),
      // "@codemirror": resolve(__dirname, "node_modules/@codemirror"),
      // "@lezer": resolve(__dirname, "node_modules/@lezer"),
      //"#": resolve(__dirname, "../../../packages/BPMDesign/packages"),
    },
  },
});
