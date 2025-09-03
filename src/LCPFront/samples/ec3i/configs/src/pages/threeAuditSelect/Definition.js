import { Definitions } from "@lcp/xwidgets";
const { baseWidgetDefinition } = Definitions;
export const Definition = {
  name: "threeAuditSelect",
  label: "threeAuditSelect", //程序的显示名称
  description: "threeAuditSelect",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "create", //是否创建自身数据域 use | create
  // 属性定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition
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
