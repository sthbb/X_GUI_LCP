import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CPagination",
  label: "pagination", //程序的显示名称
  description: "分页组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    total: {
      type: Number,
      default: null,
      edit: "input-number", //选择或表达式编辑器
      label: "配置分页总数", //名称
      description: "配置分页总数", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    pageSize: {
      type: Number,
      default: null,
      edit: "input-number",
      label: "配置分页页码数",
      description: "配置分页页码数",
      isExpression: false,
      isI18n: false,
    },
    defaultPageSize: {
      type: Number,
      default: null,
      edit: "input-number",
      label: "配置分页默认页码数",
      description: "配置分页默认页码数",
      isExpression: false,
      isI18n: false,
    },
    currentPage: {
      type: Number,
      default: null,
      edit: "input-number",
      label: "配置分页页码",
      description: "配置分页页码",
      isExpression: false,
      isI18n: false,
    },
    defaultCurrentPage: {
      type: Number,
      default: null,
      edit: "input-number",
      label: "配置分页默认页码",
      description: "配置分页默认页码",
      isExpression: false,
      isI18n: false,
    },
    pageCount: {
      type: Number,
      default: null,
      edit: "input-number",
      label: "配置分页展示的页码数",
      description: "配置分页展示的页码数",
      isExpression: false,
      isI18n: false,
    },
    pagerCount: {
      type: Number,
      // validator: (value) => { //需要修改的项
      //   return (
      //     typeof value === "number" &&
      //     Math.trunc(value) === value &&
      //     value > 4 &&
      //     value < 22 &&
      //     value % 2 === 1
      //   );
      // },
      default: 7,
      edit: "input-numbers",
      label: "配置页码数验证规则",
      description: "配置页码数验证规则",
      isExpression: true, //需要修改的项
      isI18n: false,
    },
    layout: {
      type: Array,
      default: () => ["prev", "pager", "next", "jumper", "->", "total"],
      options: [
        {
          label: "prev",
          value: "prev",
        },
        {
          label: "pager",
          value: "pager",
        },
        {
          label: "next",
          value: "next",
        },
        {
          label: "jumper",
          value: "jumper",
        },
        {
          label: "->",
          value: "->",
        },
        {
          label: "total",
          value: "total",
        },
      ],
      edit: "input-options",
      label: "配置分页可选项",
      description: "配置分页可选项",
      isExpression: false,
      isI18n: false,
    },
    pageSizes: {
      type: Array,
      default: () => [10, 20, 30, 40, 50, 100],
      options: [
        {
          label: 10,
          value: 10,
        },
        {
          label: 20,
          value: 20,
        },
        {
          label: 30,
          value: 30,
        },
        {
          label: 40,
          value: 40,
        },
        {
          label: 50,
          value: 50,
        },
        {
          label: 100,
          value: 100,
        },
      ],
      edit: "input-options",
      label: "配置分页页数选项",
      description: "配置分页页数选项",
      isExpression: false,
      isI18n: false,
    },
    popperClass: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置弹框的pop样式类名",
      description: "配置弹框的pop样式类名",
      isExpression: false,
      isI18n: false,
    },
    prevText: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置上一页展示的文字",
      description: "配置上一页展示的文字",
      isExpression: false,
      isI18n: false,
    },
    prevIcon: {
      type: [String, Object, Array],
      default: "",
      edit: "input-text",
      label: "配置上一页展示的icon",
      description: "配置上一页展示的icon",
      isExpression: false,
      isI18n: false,
    },
    nextText: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置下一页展示的文字",
      description: "配置下一页展示的文字",
      isExpression: false,
      isI18n: false,
    },
    nextIcon: {
      type: [String, Object, Function],
      default: "",
      edit: "input-text",
      label: "配置下一页展示的icon",
      description: "配置下一页展示的icon",
      isExpression: false,
      isI18n: false,
    },
    small: {
      type: Boolean,
      default: false,
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ],
      edit: "input-switch",
      label: "配置是否展示小模式",
      description: "配置是否展示小模式",
      isExpression: false,
      isI18n: false,
    },
    background: {
      type: Boolean,
      default: false,
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ],
      edit: "input-switch",
      label: "配置是否显示背景",
      description: "配置是否显示背景",
      isExpression: false,
      isI18n: false,
    },
    disabled: {
      type: Boolean,
      default: false,
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ],
      edit: "input-switch",
      label: "配置是否禁用",
      description: "配置是否禁用",
      isExpression: false,
      isI18n: false,
    },
    hideOnSinglePage: {
      type: Boolean,
      default: false,
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ],
      edit: "input-switch",
      label: "配置是否展示简单分页",
      description: "配置是否展示简单分页",
      isExpression: false,
      isI18n: false,
    },
    class: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置样式类名",
      description: "配置样式类名",
      isExpression: false,
      isI18n: false,
    },
  },
};
