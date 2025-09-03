import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CIcon",
  label: "CIcon", //程序的显示名称
  description: "图标",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 配置图标
     */
    icon: {
      type: String,
      default: "Edit",
      edit: "input-text", //选择或表达式编辑器   //需要修改的项
      label: "图标", //名称
      description: "配置图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 配置图标名称
     */
    label: {
      type: String,
      default: "",
      edit: "input-text", //选择或表达式编辑器   //需要修改的项
      label: "图标名称", //名称
      description: "配置图标名称", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * pop效果
     * @values 'light'|'dark'
     */
    effect: {
      type: String,
      default: "light",
      edit: "input-text", //选择或表达式编辑器   //需要修改的项
      label: "pop效果", //名称
      description: "pop效果", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
};
