import { Definitions } from "@lcp/xwidgets";
const { baseFormItemDefinition } = Definitions;
export const Definition = {
  name: "CInputFileId",
  label: "InputFileId", //程序的显示名称
  description: "文件Id生成组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //表达式的生成规则
    generateRule: {
      type: String,
      default: () => undefined,
    },
    //默认值
    defaultValue: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器

      label: "默认值", //名称
      description: "默认值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //输入框样式
    inputStyle: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器
      label: "输入框样式", //名称
      description: "输入框样式", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //输入框占位文本
    placeholder: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "输入框占位文本", //名称
      description: "输入框占位文本", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseFormItemDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      ...baseFormItemDefinition.eventsDefinition.supports,
      {
        name: "change",
        label: "值变化事件",
        description: "值变化事件",
      },
    ],
  },
};
