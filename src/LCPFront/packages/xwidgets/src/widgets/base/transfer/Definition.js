import { baseFormItemDefinition } from "@/registers/definitions";
import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CTransfer",
  label: "transfer", //程序的显示名称
  description: "transfer",
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 选中项绑定值
     */
    model: {
      type: String,
      default: "",
      edit: "input-text",
      label: "选中项绑定值",
      description: "选中项绑定值",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 左侧添加数据到右侧的顺序
     * @values "original"|"push"|"unshift"
     */
    targetOrder: {
      type: String,
      default: "original",
      edit: "input-option",
      label: "左侧添加数据到右侧的顺序",
      description: "选中项绑定值",
      isExpression: false,
      isI18n: false,
      options: [
        {
          label: "original",
          value: "original",
        },
        {
          label: "push",
          value: "push",
        },
        {
          label: "unshift",
          value: "unshift",
        },
      ],
    },
    /**
     * 初始状态下左侧列表的已勾选项的key数组
     */
    leftDefaultChecked: {
      type: Array,
      default: () => [],
      edit: "input-text", //需要修改的项
      label: "初始状态下左侧列表的已勾选项的key数组",
      description: "初始状态下左侧列表的已勾选项的key数组",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 初始状态下右侧列表的已勾选项的key数组
     */
    rightDefaultChecked: {
      type: Array,
      default: () => [],
      edit: "input-text", //需要修改的项
      label: "初始状态下右侧列表的已勾选项的key数组",
      description: "初始状态下右侧列表的已勾选项的key数组",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置是否可搜索
     */
    filterable: {
      type: Boolean,
      default: false,
      edit: "input-switch", //需要修改的项
      label: "配置是否可搜索",
      description: "配置是否可搜索",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置可搜索文案
     */
    filterPlaceholder: {
      type: String,
      default: "Enter keyword",
      edit: "input-text", //需要修改的项
      label: "配置可搜索文案",
      description: "配置可搜索文案",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 列表顶部勾选状态文案
     */
    format: {
      type: Object,
      default: () => {},
      edit: "input-text",
      label: "列表顶部勾选状态文案",
      description: "列表顶部勾选状态文案",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 数据源的字段别名
     */
    propsAlias: {
      type: Object,
      default: () => {},
      edit: "input-text",
      label: "数据源的字段别名",
      description: "数据源的字段别名",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置transfertitle文字
     */
    titles: {
      type: Array,
      default: undefined,
      edit: "input-text", //需要修改的项
      label: "配置transfertitle文字",
      description: "配置transfertitle文字",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置按钮文字
     */
    buttonTexts: {
      type: Array,
      default: () => ["Source", "Target"],
      edit: "input-text", //需要修改的项
      label: "配置按钮文字",
      description: "配置按钮文字",
      isExpression: false,
      isI18n: false,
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
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseWidgetDefinition.methodsDefinition.supports],
  },
};
