import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CGrid2D",
  label: "grid2d", //程序的显示名称
  description: "grid2d布局容器",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 配置子级项内容
     */
    grids: {
      type: [Array, String],
      default: () => [],
      edit: "input-text", //选择或表达式编辑器 //需要修改的项
      label: "配置子级项内容", //名称
      description: "配置子级项内容", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 配置格子水平划分为几个区域
     * @values 1|2|3|4|5|6|7|8|9|10|11|12
     */
    cols: {
      type: Number,
      default: 12,
      options: [
        {
          label: 1,
          value: 1,
        },
        {
          label: 2,
          value: 2,
        },
        {
          label: 3,
          value: 3,
        },
        {
          label: 4,
          value: 4,
        },
        {
          label: 5,
          value: 5,
        },
        {
          label: 6,
          value: 6,
        },
        {
          label: 7,
          value: 7,
        },
        {
          label: 8,
          value: 8,
        },
        {
          label: 9,
          value: 9,
        },
        {
          label: 10,
          value: 10,
        },
        {
          label: 11,
          value: 11,
        },
        {
          label: 12,
          value: 12,
        },
      ],
      edit: "input-option",
      label: "配置格子水平划分为几个区域",
      description: "配置格子水平划分为几个区域",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置垂直水平间距
     */
    gap: {
      type: [String, Number],
      default: '10px',
      edit: "input-text",
      label: "配置垂直水平间距",
      description: "配置垂直水平间距",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置行间距
     */
    rowGap: {
      type: [String, Number],
      default: 0,
      edit: "input-text",
      label: "配置行间距",
      description: "配置行间距",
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
