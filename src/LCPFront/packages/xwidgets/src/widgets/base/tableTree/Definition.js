import { baseWidgetDefinition } from "@/registers/definitions";
import { Hooks } from "@lcp/xrenderer";
const { PaginationSettings } = Hooks;
export const Definition = {
  name: "CTableTree",
  label: "CTableTree", //程序的显示名称
  description: "树形表格组件",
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
     * 数据源
     */
    dataSource: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值

      edit: "input-expression", //表达式解析器
      label: "禁用", //名称
      description: "是否禁用", //描述

      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 数据是否已处理
     */
    isDataProcessed: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
      edit: "input-switch", //表达式解析器
      label: "数据是否已处理", //名称
      description: "数据是否已处理", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 子节点名称
     */
    childrenName: {
      type: String, //类型
      required: false, //非必填
      default: () => "children", //默认值
      edit: "input-text", //表达式解析器
      label: "数据是否已处理", //名称
      description: "数据是否已处理", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 子节点唯一标识符
     */
    childrenKey: {
      type: String, //类型
      required: true, //非必填
      default: () => "", //默认值
      edit: "input-text", //表达式解析器
      label: "子节点", //名称
      description: "子节点唯一标识符", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 父节点唯一标识符
     */
    parentKey: {
      type: String, //类型
      required: true, //非必填
      default: () => "", //默认值
      edit: "input-text", //表达式解析器
      label: "父节点", //名称
      description: "父节点唯一标识符", //描述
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
      {
        name: "rowdbclick",
        label: "行双击事件",
        description: "行双击事件",
      },
    ],
  },
};
