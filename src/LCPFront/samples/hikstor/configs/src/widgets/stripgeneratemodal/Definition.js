import { Definitions } from "@lcp/xwidgets";
const { baseWidgetDefinition } = Definitions;
export const Definition = {
  name: "CStripGenerateModal",
  label: "CStripGenerateModal", //程序的显示名称
  description: "strip生成页面弹框内容",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    stripId: {
      type: String,
      required: false,
      default: () => undefined,
      edit: "input-text", //表格列编辑器
      label: "基板编号", //名称
      description: "基板编号", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    lotId: {
      type: String,
      required: true,
      default: () => undefined,
      edit: "input-text", //表格列编辑器
      label: "批次编号", //名称
      description: "批次编号", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    eqpId: {
      type: String,
      required: true,
      default: () => undefined,
      edit: "input-text", //表格列编辑器
      label: "设备编号", //名称
      description: "设备编号", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    modalWidth: {
      type: Number,
      required: false,
      default: () => 600,
      edit: "input-text", //表格列编辑器
      label: "弹框宽度", //名称
      description: "弹框宽度", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    modalHeight: {
      type: Number, //类型
      required: false, //非必填
      default: () => 500,
      edit: "input-text", //表格列编辑器
      label: "弹框高度", //名称
      description: "弹框高度", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    ww: {
      type: Number, //类型
      required: false, //非必填
      default: () => 20,
      edit: "input-text", //表格列编辑器
      label: "单元格宽度", //名称
      description: "单元格宽度", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    hh: {
      type: Number, //类型
      required: false, //非必填
      default: () => 20,
      edit: "input-text", //表格列编辑器
      label: "单元格高度", //名称
      description: "单元格高度", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    gap: {
      type: Number, //类型
      required: false, //非必填
      default: () => 2,
      edit: "input-text", //表格列编辑器
      label: "单元格间隔", //名称
      description: "单元格间隔", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      {
        name: "getSelectionRows",
        args: [],
      },
      {
        name: "getTableData",
        args: [],
      },
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "rowclick",
        label: "行点击事件",
        description: "行点击事件",
      },
    ],
  },
};
