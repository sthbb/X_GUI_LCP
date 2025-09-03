import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CButtonToolbar",
  label: "ButtonToolbar",
  description: "按钮工具栏",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    body: {
      //type: Array, //类型
      required: false, //非必填
      //default: [], //默认值
      default: () => [],
    },
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {},
};
