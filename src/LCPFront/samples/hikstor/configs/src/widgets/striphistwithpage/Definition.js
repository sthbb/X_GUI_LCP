import { Definitions } from "@lcp/xwidgets";
const { baseWidgetDefinition } = Definitions;
export const Definition = {
  name: "CStripHistWithPage",
  label: "CStripHistWithPage", //程序的显示名称
  description: "带分页的stripHist组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,

    //单元格宽度
    ww: {
      type: Number, //类型
      required: false, //非必填
      default: () => 0, //默认值
      edit: "input-text ", //选择或表达式编辑器
      label: "单元格宽度", //名称
      description: "单元格宽度", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //单元格高度
    hh: {
      type: Number, //类型
      required: false, //非必填
      default: () => 0, //默认值
      edit: "input-text ", //选择或表达式编辑器
      label: "单元格高度", //名称
      description: "单元格高度", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    gap: {
      type: Number, //类型
      required: false, //非必填
      default: () => 0, //默认值
      edit: "input-text ", //选择或表达式编辑器
      label: "单元格间隔", //名称
      description: "单元格间隔", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    //是否显示基板详情
    isShowStripDetail: {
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
      label: "显示基板详情", //名称
      description: "是否显示基板详情", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //是否显示金边
    isShowGoldEdge: {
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
      label: "显示金边", //名称
      description: "是否显示金边", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //是否交互
    interactive: {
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
      label: "显示交互", //名称
      description: "是否交互", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    //坐标是否从1开始
    isOffSetOne: {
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
      label: "坐标从1开始", //名称
      description: "坐标是否从1开始", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //该基板编号总共有多少条对应的历史记录
    total: {
      type: Number, //类型
      required: false, //非必填
      default: () => 0, //默认值

      edit: "input-text", //选择或表达式编辑器
      label: "总数", //名称
      description: "总数", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // 基板映射数据集合
    stripMapDataList: {
      type: Array, //类型
      required: false, //非必填
      default: () => [], //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "基板映射数据集合", //名称
      description: "基板映射数据集合", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [],
  },
};
