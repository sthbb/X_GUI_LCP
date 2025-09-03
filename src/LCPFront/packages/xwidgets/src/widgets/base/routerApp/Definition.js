import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CRouterApp",
  label: "RouterApp", //程序的显示名称
  description: "路由应用程序组件",
  containerMode: "app", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    //认证相关
    auth: {},
    //启用皮肤设计器
    enabledTheme: {
      type: Boolean,
      default: () => false,
    },
    // 页面系统logo,优先使用app.json中配置的logo地址
    logo: {
      type: String,
      default: "",
    },
    // 头部区域插槽
    headerSlot: {
      type: Object,
      default: () => ({ ctype: "" }), //默认值
    },
    pages: {
      type: Array,
      required: true, //必填
      default: () => [], //默认值
    },
    title: {
      type: String,
      default: "EC3I集成制造管理系统",
    },
    version: {
      type: String,
      default: "V3.0.0",
    },
  },
};
