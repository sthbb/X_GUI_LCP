import { baseWidgetDefinition } from "@/registers/definitions";
export const baseButtonDefinition = {
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    content: {}, //content
    confirm: {}, //confirm
    prompt: {}, //prompt
    text: {}, //text
    type: "default",
    plain: false,
    round: false,
    circle: false,
    link: false,
    text: {
      type: Boolean,
    },
    //鼠标移入出现文字提示信息
    title: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "文字提示信息", //名称
      description: "文字提示信息", //描述
      isExpression: false, // 是支持表达式
    },
    // 文字提示信息出现的位置
    placement: {
      type: String, //类型
      required: false, //非必填
      default: () => "bottom", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "文字提示信息出现的位置", //名称
      description: "文字提示信息出现的位置", //描述
      isExpression: false, // 是支持表达式
    },
    // 文字提示信息触发方式
    trigger: {
      type: String, //类型
      required: false, //非必填
      default: () => "hover", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "文字提示信息触发方式", //名称
      description: "文字提示信息触发方式", //描述
      isExpression: false, // 是支持表达式
    },
    //主题
    effect: {
      type: String, //类型
      required: false, //非必填
      default: () => "light", //默认值
      options: [
        {
          label: "dark",
          value: "dark",
        },
        {
          label: "light",
          value: "light",
        },
      ], //属性的选项
      edit: "input-switch", //选择或表达式编辑器

      label: "全选/不选", //名称
      description: "全选/不选", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //图标
    icon: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "按钮图标", //名称
      description: "按钮图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      {
        //主动触发click事件
        name: "doClick",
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
        name: "click",
        label: "点击事件",
        description: "点击事件",
      },
      {
        name: "mouseover",
        label: "鼠标移动事件",
        description: "鼠标移动事件",
      },
    ],
  },
};
