import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CTag",
  label: "CTag", //程序的显示名称
  description: "标签",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 前置图标
     */
    icon: {
      type: String, //类型
      default: () => undefined,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "前置图标", //名称
      description: "前置图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 默认标签内容
     */
    defaultValue: {
      type: String, //类型
      default: () => undefined,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "标签内容", //名称
      description: "默认标签内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 是否展示关闭按钮
     */
    closable: {
      type: Boolean, //类型
      default: () => false,
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "是否展示关闭按钮", //名称
      description: "是否展示关闭按钮", //描述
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
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 颜色主题
     */
    color: {
      type: String, //类型
      default: () => undefined,
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "颜色主题", //名称
      description: "颜色主题", //描述
      options: [
        {
          label: "active",
          value: "active",
        },
        {
          label: "processing",
          value: "processing",
        },
        {
          label: "inactive",
          value: "inactive",
        },
        {
          label: "success",
          value: "success",
        },
        {
          label: "warning",
          value: "warning",
        },
        {
          label: "error",
          value: "error",
        },
      ], //属性的选项
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 展现模式
     * @values "status"|"normal"|"rounded"
     */
    displayMode: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "展现模式", //名称
      description: "展现模式", //描述
      options: [
        {
          label: "status",
          value: "status",
        },
        {
          label: "normal",
          value: "normal",
        },
        {
          label: "rounded",
          value: "rounded",
        },
      ], //属性的选项
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 自定义样式
     */
    style: {
      type: Object, //类型
      default: () => undefined,
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "自定义样式", //名称
      description: "自定义样式", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    supports: [...baseFormItemDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseFormItemDefinition.eventsDefinition.supports],
  },
};
