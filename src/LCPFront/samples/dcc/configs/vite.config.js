import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  // //设置反向代理，跨域,启动websocket跨域支持
  // server: {
  //   proxy: {
  //     "/api": {
  //       target: "http://192.168.1.163:5009/",
  //       changeOrigin: true,
  //       ws: true,
  //     },
  //   },
  // },
});
