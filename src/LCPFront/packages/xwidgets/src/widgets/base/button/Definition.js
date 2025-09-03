import { baseButtonDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CButton",
  label: "Button", //程序的显示名称
  description: "按钮",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseButtonDefinition.propsDefinition,
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseButtonDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      ...baseButtonDefinition.eventsDefinition.supports,
      {
        name: "doClick",
      },
    ],
  },
};
