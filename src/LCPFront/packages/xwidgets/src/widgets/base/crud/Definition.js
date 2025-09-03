import { baseWidgetDefinition } from "@/registers/definitions";
import { Hooks } from "@lcp/xrenderer";
const { PaginationSettings } = Hooks;
export const Definition = {
  name: "CCRUD",
  label: "CCRUD", //程序的显示名称
  description: "增删改查组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 编辑列
     */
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
    /**
     * 分页模式
     * @values "client" "server" "none"
     */
    pageMode: {
      type: String, //类型
      required: false, //非必填
      default: () => "none", //启用客户端分页client,refresh,server,none

      //属性的选项
      options: [
        {
          label: "client",
          value: "client",
        },
        {
          label: "refresh",
          value: "refresh",
        },
        {
          label: "server",
          value: "server",
        },
        {
          label: "none",
          value: "none",
        },
      ],

      edit: "input-options", //选择或表达式编辑器
      label: "分页模式", //名称
      description: "分页模式", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 禁止选中行表达式,目前未实现,后续有较多需求可以实现配合single-radio单选框
     */
    rowDisabledExpression: {},
    /**
     * 默认当前页
     */
    currentPage: {
      type: Number,
      required: false, //非必填
      default: () => PaginationSettings.DEFAULT_CURRENT_PAGE,

      edit: "input-number", //选择或表达式编辑器
      label: "当前页", //名称
      description: "默认当前页", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 默认每页条数
     * @values 10
     */
    pageSize: {
      type: Number,
      required: false, //非必填
      default: () => PaginationSettings.DEFAULT_PAGE_SIZE,

      edit: "input-number", //选择或表达式编辑器
      label: "每页条数", //名称
      description: "默认每页条数", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 对应列是否可排序
     */
    sortable: {
      type: [Boolean, String],
      required: false,
      default: () => false,
      edit: "input-columns", //表格列编辑器
      label: "对应列是否可排序", //名称
      description: "对应列是否可排序", //描述
      isExpression: false, // 是支持表达式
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
      label: "禁用", //名称
      description: "是否禁用", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 列数据源
     */
    columnsSource: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-api", //选择或表达式编辑器
      label: "禁用", //名称
      description: "是否禁用", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否禁用数据域链配置,默认不禁用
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
    /**
     * 当没有数据时候,是否显示表头和分页
     */
    hideHeaderAndPage: {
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
      label: "当没有数据时候,是否显示表头和分页", //名称
      description: "当没有数据时候,是否显示表头和分页", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 表格行内样式
     */
    rowStyle: {
      type: Object, //类型
      required: false, //非必填
      default: () => {}, //默认值
      edit: "input-style", //选择或表达式编辑器
      label: "行内样式", //名称
      description: "表格行内样式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 表格单元格样式
     */
    cellStyle: {
      type: Object, //类型
      required: false, //非必填
      default: () => {}, //默认值
      edit: "input-style", //选择或表达式编辑器
      label: "单元格样式", //名称
      description: "单元格样式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否是斑马纹列表
     */
    stripe: {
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
      label: "斑马纹列表", //名称
      description: "是否是斑马纹列表", //描述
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
      {
        name: "reloadColumn",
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
      {
        name: "rowdbclick",
        label: "行双击事件",
        description: "行双击事件",
      },
      {
        name: "cellclick",
        label: "单元格点击事件",
        description: "单元格点击事件",
      },
    ],
  },
};
