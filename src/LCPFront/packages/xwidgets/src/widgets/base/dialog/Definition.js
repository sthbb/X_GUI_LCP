import { baseWidgetDefinition } from "@/registers/definitions";

export const Definition = {
  name: "CDialog",
  label: "Dialog", //程序的显示名称
  description: "对话框",
  containerMode: "container", //是否是容器组件 none | container | form | app
  scopedMode: "dialog", //是否创建自身数据域 use | create | dialog
  designMode: "div", //设计时应该渲染为一个div包裹
  //属性定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    // //是否打开
    // opened: {
    //   type: [Boolean, String],
    //   required: false,
    //   default: () => false,

    //   edit: "input-switch-expression", //表格列编辑器
    //   label: "是否打开", //名称
    //   description: "默认是否打开", //描述

    //   isExpression: true, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    //标题区域
    title: {
      //type: [Array, Object, String],
      type: String,
      required: false,
      default: () => "NONE",

      edit: "input-text", //表格列编辑器
      label: "标题", //名称
      description: "标题区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    // 宽度
    width: {
      //type: [Array, Object, String],
      type: [String, Number],
      required: false,
      default: () => '60%',

      edit: "input-text", //表格列编辑器
      label: "宽度", //名称
      description: "模态框宽度", //描述

      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    // 宽度
    lockScroll: {
      type: Boolean,
      required: false,
      default: true,
      edit: "input-switch",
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
      label: "滚动锁定", //名称
      description: "是否在 Dialog 出现时将 body 滚动锁定", //描述

      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    //是否全屏
    fullscreen: {
      type: Boolean,
      required: false,
      default: () => false,
    },
    //是否在 Dialog 出现时将 body 滚动锁定
    lockScroll: {
      type: Boolean,
      required: false,
      default: () => true,
    },
    //内容区域
    body: {
      //type: [Array, Object, String],
      required: false,
      default: () => {
        return {
          ctype: "tpl",
          tpl: "NONE",
        };
      },

      edit: "drag-area", //表格列编辑器
      label: "内容区域", //名称
      description: "内容区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //特殊容器允许提供data属性对数据域进行设置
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
    //模态框是否允许拖拽
    draggable: {
      type: Boolean,
      required: false,
      default: () => true,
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
      edit: "input-switch", //表格列编辑器
      label: "模态框是否允许拖拽", //名称
      description: "模态框是否允许拖拽", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //模态框是否可以通过点击 modal 关闭 Dialog
    modalCanClick: {
      type: Boolean,
      required: false,
      default: () => false,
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
      edit: "input-switch", //表格列编辑器
      label: "模态框是否可以通过点击 modal 关闭 Dialog", //名称
      description: "模态框是否可以通过点击 modal 关闭 Dialog", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    }
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      {
        name: "open",
        args: ["_scopedData"],
      },
      {
        name: "close",
        args: [],
      },
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      ...baseWidgetDefinition.eventsDefinition.supports,
      {
        name: "close",
        label: "弹框关闭时触发",
        description: "弹框关闭时触发",
      },
    ],
  },
};
