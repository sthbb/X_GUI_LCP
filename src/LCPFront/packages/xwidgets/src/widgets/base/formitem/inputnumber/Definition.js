import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CInputNumber",
  label: "CInputNumber", //程序的显示名称
  description: "数字输入框组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //默认值
    // defaultValue: {
    //   type: Number, //类型
    //   required: false, //非必填
    //   default: () => undefined, //默认值
    //   edit: "input-text-expression", //选择或表达式编辑器

    //   label: "默认值", //名称
    //   description: "默认值", //描述
    //   isExpression: true, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    /**
     * 输入框样式
     */
    inputStyle: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器
      label: "输入框样式", //名称
      description: "输入框样式", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 最小值
     */
    min: {
      type: Number, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器
      label: "最小值", //名称
      description: "最小值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 最大值
     */
    max: {
      type: Number, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器
      label: "最大值", //名称
      description: "最大值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    /**
     * 精度
     */
    precision: {
      type: Number, //类型
      required: false, //非必填
      default: () => 0, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "精度", //名称
      description: "精度", //描述
      isExpression: true, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 步进值
     */
    step: {
      type: Number, //类型
      required: false, //非必填
      default: () => 1, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "步进值", //名称
      description: "步进值", //描述
      isExpression: false, // 是支持表达式
    },
    /**
     * 按钮位置
     * @values '' |'right'
     */
    controlPosition: {
      type: String, //类型
      required: false, //非必填
      default: () => "right", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "按钮位置", //名称
      description: "按钮位置", //描述
      isExpression: false, // 是支持表达式
    },
    /**
     * 输入框占位文本
     */
    placeholder: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "输入框占位文本", //名称
      description: "输入框占位文本", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseFormItemDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      ...baseFormItemDefinition.eventsDefinition.supports,
      {
        name: "change",
        label: "值变化事件",
        description: "值变化事件",
      },
    ],
  },
};
