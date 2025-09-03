import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CNTabs",
  label: "tabs", //程序的显示名称
  description: "tabs",
  containerMode: "container ", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 配置子级内容
     */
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
    /**
     * 配置tab样式类名
     */
    tabsClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置tab样式类名",
      description: "配置tab样式类名",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置内容样式类名
     */
    contentClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置内容样式类名",
      description: "配置内容样式类名",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置提示容器样式类名
     */
    showTipClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置提示容器样式类名",
      description: "配置提示容器样式类名",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置工具栏容器样式类名
     */
    toolbarClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置工具栏容器样式类名",
      description: "配置工具栏容器样式类名",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置样式
     */
    style: {
      type: Object,
      default: () => {},
      edit: "input-text", //需要修改的项
      label: "配置样式",
      description: "配置样式",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置选中的项
     */
    activeKey: {
      type: [String, Number],
      default: 0,
      edit: "input-options", //需要修改的项
      label: "配置选中的项",
      description: "配置选中的项",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置默认选中的项
     */
    defaultKey: {
      type: [String, Number],
      default: 0,
      edit: "input-options", //需要修改的项
      label: "配置默认选中的项",
      description: "配置默认选中的项",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 是否拖拽
     */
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
    /**
     * 是否禁用
     */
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
    /**
     * 是否显示提示
     */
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
    /**
     * 配置展示模式
     * @values "line"|"card"|"radio"|"vertical"|"chrome"|"simple"|"strong"|"sidebar"|"tiled"
     */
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
    /**
     * 设置标签栏位置
     * @values "left"|"right"
     */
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
    /**
     * 是否是伸缩盒子
     */
    isFlex: {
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
      label: "伸缩盒子",
      description: "是否伸缩盒子",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 是否显示工具栏
     */
    isToolbar: {
      type: Boolean,
      default: true,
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
      label: "工具栏",
      description: "是否显示工具栏",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置工具栏内容
     */
    toolbar: {
      type: [Array, String],
      default: () => [],
      edit: "input-text", //需要修改的项
      label: "配置工具栏内容",
      description: "配置工具栏内容",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 当tabs超出多少个时开始折叠
     */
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
    /**
     * 用来设置折叠按钮的文字
     */
    collapseBtnLabel: {
      type: String,
      default: null,
      edit: "input-text",
      label: "用来设置折叠按钮的文字",
      description: "用来设置折叠按钮的文字",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 是否支持编辑
     */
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
    /**
     * 是否支持删除
     */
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
    /**
     * 是否支持新增
     */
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
    /**
     * 新增按钮文案
     */
    addBtnText: {
      type: String,
      default: null,
      edit: "input-text",
      label: "新增按钮文案",
      description: "新增按钮文案",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 是否隐藏头部
     */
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
    /**
     * 配置数据来源
     */
    dataSource: {
      type: Object,
      default: () => undefined,
      edit: "input-text", //需要修改的项
      label: "配置数据来源",
      description: "配置数据来源",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 当有默认选项时候,是否初始化数据
     */
    isInitData: {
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
      label: "是否初始化数据",
      description: "当有默认选项时候",
      isExpression: false,
      isI18n: false,
    },
    // arr: {
    //   type: Array,
    //   default: undefined,
    //   edit: "input-text", //需要修改的项
    //   label: "配置数据来源",
    //   description: "配置数据来源",
    //   isExpression: false,
    //   isI18n: false,
    // },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      {
        name: "reloadTabs",
        args: []
      }
    ]
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "tabclick",
        label: "行点击事件",
        description: "行点击事件",
      }
    ],
  },
};
