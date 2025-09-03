import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CPage",
  label: "CPage", //程序的显示名称
  description: "页面组件",
  containerMode: "container", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 标题区域
     */
    title: {
      //type: [Array, Object, String],
      required: false,
      default: () => undefined,

      edit: "drag-area", //表格列编辑器
      label: "标题", //名称
      description: "标题区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 工具栏区域
     */
    toolbar: {
      //type: [Array, Object, String],
      required: false,
      default: () => undefined,

      edit: "drag-area", //表格列编辑器
      label: "工具栏区域", //名称
      description: "工具栏区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 内容区域
     */
    body: {
      //type: [Array, Object, String],
      required: false,
      default: () => undefined,

      edit: "drag-area", //表格列编辑器
      label: "内容区域", //名称
      description: "内容区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 特殊容器允许提供data属性对数据域进行设置
     */
    data: {
      type: Object,
      required: false,
      default: () => undefined,

      edit: "input-data", //表格列编辑器
      label: "数据", //名称
      description: "编辑数据", //描述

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
    //用来控制样式的 此容器是否是伸缩盒子
    isFlex: {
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
      ...baseWidgetDefinition.eventsDefinition.supports,
      {
        name: "loaded",
        label: "页面加载完毕",
        description: "页面加载完毕",
      },
      // {
      //   name: "refresh",
      //   label: "刷新事件",
      //   description: "刷新事件",
      // },
    ],
  },
};
