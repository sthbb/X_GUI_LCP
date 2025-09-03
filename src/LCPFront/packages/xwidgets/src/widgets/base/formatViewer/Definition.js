import { baseWidgetDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CformatViewer",
  label: "CformatViewer", //程序的显示名称
  description: "formatViewer组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 传入参数名
     */
    dataValue: {
      type: String,
      required: false,
      default: () => "",
      edit: "input-text",
      label: "参数名", //名称
      description: "传入参数名", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 格式
     */
    format: {
      type: String,
      required: true,
      default: "text",
      options: [
        {
          label: "text",
          value: "text",
        },
        {
          label: "javascript",
          value: "javascript",
        },
        {
          label: "xml",
          value: "xml",
        },
        {
          label: "html",
          value: "html",
        },
        {
          label: "json",
          value: "json",
        }
      ],
      edit: "input-options",
      label: "配置grid水平对齐方式",
      description: "配置grid水平对齐方式",
      isExpression: false,
      isI18n: false,
    },
    /**
     * 是否是表单项
     */
    isFormItem: {
      type: Boolean, //类型
      required: false, //非必填
      default: false, //默认值
      edit: "input-text-expression", //选择或表达式编辑器

      label: "默认值", //名称
      description: "默认值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,

      {
        name: "searchEvent",
        args: [],
      },
      {
        name: "searchNextEvent",
        args: [],
      },
      {
        name: "searchPreviousEvent",
        args: [],
      },
    ],
  },

  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "rowclick",
        label: "行点击事件",
        description: "行点击事件",
      },
    ],
  },
};
