import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CEach",
  label: "CEach", //程序的显示名称
  description: "循环渲染器",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 表单项的name
     */
    //特殊容器允许提供data属性对数据域进行设置
    name: {
      type: String, //类型
      required: false, //必填
      default: () => undefined, //默认值

      edit: "input-text", //编辑器
      label: "name", //名称
      description: "表单项的name", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否禁用数据域链配置,默认不禁用
     */
    canAccessSuperData: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ], //属性的选项

      edit: "input-switch", //选择或表达式编辑器
      label: "禁用数据域链", //名称
      description: "是否禁用数据域链", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    /**
     * 获取数据域中变量
     */
    source: {
      type: Array, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动

      edit: "input-api", //选择或表达式编辑器
      label: "获取数据域中变量", //名称
      description: "获取数据域中变量", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 渲染items使用的模板
     */
    body: {
      type: Array, //类型
      required: false, //非必填
      default: () => [], //默认值
      edit: "input-options", //选择或表达式编辑器
      label: "渲染项", //名称
      description: "循环输出渲染项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseWidgetDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "change",
        label: "值变化事件",
        description: "值变化事件",
      },
    ],
  },
};
