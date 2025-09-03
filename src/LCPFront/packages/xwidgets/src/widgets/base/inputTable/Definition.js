import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CInputTable",
  label: "CInputTable", //程序的显示名称
  description: "InputTable组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    idField: {
      type: String,
      required: true,
      default: () => undefined,
      edit: "input-text", //表格列编辑器
      label: "唯一标识", //名称
      description: "唯一标识", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    columns: {
      type: Array,
      required: true,
      default: () => [],
      edit: "input-columns", //表格列编辑器
      label: "编辑列", //名称
      description: "编辑列", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    addable: {
      type: Boolean,
      required: false,
      default: () => false,
      edit: "input-switch", //表格列编辑器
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
      label: "增加一行", //名称
      description: "是否可增加一行", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    AddToWhere: {
      type: String,
      required: false,
      default: () => "first",
      edit: "input-options", //表格列编辑器
      options: [
        {
          label: "first",
          value: "first",
        },
        {
          label: "last",
          value: "last",
        },
      ], //属性的选项
      label: "增加一行到", //名称
      description: "增加一行到", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    editable: {
      type: Boolean,
      required: false,
      default: () => false,
      edit: "input-switch", //表格列编辑器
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
      label: "可编辑", //名称
      description: "是否可编辑", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    removable: {
      type: Boolean,
      required: false,
      default: () => false,
      edit: "input-switch", //表格列编辑器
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
      label: "可删除", //名称
      description: "是否可删除", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //数据源
    dataSource: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-api", //选择或表达式编辑器
      label: "禁用", //名称
      description: "是否禁用", //描述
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
        name: "getTableData",
        args: [],
      },
      {
        name: "addTableData",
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
