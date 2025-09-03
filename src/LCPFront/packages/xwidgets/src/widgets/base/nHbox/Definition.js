import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CHBox",
  label: "hbox", //程序的显示名称
  description: "hbox布局容器",
  containerMode: "container", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 配置子级项内容
     */
    body: {
      type: [Array, String],
      default: () => [],
      edit: "input-text", //选择或表达式编辑器 //需要修改的项
      label: "配置子级项内容", //名称
      description: "配置子级项内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 配置水平间距
     * @values "none"|"xs"|'sm'|'base'|'md'|'lg'
     */
    gap: {
      type: String,
      default: "base",
      options: [
        {
          label: "none",
          value: "none",
        },
        {
          label: "xs",
          value: "xs",
        },

        {
          label: "sm",
          value: "sm",
        },
        {
          label: "base",
          value: "base",
        },
        {
          label: "md",
          value: "md",
        },
        {
          label: "lg",
          value: "lg",
        },
      ],
      edit: "input-options",
      label: "配置水平间距",
      description: "配置grid间距",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置水平对齐方式
     * @values "left"|"right"|'center'|'between'
     */
    align: {
      type: String,
      default: "left",
      options: [
        {
          label: "left",
          value: "left",
        },
        {
          label: "right",
          value: "right",
        },
        {
          label: "center",
          value: "center",
        },
        {
          label: "between",
          value: "between",
        },
      ],
      edit: "input-options",
      label: "配置水平对齐方式",
      description: "配置水平对齐方式",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置垂直对齐方式
     * @values "top"|"middle"|'bottom'|'baseline'
     */
    valign: {
      type: String,
      default: "top",
      options: [
        {
          label: "top",
          value: "top",
        },
        {
          label: "middle",
          value: "middle",
        },
        {
          label: "bottom",
          value: "bottom",
        },
        {
          label: "baseline",
          value: "baseline",
        },
      ],
      edit: "input-options",
      label: "配置垂直对齐方式",
      description: "配置垂直对齐方式",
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
  },
};
