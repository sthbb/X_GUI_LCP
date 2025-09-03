import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CPortlet",
  label: "portlet", //程序的显示名称
  description: "portlet门户栏目",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    tabs: {
      type: Array,
      default: () => [],
      options: [],
      edit: "input-options", //选择或表达式编辑器 // 需要修改的项
      label: "配置子级内容", //名称
      description: "配置子级内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    className: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置样式类名",
      description: "配置样式类名",
      isExpression: false,
      isI18n: false,
    },
    tabsClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置tab样式类名",
      description: "配置tab样式类名",
      isExpression: false,
      isI18n: false,
    },
    contentClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置内容样式类名",
      description: "配置内容样式类名",
      isExpression: false,
      isI18n: false,
    },
    description: {
      type: String,
      default: "",
      edit: "input-text",
      label: "描述",
      description: "描述",
      isExpression: false,
      isI18n: false,
    },
    hideHeader: {
      type: Boolean,
      default: false,
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ],
      edit: "input-switch",
      label: "是否隐藏头部",
      description: "是否隐藏头部",
      isExpression: false,
      isI18n: false,
    },
    divider: {
      type: Boolean,
      default: true,
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ],
      edit: "input-switch",
      label: "是否展示分割线",
      description: "是否展示分割线",
      isExpression: false,
      isI18n: false,
    },
    tabsMode: {
      type: String,
      default: "line",
      options: [
        {
          label: "line",
          value: "line",
        },
        {
          label: "card",
          value: "card",
        },
        {
          label: "radio",
          value: "radio",
        },
        {
          label: "vertical",
          value: "vertical",
        },
        {
          label: "chrome",
          value: "chrome",
        },
        {
          label: "simple",
          value: "simple",
        },
        {
          label: "strong",
          value: "strong",
        },
        {
          label: "tiled",
          value: "tiled",
        },
        {
          label: "sidebar",
          value: "sidebar",
        },
      ],
      edit: "input-options",
      label: "配置展示模式",
      description: "配置展示模式",
      isExpression: false,
      isI18n: false,
    },
    style: {
      type: Object,
      default: () => {},
      edit: "input-text", //需要修改的项
      label: "配置样式",
      description: "配置样式",
      isExpression: false,
      isI18n: false,
    },
    toolbar: {
      type: [Array, String],
      default: () => [],
      edit: "input-text", //需要修改的项
      label: "配置工具栏内容",
      description: "配置工具栏内容",
      isExpression: false,
      isI18n: false,
    },
    dataSource: {
      type: Object,
      default: () => undefined,
      edit: "input-text", //需要修改的项
      label: "配置数据来源",
      description: "配置数据来源",
      isExpression: false,
      isI18n: false,
    },
  },
};
