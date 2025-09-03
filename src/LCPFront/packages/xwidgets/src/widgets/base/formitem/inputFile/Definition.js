import { baseButtonDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CInputData",
  label: "CInputData", //程序的显示名称
  description: "数据导入组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseButtonDefinition.propsDefinition,
    /**
   * name
   */
    name: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "name", //名称
      description: "name", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * label
     */
    label: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "label", //名称
      description: "label", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    /**
     * 文件名绑定
     */
    fileName: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "文件名绑定", //名称
      description: "文件名绑定", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 表头映射关系
     */
    mapField: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "字段映射", //名称
      description: "表头字段映射", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否对文件进行处理
     */
    isHandle: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "对文件进行处理", //名称
      description: "是否对文件进行处理", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 文件接收类型属性
     */
    accept: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "指定文件格式", //名称
      description: "指定文件格式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 背景颜色
     */
    backgroundColor: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "背景颜色", //名称
      description: "背景颜色", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 文字颜色
     */
    color: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "文字颜色", //名称
      description: "文字颜色", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 边框颜色
     */
    borderColor: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "边框颜色", //名称
      description: "边框颜色", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 样式
     */
    style: {
      type: Object, //类型
      required: false, //非必填
      default: () => { }, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "样式", //名称
      description: "样式", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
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
        name: "click",
        label: "点击事件",
        description: "点击事件",
      },
    ],
  },
};
