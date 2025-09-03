import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CCheckboxs",
  label: "CCheckboxs", //程序的显示名称
  description: "复选框组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,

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
    /**
     * 全选/不选
     */
    checkAll: {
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

      label: "全选/不选", //名称
      description: "全选/不选", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
     * 按钮模式
     * @values "default"|"button"
     */
    optionType: {
      type: String, //类型
      required: false, //非必填
      default: () => "default", //默认值
      options: [
        {
          label: "默认",
          value: "default",
        },
        {
          label: "按钮",
          value: "button",
        },
      ], //属性的选项

      edit: "input-options", //选择或表达式编辑器
      label: "按钮模式", //名称
      description: "按钮模式", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否默认为一行显示
     */
    inline: {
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
      label: "是否默认为一行显示", //名称
      description: "是否默认为一行显示,只针对按钮模式生效", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 结果是否以字符串的形式
     */
    joinValues: {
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
      label: "结果是否以字符串的形式", //名称
      description: "结果是否以字符串的形式", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 选择按几列显示，默认为一列
     */
    columnsCount: {
      type: Number, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "按几列显示", //名称
      description: "选择按几列显示，默认为一列", //描述
      isExpression: false, // 是支持表达式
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
     * 标签宽度
     */
    labelWidth: {
      type: [String, Number],
      default: () => "", //目前支持后台传入Base64码
      required: false, //非必填
      edit: "input-text", //输入框
      label: "图片类型", //名称
      description: "图片类型", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    supports: [
      ...baseFormItemDefinition.methodsDefinition.supports,
      { name: "reload" },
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
