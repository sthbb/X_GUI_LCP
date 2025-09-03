import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CDropDown",
  label: "CDropDown", //程序的显示名称
  description: "下拉按钮组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 配置下拉按钮
     */
    buttons: {
      type: Array, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-options", //选择或表达式编辑器
      label: "配置下拉按钮", //名称
      description: "配置下拉按钮", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 设置左侧图标
     */
    icon: {
      type: String, //类型
      required: false, //非必填
      default: () => "", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "设置左侧图标", //名称
      description: "设置左侧图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 设置右侧图标
     */
    rightIcon: {
      type: String, //类型
      required: false, //非必填
      default: () => "", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "设置右侧图标", //名称
      description: "设置右侧图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 触发方式
     * @values "click"|"hover"
     */
    trigger: {
      type: String, //类型
      required: false, //非必填
      default: () => "click", //默认值
      options: [
        {
          label: "click",
          value: "click",
        },
        {
          label: "hover",
          value: "hover",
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

      edit: "input-options", //选择或表达式编辑器
      label: "触发方式", //名称
      description: "触发方式", //描述
      isExpression: true, // 是支持表达式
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
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseFormItemDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseFormItemDefinition.eventsDefinition.supports],
  },
};
