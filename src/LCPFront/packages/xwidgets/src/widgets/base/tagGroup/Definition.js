import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "TagGroup",
  label: "TagGroup", //程序的显示名称
  description: "标签组",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 标签是否加边框
     */
    isBorder: {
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
      label: "标签是否加边框", //名称
      description: "标签是否加边框", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 标签是否可关闭
     */
    closable: {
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
      label: "标签是否可关闭", //名称
      description: "标签是否可关闭", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 标签选项
     */
    tagOptions: {
      type: Array, //类型
      required: false, //非必填
      default: () => [], //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "标签选项", //名称
      description: "标签选项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {},
};
