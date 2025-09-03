import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CInputTextarea",
  label: "CInputTextarea", //程序的显示名称
  description: "多行输入框组件",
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
     * 是否开启计数
     */
    showWordLimit: {
      //是否显示统计字数
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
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

      label: "计数器", //名称
      description: "是否开启计数", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 限制输入最多文字数量
     */
    maxLength: {
      type: Number, //类型
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "最大字数", //名称
      description: "限制输入最多文字数量", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 限制输入最少文字数量
     */
    minLength: {
      type: Number, //类型
      required: false, //非必填
      edit: "input-text", //选择或表达式编辑器
      label: "最小字数", //名称
      description: "限制输入最少文字数量", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 高度是否自适应
     */
    autosize: {
      type: [Boolean, Object],
      default: () => false, //默认值
      required: false, //非必填
      edit: "input-switch", //开关，关闭后出现两个数字输入框
      label: "最小展示行数", //名称
      description: "限制输入框大小", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 输入框占位文本
     */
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
    supports: [...baseFormItemDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [...baseFormItemDefinition.eventsDefinition.supports],
  },
};
