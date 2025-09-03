import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CColorPicker",
  label: "CColorPicker", //程序的显示名称
  description: "颜色选择器",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //默认值
    // defaultValue: {
    //   type: String, //类型
    //   required: false, //非必填
    //   default: () => undefined, //默认值
    //   edit: "input-text-expression", //选择或表达式编辑器
    //   label: "默认值", //名称
    //   description: "默认值", //描述
    //   isExpression: true, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    /**
     * 颜色格式
     * @values "hsl"|"hsv"|"hex"|"rgb"
     */
    format: {
      type: Array, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-options", //选择或表达式编辑器
      options: [
        {
          label: "hsl",
          value: "hsl",
        },
        {
          label: "hsv",
          value: "hsv",
        },
        {
          label: "hex",
          value: "hex",
        },
        {
          label: "rgb",
          value: "rgb",
        },
      ],
      label: "颜色格式", //名称

      description: "写入v-model的颜色的格式", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 预定义颜色
     */
    presetColors: {
      type: Array, //类型
      required: false, //非必填
      default: () => [], //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "预定义颜色", //名称
      description: "预定义颜色", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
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
