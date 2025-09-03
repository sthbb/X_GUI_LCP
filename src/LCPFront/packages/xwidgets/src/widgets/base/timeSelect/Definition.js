import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CTimeSelect",
  label: "时间选择器",
  description: "时间选择器",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 文本框可输入
     */
    editable: {
      type: Boolean,
      default: true,
      required: false,
      edit: "input-switch",
      label: "文本框可输入",
      description: "文本框可输入",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 是否显示清除按钮
     */
    clearable: {
      type: Boolean,
      default: true,
      required: false,
      edit: "input-switch",
      label: "是否显示清除按钮",
      description: "是否显示清除按钮",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 占位文本
     */
    placeholder: {
      type: String,
      default: () => undefined,
      required: false,
      edit: "input-text",
      label: "占位文本",
      description: "占位文本",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 输入框尺寸
     * @values 'large'|'default'|'small'
     */
    size: {
      type: String,
      default: "default",
      required: false,
      edit: "input-options",
      label: "输入框尺寸",
      description: "输入框尺寸",
      isExpression: false,
      isI18n: true,
      options: [
        { label: "large", value: "large" },
        { label: "default", value: "default" },
        { label: "small", value: "small" },
      ],
    },
    /**
     * 原生属性
     */
    name: {
      type: String,
      default: "",
      required: false,
      edit: "input-text",
      label: "原生属性",
      description: "原生属性",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 原生属性
     */
    label: {
      type: String,
      default: "",
      required: false,
      edit: "input-text",
      label: "",
      description: "原生属性",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 自定义前缀图标
     */
    prefixIcon: {
      type: String,
      default: "Clock",
      required: false,
      edit: "input-text",
      label: "自定义前缀图标",
      description: "自定义前缀图标",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 自定义清除图标
     */
    clearIcon: {
      type: String,
      default: "CircleClose",
      required: false,
      edit: "input-text",
      label: "自定义清除图标",
      description: "自定义清除图标",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 开始时间
     */
    start: {
      type: String,
      default: "09:00",
      required: false,
      edit: "input-text",
      label: "开始时间",
      description: "开始时间",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 结束时间
     */
    end: {
      type: String,
      default: "18:00",
      required: false,
      edit: "input-text",
      label: "结束时间",
      description: "结束时间",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 间隔时间
     */
    step: {
      type: String,
      default: "00:30",
      required: false,
      edit: "input-text",
      label: "间隔时间",
      description: "间隔时间",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 最早时间点，早于该时间的时间段将被禁用
     */
    minTime: {
      type: String,
      default: "",
      required: false,
      edit: "input-text",
      label: "最早时间点，早于该时间的时间段将被禁用",
      description: "最早时间点，早于该时间的时间段将被禁用",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 最晚时间点，晚于该时间的时间段将被禁用
     */
    maxTime: {
      type: String,
      default: "",
      required: false,
      edit: "input-text",
      label: "最晚时间点，晚于该时间的时间段将被禁用",
      description: "最晚时间点，晚于该时间的时间段将被禁用",
      isExpression: false,
      isI18n: true,
    },
    /**
     * 设置时间格式
     */
    format: {
      type: String,
      default: "HH:mm",
      required: false,
      edit: "input-text",
      label: "设置时间格式",
      description: "设置时间格式",
      isExpression: false,
      isI18n: true,
    },
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [],
  },
};
