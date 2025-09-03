import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CEchart",
  label: "CEchart",
  description: "echart组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "chart", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 样式
     */
    style: {
      type: Object, //类型
      required: false, //必填
      default: () => {
        return {
          width: "100%",
          height: "500px",
        };
      }, //默认值
      label: "样式", //名称
      description: "样式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 图表配置
     */
    option: {
      type: Object, //类型
      required: false, //必填
      default: () => {
        return {
          xAxis: {
            type: "category",
            data: ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"],
          },
          yAxis: {
            type: "value",
          },
          series: [
            {
              data: [150, 230, 224, 218, 135, 147, 260],
              type: "line",
            },
          ],
        };
      }, //默认值
      label: "图表配置", //名称
      description: "图表配置", //描述
      isExpression: true, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 数据源
     */
    dataSource: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动

      edit: "input-api", //选择或表达式编辑器
      label: "禁用", //名称
      description: "是否禁用", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否禁用数据域链配置,默认不禁用
     */
    canAccessSuperData: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值(对于图表这里可能会有改动)
      options: [
        {
          label: "是",
          value: true,
        },
        {
          label: "否",
          value: false,
        },
      ], //属性的选项

      edit: "input-switch", //选择或表达式编辑器
      label: "禁用数据域链", //名称
      description: "是否禁用数据域链", //描述

      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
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
