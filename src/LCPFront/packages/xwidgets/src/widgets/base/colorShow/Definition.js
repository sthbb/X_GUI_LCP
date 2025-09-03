import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CColor",
  label: "CColor", //程序的显示名称
  description: "颜色显示",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "change",
        label: "值变化事件",
        description: "值变化事件",
      },
    ],
  },
};
