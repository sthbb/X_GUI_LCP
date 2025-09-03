import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CTooltips",
  label: "CTooltips", //程序的显示名称
  description: "文字提示",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 鼠标移动上去pop样式
     * @values "light"|"dark"|
     */
    effect: {
      type: String,
      default: "light",
      options: [
        {
          label: "常规",
          value: "light",
        },
        {
          label: "暗黑",
          value: "dark",
        },
      ],
      edit: "input-switch",
      label: "pop样式",
      description: "鼠标移动上去pop样式",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 显示的内容
     */
    content: {
      type: String, //类型
      default: () => "",
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "显示的内容", //名称
      description: "显示的内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * Tooltips组件出现的位置
     * @values "top"|"bottom"|"left"|"right"
     */
    placement: {
      type: String, //类型
      default: () => "bottom",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "出现的位置", //名称
      description: "Tooltips组件出现的位置", //描述
      options: [
        {
          label: "top",
          value: "top",
        },
        {
          label: "bottom",
          value: "bottom",
        },
        {
          label: "left",
          value: "left",
        },
        {
          label: "right",
          value: "right",
        },
      ], //属性的选项
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 触发方式
     */
    trigger: {
      type: String, //类型
      default: () => "hover",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      label: "触发方式", //名称
      description: "触发方式", //描述
      options: [
        {
          label: "hover",
          value: "hover",
        },
        {
          label: "click",
          value: "click",
        },
        {
          label: "focus",
          value: "focus",
        },
        {
          label: "contextmenu",
          value: "contextmenu",
        },
      ], //属性的选项
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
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
     * content 中的内容是否作为 HTML 字符串处理
     */
    rawContent: {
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
      label: "是否是html字符串",
      description: "是否是html字符串",
      isExpression: false,
      isI18n: false,
    },
    // body: {
    //   type: Array, //类型
    //   required: false, //非必填
    //   default: () => [],
    //   required: false, //非必填
    //   edit: "input-text", //选择或表达式编辑器
    //   label: "需要渲染的组件", //名称
    //   description: "需要渲染的组件", //描述
    //   isExpression: false, // 是支持表达式
    //   isI18n: true, //是否支持多国语言
    // },

    body: {
      //type: Array, //类型
      required: false, //非必填
      //default: [], //默认值
      default: () => [],
    },
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      //   {
      //     name: "change",
      //     label: "值变化事件",
      //     description: "值变化事件",
      //   },
    ],
  },
};
