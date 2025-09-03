import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
    name: "CThemeSetting",
    label: "CThemeSetting", //程序的显示名称
    description: "主题设置",
    containerMode: "none", //是否是容器组件 none | container | form | app
    scopedMode: "use", //是否创建自身数据域 use | create
    //属性的定义
    propsDefinition: {
      ...baseWidgetDefinition.propsDefinition,
      mode: {
        type: String,
        default: "right",
        options: [
          {
            label: "左边",
            value: "left  ",
          },
          {
            label: "右边",
            value: "right ",
          },
          {
            label: "交替",
            value: "alternate ",
          },
        ],
        edit: "input-switch", //选择或表达式编辑器
        label: "配置指定文字相对于时间轴的位置", //名称
        description: "配置指定文字相对于时间轴的位置", //描述
        isExpression: false, // 是支持表达式
        isI18n: false, //是否支持多国语言
      },
      direction: {
        type: String,
        default: "vertical",
        options: [
          {
            label: "横向",
            value: "vertical ",
          },
          {
            label: "纵向",
            value: "horizontal",
          },
        ],
        edit: "input-switch",
        label: "配置时间轴方向",
        description: "配置时间轴方向",
        isExpression: false,
        isI18n: false,
      },
      items: {
        type: Array,
        default: [],
        edit: "input-text", //需要修改的项
        label: "配置节点数据",
        description: "配置节点数据",
        isExpression: false,
        isI18n: false,
      },
      reverse: {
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
        label: "配置是否根据时间倒序显示",
        description: "配置是否根据时间倒序显示",
        isExpression: false,
        isI18n: false,
      },
      format: {
        type: String,
        default: "YYYY-MM-DD",
        edit: "input-text", //需要修改的项
        label: "配置时间格式",
        description: "配置时间格式",
        isExpression: false,
        isI18n: false,
      },
      dataSource: {
        type: Object,
        default: ()=>undefined,
        edit: "input-text", //需要修改的项
        label: "配置数据来源",
        description: "配置数据来源",
        isExpression: false,
        isI18n: false,
      },
      style: {
        type: Object,
        default: {},
        edit: "input-text", //需要修改的项
        label: "配置样式",
        description: "配置样式",
        isExpression: false,
        isI18n: false,
      },
    },
  };
  