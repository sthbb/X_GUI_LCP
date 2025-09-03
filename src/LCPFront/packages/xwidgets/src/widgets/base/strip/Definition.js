import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CStrip",
  label: "CStrip", //程序的显示名称
  description: "strip组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 单元格宽度
     */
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
    /**
     * 单元格高度
     */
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
    /**
     * 单元格间隔
     */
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
    /**
     * 是否显示坐标
     */
    isShowLoacation: {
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
      label: "显示坐标", //名称
      description: "是否显示坐标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否平铺
     */
    isTile: {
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
      label: "是否平铺", //名称
      description: "是否平铺", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否显示基板详情
     */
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
    /**
     * 是否显示金边
     */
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
    /**
     * 是否交互
     */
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
    /**
     * 是否框选
     */
    isFrameSelection: {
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
      label: "框选", //名称
      description: "是否框选", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 坐标是否从1开始
     */
    isOffSetOne: {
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
      label: "坐标从1开始", //名称
      description: "坐标是否从1开始", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否显示十字架
     */
    isCross: {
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
      label: "显示十字架", //名称
      description: "是否显示十字架", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否显示Die边框
     */
    isTrace: {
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
      label: "显示Die边框", //名称
      description: "是否显示Die边框", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否多选
     */
    isMultiSelected: {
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
      label: "是否多选", //名称
      description: "是否多选", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否生成新基板
     */
    isNew: {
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
      label: "是否生成新基板", //名称
      description: "是否生成新基板", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 画板最小宽度
     */
    minWidth: {
      type: Number, //类型
      required: false, //非必填
      default: () => 1200, //默认值
      edit: "input-text ", //选择或表达式编辑器
      label: "画板最小宽度", //名称
      description: "画板最小宽度", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 数据源
     */
    stripMapData: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-api", //选择或表达式编辑器
      label: "基板数据", //名称
      description: "基板数据", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      {
        name: "ConfigUpdate",
        args: [],
      },
      {
        name: "configRestore",
        args: [],
      },
      {
        name: "ConfigUpdateAll",
        args: [],
      },
      {
        name: "ConfigSave",
        args: [],
      },
      {
        name: "ShowBin",
        args: [],
      },
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "change",
        label: "值变化事件",
        description: "值变化事件",
      },
    ],
  },
};
