import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CSwitch",
  label: "CSwitch", //程序的显示名称
  description: "Switch开关",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //默认值
    // defaultValue: {
    //   type: [String, Array], //类型
    //   required: false, //非必填
    //   default: () => undefined, //默认值
    //   edit: "input-text-expression", //选择或表达式编辑器
    //   label: "默认值", //名称
    //   description: "默认值", //描述
    //   isExpression: true, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    /**
     * 配置真值
     */
    trueValue: {
      type: [Boolean, String, Number], //类型
      default: () => true,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "配置真值", //名称
      description: "配置真值", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 配置假值
     */
    falseValue: {
      type: [Boolean, String, Number], //类型
      default: () => false,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "配置假值", //名称
      description: "配置假值", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 开启时开关显示的内容
     */
    onText: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "开启时开关显示的内容", //名称
      description: "开启时开关显示的内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 关闭时开关显示的内容
     */
    offText: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "关闭时开关显示的内容", //名称
      description: "关闭时开关显示的内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 选项说明
     */
    options: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "选项说明", //名称
      description: "选项说明", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 开关大小
     * @values "medium"|"small"|"mini"
     */
    size: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "选项说明", //名称
      description: "选项说明", //描述
      options: [
        {
          label: "medium",
          value: "medium",
        },
        {
          label: "small",
          value: "small",
        },
        {
          label: "mini",
          value: "mini",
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
      {
        name: "change",
        label: "值变化事件",
        description: "值变化事件",
      },
    ],
  },
};
