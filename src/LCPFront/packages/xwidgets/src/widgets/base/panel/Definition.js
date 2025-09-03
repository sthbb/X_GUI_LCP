import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CPanel",
  label: "panel", //程序的显示名称
  description: "Panel 面板",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    headerClassName: {
      type: String,
      default: "",
      edit: "input-text", //选择或表达式编辑器
      label: "配置头部区域样式类名", //名称
      description: "配置头部区域样式类名", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    footerClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置底部区域样式类名",
      description: "配置底部区域样式类名",
      isExpression: false,
      isI18n: false,
    },
    bodyClassName: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置内容区域样式类名",
      description: "配置内容区域样式类名",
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
    title: {
      type: String,
      default: "",
      edit: "input-text",
      label: "配置标题",
      description: "配置标题",
      isExpression: false,
      isI18n: false,
    },
    header: {
      type: [Object, String],
      default: null,
      edit: "input-text", //需要修改的项
      label: "配置头部内容",
      description: "配置头部内容",
      isExpression: false,
      isI18n: false,
    },
    body: {
      type: [Object, String],
      default: null,
      edit: "input-text", //需要修改的项
      label: "配置子级项内容",
      description: "配置子级项内容",
      isExpression: false,
      isI18n: false,
    },
    toolbar: {
      type: Array,
      default: [],
      edit: "input-text", //需要修改的项
      label: "配置底部内容",
      description: "配置底部内容",
      isExpression: false,
      isI18n: false,
    },
    affixFooter: {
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
      label: "是否固定底部容器",
      description: "是否固定底部容器",
      isExpression: false,
      isI18n: false,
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
    supports: [],
  },
};
