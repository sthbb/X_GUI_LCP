import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CTabs",
  label: "tabs", //程序的显示名称
  description: "tabs",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    tabs: {
      type: Array,
      default: () => [],
      options: [],
      edit: "input-options", //选择或表达式编辑器  // 需要修改的项
      label: "配置子级内容", //名称
      description: "配置子级内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    tabsClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置tab样式类名",
      description: "配置tab样式类名",
      isExpression: false,
      isI18n: false,
    },
    contentClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置内容样式类名",
      description: "配置内容样式类名",
      isExpression: false,
      isI18n: false,
    },
    showTipClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置提示容器样式类名",
      description: "配置提示容器样式类名",
      isExpression: false,
      isI18n: false,
    },
    toolbarClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置工具栏容器样式类名",
      description: "配置工具栏容器样式类名",
      isExpression: false,
      isI18n: false,
    },
    style: {
      type: Object,
      default: () => {},
      edit: "input-text", //需要修改的项
      label: "配置样式",
      description: "配置样式",
      isExpression: false,
      isI18n: false,
    },
    activeKey: {
      type: [String, Number],
      default: 0,
      edit: "input-options", //需要修改的项
      label: "配置选中的项",
      description: "配置选中的项",
      isExpression: false,
      isI18n: false,
    },
    defaultKey: {
      type: [String, Number],
      default: 0,
      edit: "input-options", //需要修改的项
      label: "配置默认选中的项",
      description: "配置默认选中的项",
      isExpression: false,
      isI18n: false,
    },
    draggable: {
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
      label: "是否拖拽",
      description: "是否拖拽",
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
      label: "是否禁用",
      description: "是否禁用",
      isExpression: false,
      isI18n: false,
    },
    showTip: {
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
      label: "是否显示提示",
      description: "是否显示提示",
      isExpression: false,
      isI18n: false,
    },
    tabsMode: {
      type: String,
      default: "line",
      options: [
        {
          label: "line",
          value: "line",
        },
        {
          label: "card",
          value: "card",
        },
        {
          label: "radio",
          value: "radio",
        },
        {
          label: "vertical",
          value: "vertical",
        },
        {
          label: "chrome",
          value: "chrome",
        },
        {
          label: "simple",
          value: "simple",
        },
        {
          label: "strong",
          value: "strong",
        },
        {
          label: "tiled",
          value: "tiled",
        },
        {
          label: "sidebar",
          value: "sidebar",
        },
      ],
      edit: "input-options",
      label: "配置展示模式",
      description: "配置展示模式",
      isExpression: false,
      isI18n: false,
    },
    sidePosition: {
      type: String,
      default: "left",
      options: [
        {
          label: "左边",
          value: "left",
        },
        {
          label: "右边",
          value: "right",
        },
      ],
      edit: "input-switch",
      label: "设置标签栏位置",
      description: "设置标签栏位置",
      isExpression: false,
      isI18n: false,
    },
    toolbar: {
      type: [Array, String],
      default: () => [],
      edit: "input-text", //需要修改的项
      label: "配置工具栏内容",
      description: "配置工具栏内容",
      isExpression: false,
      isI18n: false,
    },
    collapseOnExceed: {
      type: Number,
      default: null,
      edit: "input-number",
      label: "当tabs超出多少个时开始折叠",
      description:
        "当tabs超出多少个时开始折叠,注意:折叠模式下,不支持双击进行编辑功能,不支持拖拽",
      isExpression: false,
      isI18n: false,
    },
    collapseBtnLabel: {
      type: String,
      default: null,
      edit: "input-text",
      label: "用来设置折叠按钮的文字",
      description: "用来设置折叠按钮的文字",
      isExpression: false,
      isI18n: false,
    },
    editable: {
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
      label: "是否支持编辑",
      description: "是否支持编辑",
      isExpression: false,
      isI18n: false,
    },
    closable: {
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
      label: "是否支持删除",
      description: "是否支持删除",
      isExpression: false,
      isI18n: false,
    },
    addable: {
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
      label: "是否支持新增",
      description: "是否支持新增",
      isExpression: false,
      isI18n: false,
    },
    addBtnText: {
      type: String,
      default: null,
      edit: "input-text",
      label: "新增按钮文案",
      description: "新增按钮文案",
      isExpression: false,
      isI18n: false,
    },
    hideHeader: {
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
      label: "是否隐藏头部",
      description: "是否隐藏头部",
      isExpression: false,
      isI18n: false,
    },
    dataSource: {
      type: Object,
      default: () => undefined,
      edit: "input-text", //需要修改的项
      label: "配置数据来源",
      description: "配置数据来源",
      isExpression: false,
      isI18n: false,
    },
    arr: {
      type: Array,
      default: undefined,
      edit: "input-text", //需要修改的项
      label: "配置数据来源",
      description: "配置数据来源",
      isExpression: false,
      isI18n: false,
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseWidgetDefinition.methodsDefinition.supports],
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
