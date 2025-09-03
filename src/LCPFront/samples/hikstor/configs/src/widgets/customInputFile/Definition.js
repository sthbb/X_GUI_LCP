import { Definitions } from "@lcp/xwidgets";
const { baseFormItemDefinition } = Definitions;
export const Definition = {
  name: "CInputData",
  label: "CInputData", //程序的显示名称
  description: "参数规格管理定制化导入组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,

    //表头映射关系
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
    //上传文件接口
    receiver: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "上传文件接口", //名称
      description: "上传文件接口", //描述
      isExpression: false, // 是支持表达式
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
    supports: [],
  },
};
