import { baseWidgetDefinition } from "@/registers/definitions";
import { Hooks } from "@lcp/xrenderer";
const { PaginationSettings } = Hooks;
export const Definition = {
  name: "CTable",
  label: "CTable", //程序的显示名称
  description: "表格组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    columns: {
      type: Array,
      required: true,
      default: () => [],

      edit: "input-columns", //表格列编辑器
      label: "编辑列", //名称
      description: "编辑列", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //数据源
    source: {
      type: String, //类型
      required: false, //非必填
      default: () => "${items}", //默认值

      edit: "input-expression", //表达式解析器
      label: "禁用", //名称
      description: "是否禁用", //描述

      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // //是否内部组件库内部组件进行调用
    // innerUse: {
    //   type: String, //类型
    //   required: false, //非必填
    //   default: () => false, //默认值

    //   NoUseInRenderer: true, //渲染器中不使用该属性
    //   edit: "input-switch", //表达式解析器
    //   label: "内部组件库组件进行调用", //名称
    //   description: "是否内部组件库组件进行调用", //描述

    //   isExpression: false, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      {
        name: "getSelectionRows",
        args: [],
      },
      {
        name: "getTableData",
        args: [],
      },
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "rowclick",
        label: "行点击事件",
        description: "行点击事件",
      },
      {
        name: "rowdbclick",
        label: "行双击事件",
        description: "行双击事件",
      },
    ],
  },
};
