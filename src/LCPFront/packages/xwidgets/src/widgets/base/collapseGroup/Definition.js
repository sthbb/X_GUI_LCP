import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CCollapseGroup",
  label: "collapseGroup", //程序的显示名称
  description: "折叠收缩容器父级",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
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
    /**
     * 配置展开项
     */
    activeKey: {
      type: [Array,String],
      default: () => [],
      options: [], //需要修改的项
      edit: "input-options", //需要修改的项
      label: "配置展开项",
      description: "配置展开项",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置显示手风琴效果
     */
    accordion: {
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
      label: "配置显示手风琴效果",
      description: "配置显示手风琴效果",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置图标
     */
    expandIcon: {
      type: [Object, Array, String],
      icon: "ArrowRightBold",
      edit: "input-text",
      label: "配置图标",
      description: "配置图标",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 配置图标位置
     * @values "left"|"right"
     */
    expandIconPosition: {
      type: String,
      default: "left",
      options: [
        {
          label: "左边",
          value: "left",
        },
        {
          label: "右边",
          value: "right",
        },
      ],
      edit: "input-options",
      label: "配置图标位置",
      description: "配置图标位置",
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
