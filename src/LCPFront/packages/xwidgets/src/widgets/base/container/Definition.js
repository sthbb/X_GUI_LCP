import { baseWidgetDefinition } from "@/registers/definitions";

export const Definition = {
  name: "CContainer",
  label: "container", //程序的显示名称
  description: "折叠收缩容器",
  containerMode: "container", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
    * @ignore
    */
    newDndKey: {
      type: String,
      default: undefined,
      edit: "input-text",
      label: "隐藏属性",
      description: "隐藏属性",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置父级标签类型
     */
    wrapperComponent: {
      type: String,
      default: "div",
      edit: "input-text", //选择或表达式编辑器
      label: "配置父级标签类型", //名称
      description: "配置父级标签类型", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 配置样式
     */
    style: {
      type: Object,
      default: () => { },
      edit: "input-text", //需要修改的项
      label: "配置样式",
      description: "配置样式",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置子级项内容
     */
    body: {
      type: [Array, String],
      default: () => [],
      edit: "input-text", //需要修改的项
      label: "配置子级项内容",
      description: "配置子级项内容",
      isExpression: false,
      isI18n: false,
    },
  },
  //方法的定义
  methodsDefinition: {
    supports: [...baseWidgetDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseWidgetDefinition.eventsDefinition.supports],
  },
};
