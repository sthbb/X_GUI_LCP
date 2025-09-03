import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CWafer",
  label: "CWafer", //程序的显示名称
  description: "wafer组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 是否显示Die白块
     */
    isTrace: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "显示Die白块", //名称
      description: "是否显示Die白块", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否显示十字架
     */
    isCross: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "显示十字架", //名称
      description: "是否显示十字架", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否启用编辑功能
     */
    isEdit: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "启用编辑功能", //名称
      description: "是否启用编辑功能", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否启用多选
     */
    isMultiple: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "启用多选", //名称
      description: "是否启用多选", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    /**
     * wafer角度
     */
    waferAngle: {
      type: [Number, String], //类型
      required: false, //非必填
      default: () => 0, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "wafer角度", //名称
      description: "wafer角度", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否展示标尺
     */
    isShowRuler: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "展示标尺", //名称
      description: "是否展示标尺", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 当前闪烁的die是否需要展示在可视化区域内
     */
    isMove: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "当前闪烁的die是否需要展示在可视化区域内", //名称
      description: "当前闪烁的die是否需要展示在可视化区域内", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * die作业的起始角度
     * @values 0|1|2|3|4
     */
    orignalAngel: {
      type: Number, //类型
      required: false, //非必填
      default: () => 2, //默认值
      options: [
        {
          label: "圆心",
          value: 0,
        },
        {
          label: "左上角",
          value: 1,
        },
        {
          label: "左下角",
          value: 2,
        },
        {
          label: "右上角",
          value: 3,
        },
        {
          label: "右下角",
          value: 4,
        },
      ],
      edit: "input-options",
      label: "die作业的起始角度",
      description: "die作业的起始角度",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 是否框选
     */
    isFrameSelection: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "是否框选", //名称
      description: "是否框选", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * wafer数据
     */
    waferMapData: {
      type: [Object,String], //类型
      required: false, //非必填
      default: () => {}, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "wafer数据", //名称
      description: "wafer数据", //描述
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
      label: "数据源", //名称
      description: "获取wafer的数据源", //描述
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
        name: "reload",
      },
      {
        name: "resetWafer",
      },
      {
        name: "handleRotate",
        args: {
          data: { rotate: 0 },
        },
      },
      {
        name: "setMultipointShow",
        args: {
          data: { dieOriginPos: null },
        },
      },
      {
        name: "setPrePositionShow",
        args: {
          data: { dieOriginPos: null, showTip: false },
        },
      },
      {
        name: "transformLoc",
        args: {
          data: { dieLoc: null },
        },
      },
      {
        name: "setDiePositionShow",
        args: {
          data: { dieLoc: null, showTip: false },
        },
      },
      {
        name: "highDie",
        args: {
          data: { dieLoc: null },
        },
      },
      {
        name: "highPickDie",
        args: {
          data: { dies: null },
        },
      },
      {
        name: "highPickDie",
        args: {
          data: { dies: [], picksDie: [] },
        },
      },
      {
        name: "exportWaferData",
        args: [],
      },
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseWidgetDefinition.eventsDefinition.supports],
  },
};
