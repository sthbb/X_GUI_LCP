import { Definitions } from "@lcp/xwidgets";
const { baseWidgetDefinition } = Definitions;
import { Hooks } from "@lcp/xrenderer";

const { PaginationSettings } = Hooks;
export const Definition = {
  name: "CTable",
  label: "CTable", //程序的显示名称
  description: "表格组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseWidgetDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseWidgetDefinition.eventsDefinition.supports],
  },
};
