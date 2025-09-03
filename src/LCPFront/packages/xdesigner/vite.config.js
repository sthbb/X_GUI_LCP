import { defineConfig } from "vite";
import { resolve } from "path";
import vue from "@vitejs/plugin-vue";
import { nodeResolve } from "@rollup/plugin-node-resolve";

// https://vitejs.dev/config/
export default defineConfig({
  // 打包配置
  build: {
    lib: {
      entry: resolve(__dirname, "./src/index.js"), // 设置入口文件
      name: "vite-lib", // 起个名字，安装、引入用
      fileName: (format) => `vite-lib.${format}.js`, // 打包后的文件名
    },
    sourcemap: true, // 输出.map文件
    rollupOptions: {
      plugins: [nodeResolve()],
      // 确保外部化处理那些你不想打包进库的依赖
      external: [
        "vue",
        "@vueuse/core",
        "axios",
        "element-plus",
        "@element-plus/icons-vue",
        "lodash-es",
        "lodash-unified",
        "moment",
        "pinia",
        "tinycolor2",
        "universal-cookie",
        "uuid",
        "vue-i18n",
        "vue-router",
        "vue-types",
        "vxe-table",
        "xe-utils",

        "echarts",
        /^echarts.*/,
        "echarts-gl",
        "vue-echarts",
        /^vue-echarts.*/,

        "@lcp/xrenderer",
        /^@lcp\/xrenderer.*/,
        "@lcp/xwidgets",
        /^@lcp\/xwidgets.*/,

        "@codemirror/lang-javascript",
        "@codemirror/lang-json",
        "@codemirror/language",
        "@codemirror/lint",
        "@codemirror/state",
        "@codemirror/theme-one-dark",
        "@codemirror/view",
        "codemirror",
        "codemirror-json-schema",
        "vue-codemirror",
        "@lezer/common",
        "@floating-ui/dom",
        "jsonpath-plus",
        "vuedraggable",

        "plotly.js-dist-min",
        "@visactor/vchart",
        "@visactor/vtable",
        //"@lcp/theme-chalk"
        // "ant-design-vue"
      ],
      output: [
        {
          //打包格式
          format: "esm",
          //打包后文件名
          //entryFileNames: "[name].mjs",
          //让打包目录和我们目录对应
          preserveModules: true,
          preserveModulesRoot: "src",
          exports: "auto",
          //配置打包根目录
          dir: "./es",
          //改名,node_modules改名externals
          entryFileNames: (chunkInfo) => {
            if (chunkInfo.name.includes("node_modules")) {
              return (
                chunkInfo.name.replace("node_modules", "externals") + ".mjs"
              );
            }
            return "[name].mjs";
          },
        },
        {
          //input: ["./src/index.js"],
          // 在 UMD 构建模式下为这些外部化的依赖提供一个全局变量
          format: "esm",
          name: "vite-lib",
          entryFileNames: "vite-lib.es.js",
        },
        {
          //input: ["./src/index.js"],
          // 在 UMD 构建模式下为这些外部化的依赖提供一个全局变量
          format: "umd",
          name: "vite-lib",
          entryFileNames: "vite-lib.umd.js",
          globals: {
            vue: "Vue",
            // "ant-design-vue": "ant-design-vue",
          },
        },
      ],
    },
  },
  plugins: [vue()],
  //设置反向代理，跨域
  server: {
    // host: '0.0.0.0',//设置地址：http://localhost
    //port: 4500, // 设置服务启动端口号
    // open: true, // 设置服务启动时是否自动打开浏览器
    // cors: true, // 允许跨域
    proxy: {
      "/api": {
        // target: "http://192.168.1.163:5001/", //代理的地址 V2
        // target: "http://192.168.1.163:5009/", // V3
        //target: "http://192.168.1.163:5009/", //
        target: "http://192.168.1.163:5009/", //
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
    },
  },
});
