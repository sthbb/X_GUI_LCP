import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CInputSelect",
  label: "InputSelect", //程序的显示名称
  description: "输入选择框组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //默认值
    // defaultValue: {
    //   type: String, //类型
    //   required: false, //非必填
    //   default: () => undefined, //默认值
    //   edit: "input-text-expression", //选择或表达式编辑器

    //   label: "默认值", //名称
    //   description: "默认值", //描述
    //   isExpression: true, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    /**
     * 样式类名
     */
    className: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器

      label: "默认值", //名称
      description: "默认值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 选项
     */
    options: {
      type: Array, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-options", //选择或表达式编辑器

      label: "选项", //名称
      description: "选项", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /** 是否可清空 */
    clearable: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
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

      label: "可清空", //名称
      description: "是否可清空", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    /**
     * 是否多选
     */
    multiple: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "多选", //名称
      description: "是否多选", //描述
      isExpression: true, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 显示字段
     */
    labelField: {
      type: String, //类型
      required: false, //非必填
      default: () => "label", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "显示字段", //名称
      description: "显示字段", //描述
      isExpression: false, // 是支持表达式
    },
    /**
     * 值字段
     */
    valueField: {
      type: String, //类型
      required: false, //非必填
      default: () => "value", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "值字段", //名称
      description: "值字段", //描述
      isExpression: false, // 是支持表达式
    },
    /**
     * 将下拉框中其他值传到作用域中
     */
    scopedDataField: {
      type: String, //类型
      required: false, //非必填
      default: () => "", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "将下拉框中其他值传到作用域中", //名称
      description: "将下拉框中其他值传到作用域中", //描述
      isExpression: false, // 是支持表达式
    },
    /**
     * 值字段
     */
    subField: {
      type: String, //类型
      required: false, //非必填
      default: () => null, //默认值

      edit: "input-text", //选择或表达式编辑器
      label: "二级显示字段", //名称
      description: "二级显示字段", //描述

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
    /**
     * 挂载时是否立刻触发change事件
     */
    triggerChangeOnMounted: {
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
      label: "立刻触发change", //名称
      description: "挂载时是否立刻触发change事件", //描述

      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 数据源
     */
    dataSource: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动

      edit: "input-api", //选择或表达式编辑器
      label: "禁用", //名称
      description: "是否禁用", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * option是否自定义
     */
    custom: {
      type: Boolean,
      required: false,
      default: () => false,
      autoResolve: false,

      edit: "input-switch",
      label: "option是否自定义",
      description: "option是否自定义",

      isExpression: false,
      isI18n: false,
    },
    /**
     * option自定义元素中是否展示tag
     */
    tag: {
      type: Boolean,
      required: false,
      default: () => false,
      autoResolve: false,

      edit: "input-switch",
      label: "option自定义元素中是否展示tag",
      description: "option自定义元素中是否展示tag",

      isExpression: false,
      isI18n: false,
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseFormItemDefinition.methodsDefinition.supports,
      { name: "reload" },
      {
        name: "getMapingData",
        args: {},
      },
      {
        name: "setOptions",
        args: {},
      },
      {
        name: "getOptions",
      },
    ],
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
