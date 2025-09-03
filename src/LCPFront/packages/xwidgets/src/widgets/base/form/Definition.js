import { baseWidgetDefinition } from "@/registers/definitions";

export const Definition = {
  name: "CForm",
  label: "Form", //程序的显示名称
  description: "表单",
  containerMode: "form", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create | dialog
  //designMode: "div", //设计时应该渲染为一个div包裹
  //属性定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,

    /**
     * label宽度
     */
    labelWidth: {
      type: [Number, String],
      default: () => 90,
      edit: "x-number-unit",
      label: "参数名", //名称
      description: "传入参数名", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 初始化api
     */
    initApi: {},
    /**
     * submitApi,提交的api
     */
    submitApi: {},
    /**
     * 提交的目标组件
     */
    target: {},
    /**
     * 标题属性
     */
    title: {},
    /**
     * inline模式属性
     */
    inline: {
      type: Boolean,
      default: () => false,
    },
    /**
     * 内容区域
     */
    body: {
      //type: [Array, Object, String],
      required: false,
      default: () => undefined,

      edit: "drag-area", //表格列编辑器
      label: "内容区域", //名称
      description: "内容区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 按钮区域
     */
    buttons: {
      //type: [Array, Object, String],
      required: false,
      default: () => undefined,

      edit: "drag-area", //表格列编辑器
      label: "按钮区域", //名称
      description: "按钮区域", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 按钮label宽度
     */
    buttonLabelWidth: {
      type: String,
      default: "0px",
      edit: "x-number-unit", //选择或表达式编辑器
      label: "按钮label宽度", //名称
      description: "按钮label宽度", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 按钮位置
     *  @values "c-h-right", "c-h-center", "c-h-left"
     */
    buttonPosition: {
      type: String,
      default: "c-h-center",
      options: [
        {
          label: "right",
          value: "c-h-right",
        },
        {
          label: "center",
          value: "c-h-center",
        },
        {
          label: "left",
          value: "c-h-left",
        },
      ],
      edit: "input-switch", //选择或表达式编辑器
      label: "按钮位置", //名称
      description: "按钮位置", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //特殊容器允许提供data属性对数据域进行设置
    /**
     * 数据
     */
    data: {
      type: Object,
      required: false,
      default: () => undefined,

      edit: "input-data", //表格列编辑器
      label: "数据", //名称
      description: "编辑数据", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否禁用数据域链配置,默认不禁用
     *  @values true, false
     */
    canAccessSuperData: {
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
      label: "禁用数据域链", //名称
      description: "是否禁用数据域链", //描述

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
        name: "submit",
        args: [],
      },
      {
        name: "validate",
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
