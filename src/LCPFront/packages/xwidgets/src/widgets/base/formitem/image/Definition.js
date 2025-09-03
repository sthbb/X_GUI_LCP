import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CImage",
  label: "CImage", //程序的显示名称
  description: "图片展示组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //url格式
    urlFormate: {
      type: String,
      default: () => "", //目前支持后台传入Base64码
      required: false, //非必填
      edit: "input-options", //选择
      label: "url格式", //名称
      description: "url格式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    imageMode: {
      type: String,
      default: () => "thumb", //thumb缩略图，original原图
      required: false, //非必填
      edit: "input-options", //选择

      label: "显示模式", //名称
      description: "显示模式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    thumbSize: {
      type: String,
      default: () => "1:1", //缩略图比例
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器

      label: "缩略图比例", //名称
      description: "缩略图比例", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    imgWidth: {
      type: Number,
      default: () => 120, //默认宽度
      edit: "input-text", //数字输入框
      label: "宽度", //名称
      description: "宽度", //描述

      isExpression: false, // 是支持表达式
    },
    title: {
      type: String,
      default: () => null,
      edit: "input-text", //选择或表达式编辑器
      label: "图片标题", //名称
      description: "图片标题", //描述
      isI18n: true, //是否支持多国语言
      isExpression: false, // 是支持表达式
    },
    description: {
      type: String,
      default: () => null,
      edit: "input-text", //选择或表达式编辑器
      label: "图片描述", //名称
      description: "图片描述", //描述
      isI18n: true, //是否支持多国语言
      isExpression: false, // 是支持表达式
    },
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [],
  },
};
