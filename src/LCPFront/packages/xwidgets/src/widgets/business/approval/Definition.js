import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CApproval",
  label: "CApproval", //程序的显示名称
  description: "审核配置",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    //默认值
    defaultValue: {
      type: [String, Array], //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text-expression", //选择或表达式编辑器
      label: "默认值", //名称
      description: "默认值", //描述
      isExpression: true, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },

    //用户自定义样式
    style: {
      type: Object,
      required: false,
      default: undefined,
      edit: "input-text",
      label: "样式",
      description: "自定义组件样式",
      isExpression: false,
      isI18n: false,
    }, //审核状态是否显示
    type: {
      type: String, //类型
      required: false, //非必填
      default: () => "edit", //默认值
      edit: "input-switch", //选择或表达式编辑器
      options: [
        {
          label: "查看",
          value: "see",
        },
        {
          label: "编辑",
          value: "edit",
        },
      ],
      label: "显示审核状态", //名称
      description: "是否显示审核状态", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //审核状态是否显示
    showState: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-api", //选择或表达式编辑器
      label: "显示审核状态", //名称
      description: "是否显示审核状态", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //审核人员
    approvers: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-api", //选择或表达式编辑器
      label: "审核人员", //名称
      description: "审核人员数据源", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    //数据源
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
  },
  //方法的定义
  methodsDefinition: {},
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [],
  },
};
