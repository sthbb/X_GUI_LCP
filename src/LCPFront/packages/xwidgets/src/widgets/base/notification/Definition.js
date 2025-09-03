import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CNotification",
  label: "CNotification", //程序的显示名称
  description: "Notification通知",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,

    title: {
      type: String, //类型
      default: () => undefined,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "提示标题", //名称
      description: "提示标题", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    message: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "提示内容", //名称
      description: "提示内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },

    position: {
      type: String, //类型
      default: () => "top-right",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "提示位置", //名称
      description: "提示位置", //描述
      options: [
        {
          label: "右上",
          value: "top-right",
        },
        {
          label: "左上",
          value: "top-left",
        },
        {
          label: "右下",
          value: "bottom-right",
        },
        {
          label: "左下",
          value: "bottom-left",
        },
      ], //属性的选项
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    duration: {
      type: Number, //类型
      default: () => 4500,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "显示时间", //名称
      description: "显示时间", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    type: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "通知类型", //名称
      description: "通知类型", //描述
      options: [
        {
          label: "success",
          value: "success",
        },
        {
          label: "warning",
          value: "warning",
        },
        {
          label: "info",
          value: "info",
        },
        {
          label: "error",
          value: "error",
        },
      ], //属性的选项
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      //   {
      //     name: "change",
      //     label: "值变化事件",
      //     description: "值变化事件",
      //   },
    ],
  },
};
