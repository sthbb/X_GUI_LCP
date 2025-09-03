import { Definitions } from "@lcp/xwidgets";
import { PaginationSettings } from "@lcp/xrenderer/hooks/index.js";
console.log(PaginationSettings)
const { baseWidgetDefinition } = Definitions;
export const Definition = {
  name: "WbTable",
  label: "WbTable", //程序的显示名称
  description: "WbTable",
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    currentPage: {
      type: Number,
      required: false, //非必填
      default: () => PaginationSettings.DEFAULT_CURRENT_PAGE,

      edit: "input-number", //选择或表达式编辑器
      label: "当前页", //名称
      description: "默认当前页", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    pageSize: {
      type: Number,
      required: false, //非必填
      default: () => PaginationSettings.DEFAULT_PAGE_SIZE,

      edit: "input-number", //选择或表达式编辑器
      label: "每页条数", //名称
      description: "默认每页条数", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    pageMode: {
      type: String, //类型
      required: false, //非必填
      default: () => "server", //启用客户端分页client,refresh,server,none
      edit: "input-text", //选择或表达式编辑器
      label: "分页模式", //名称
      description: "分页模式", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    id: {
      type: String, //类型
      required: true, //必填
      default: () => Identity.newId(), //默认值

      edit: "input-text", //编辑器
      label: "id", //名称
      description: "组件id", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //数据源
    dataSource: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动

      edit: "input-api", //选择或表达式编辑器
      label: "禁用", //名称
      description: "是否禁用", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
    ]
  },
};
