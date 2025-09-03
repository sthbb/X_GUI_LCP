import { Definitions } from "@lcp/xwidgets";
const { baseWidgetDefinition } = Definitions;
export const Definition = {
  name: "CBpmTrace",
  label: "BpmTrace", //程序的显示名称
  description: "BPM流程追踪",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  // 属性定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    procMain: {
      type: String,
      required: false,
      default: () => undefined,
      edit: "input-text", //表格列编辑器
      label: "流程节点", //名称
      description: "流程节点", //描述
      isExpression: false, // 是否支持表达式
      isI18n: false, //是否支持多国语言
    },
    procSteps: {
      type: Array,
      required: false,
      default: () => [],
      edit: "input-text", //表格列编辑器
      label: "流程步骤", //名称
      description: "流程步骤", //描述
      isExpression: false, // 是否支持表达式
      isI18n: false, //是否支持多国语言
    },
    isProcessEnd: {
      type: Boolean,
      required: false,
      default: () => false,
      edit: "input-text", //表格列编辑器
      label: "流程是否结束", //名称
      description: "流程是否结束", //描述
      isExpression: false, // 是否支持表达式
      isI18n: false, //是否支持多国语言
    },
    data: {
      type: Object,
      required: false,
      default: () => undefined,
      edit: "input-text", //表格列编辑器
      label: "数据域", //名称
      description: "数据域", //描述
      isExpression: false, // 是否支持表达式
      isI18n: false, //是否支持多国语言
    }
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      ...baseWidgetDefinition.eventsDefinition.supports,
      
    ],
  },
};
