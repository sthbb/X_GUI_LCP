import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CDateTimeSelect",
  label: "CDateTimeSelect", //程序的显示名称
  description: "日期范围选择框",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 默认值
     */
    defaultValue: {
      type: [String, Array, Date], //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器

      label: "默认值", //名称
      description: "默认值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 时间选择模式
     * @values "datetimerange"|"datetime"
     */
    dateMode: {
      type: String, //类型
      default: () => "datetimerange",
      required: false, //非必填
      edit: "input-options", //选择或表达式编辑器
      options: [
        {
          label: "datetimerange",
          value: "datetimerange",
        },
        {
          label: "datetime",
          value: "datetime",
        },
      ], //属性的选项

      label: "时间选择模式", //名称
      description: "时间选择模式", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 显示在输入框中的格式
     */
    format: {
      type: String, //类型
      required: false, //非必填
      default: () => "YYYY-MM-DD HH:mm:ss", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "显示在输入框中的格式", //名称
      description: "显示在输入框中的格式", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 绑定的值格式
     */
    valueFormat: {
      type: String, //类型
      required: false, //非必填
      default: () => "YYYY-MM-DD HH:mm:ss", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "绑定的值格式", //名称
      description: "绑定的值格式", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否可清除
     */
    clearable: {
      type: Boolean, //类型
      required: false, //非必填
      default: true, //默认值
      edit: "input-options", //选择或表达式编辑器
      label: "是否可清楚", //名称
      options: [
        { label: "是", value: "是" },
        { label: "否", value: "否" },
      ],
      description: "是否可清楚", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 时间初始值默认范围,传入的是到今天为止的间隔的天数
     */
    rangeDays: {
      type: Number, //类型
      required: false, //非必填
      default: undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "时间初始值默认范围", //名称
      description: "", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 设置快捷选项
     */
    shortcuts: {
      type: String, //类型
      required: false, //非必填
      default: undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "快捷选项", //名称
      description: "", //描述快捷选项
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否禁用
     */
    disabled: {
      type: Boolean, //类型
      required: false, //非必填
      default: false, //默认值
      edit: "input-switch", //选择或表达式编辑器
      label: "是否禁用", //名称
      description: "是否禁用", //描述快捷选项
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 标签宽度
     */
    labelWidth: {
      type: [String, Number],
      default: () => "", //目前支持后台传入Base64码
      required: false, //非必填
      edit: "input-text", //输入框
      label: "图片类型", //名称
      description: "图片类型", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    supports: [...baseFormItemDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseFormItemDefinition.eventsDefinition.supports],
  },
};
