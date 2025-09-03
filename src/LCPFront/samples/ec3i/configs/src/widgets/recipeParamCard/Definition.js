import { Definitions } from "@lcp/xwidgets";
const { baseWidgetDefinition } = Definitions;
export const Definition = {
  name: "paramItem",
  label: "paramItem", //程序的显示名称
  description: "配方参数卡",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    infoList: {
      type: Object,
      required: false, //非必填
      default: () => {},
      edit: "input-text", //表格列编辑器
      label: "循环数据", //名称
      description: "循环数据", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseWidgetDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [],
  },
};
