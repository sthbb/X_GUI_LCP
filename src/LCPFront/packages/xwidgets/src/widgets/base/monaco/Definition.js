import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CEach",
  label: "CEach", //程序的显示名称
  description: "循环渲染器",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    // 是否进行比较
    isCompare: {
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
      label: "是否进行比较", //名称
      description: "是否进行比较", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // 是否是表单项
    isFormItem: {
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
      label: "是否是表单项", //名称
      description: "是否是表单项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // 是否格式化
    isFormat: {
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
      label: "是否格式化", //名称
      description: "是否格式化", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // 是否只读
    readOnly: {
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
      label: "是否只读", //名称
      description: "是否只读", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // 是否主动换行
    wordWrap: {
      type: String, //类型
      required: false, //非必填
      default: () => "off", //默认值
      options: [
        {
          label: "是",
          value: "on",
        },
        {
          label: "否",
          value: "off",
        },
      ], //属性的选项
      edit: "input-switch", //选择或表达式编辑器
      label: "是否只读", //名称
      description: "是否只读", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //支持的语言
    language: {
      type: String,
      default: "javascript",
      options: [
        {
          label: "json",
          value: "json",
        },
        {
          label: "css",
          value: "css",
        },
        {
          label: "xml",
          value: "xml",
        },
        {
          label: "html",
          value: "html",
        },
        {
          label: "sql",
          value: "sql",
        },
        {
          label: "typescript",
          value: "typescript",
        },
        {
          label: "javascript",
          value: "javascript",
        },
      ],
      edit: "input-options",
      label: "配置支持的语言",
      description: "配置支持的语言",
      isExpression: false,
      isI18n: false,
    },
    // 主题
    theme: {
      type: String,
      default: "vs-dark",
      options: [
        {
          label: "vs-dark",
          value: "vs-dark",
        },
        {
          label: "vs",
          value: "vs",
        },
        {
          label: "hc-black",
          value: "hc-black",
        },
      ],
      edit: "input-options",
      label: "配置主题",
      description: "主题",
      isExpression: false,
      isI18n: false,
    },
    //当需要进行比较时候，展示的旧的值
    oldName: {
      type: String, //类型
      required: false, //必填
      default: () => undefined, //默认值
      edit: "input-text", //编辑器
      label: "旧名称", //名称
      description: "表单项的name", //描述
      isExpression: false, // 是支持表达式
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
    supports: [],
  },
};
