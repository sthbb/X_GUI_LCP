import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CNFlex",
  label: "nflex", //程序的显示名称
  description: "伸缩盒子",
  containerMode: "none", //是否是容器组件 none | container | form | app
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
      edit: "input-text", //选择或表达式编辑器   //需要修改的项
      label: "配置子级项内容", //名称
      description: "配置子级项内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 配置子项横向轴展示的位置
     * @values 'start'|'flex-start'|'center'|'end'|'flex-end'|'space-around'|'space-between'|'space-between'|'space-evenly'
     */
    justify: {
      type: String,
      default: "center",
      options: [
        {
          label: "flex-start",
          value: "flex-start",
        },
        {
          label: "center",
          value: "center",
        },
        {
          label: "flex-end",
          value: "flex-end",
        },
        {
          label: "space-around",
          value: "space-around",
        },
        {
          label: "space-between",
          value: "space-between",
        },
      ],
      edit: "input-switch",
      label: "配置子项横向轴展示的位置",
      description: "配置子项横向轴展示的位置",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置子项纵向轴展示的位置
     * @values 'stretch'|'start'|'flex-start'|'center'|'end'|'flex-end'|'baseline'
     */
    alignItems: {
      type: String,
      default: "center",
      options: [
        {
          label: "flex-start",
          value: "flex-start",
        },
        {
          label: "center",
          value: "center",
        },
        {
          label: "flex-end",
          value: "flex-end",
        },
        {
          label: "stretch",
          value: "stretch",
        },
        {
          label: "baseline",
          value: "baseline",
        },
      ],
      edit: "input-switch",
      label: "配置子项纵向轴展示的位置",
      description: "配置子项纵向轴展示的位置",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置子项排列方向
     * @values 'row'|'column'
     */
    direction: {
      type: String,
      default: "row",
      options: [
        {
          label: "row",
          value: "row",
        },
        {
          label: "column",
          value: "column",
        },
        {
          label: "row-reverse",
          value: "row-reverse",
        },
        {
          label: "column-reverse",
          value: "column-reverse",
        },
      ],
      edit: "input-switch",
      label: "配置子项排列方向",
      description: "配置子项排列方向",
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
