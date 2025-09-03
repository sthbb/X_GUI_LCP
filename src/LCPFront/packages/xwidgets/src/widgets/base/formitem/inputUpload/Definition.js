import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CInputImg",
  label: "CInputImg", //程序的显示名称
  description: "图片上传组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  propsDefinition: {
    ...baseFormItemDefinition.propsDefinition,
    /**
     * 是否显示已上传文件列表
     */
    showFileList: {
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
      label: "文件列表", //名称
      description: "是否显示已上传文件列表", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 图片类型
     */
    accept: {
      type: String,
      default: () => ".jpeg,.jpg,.png,.gif",
      required: false, //非必填
      edit: "input-text", //输入框
      label: "图片类型", //名称
      description: "图片类型", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    // valueFormate: {
    //   type: String,
    //   default: () => "", //目前支持后台传入Base64码
    //   required: false, //非必填
    //   edit: "input-text", //输入框
    //   label: "图片类型", //名称
    //   description: "图片类型", //描述
    //   isExpression: false, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    /**
     * 标签宽度
     */
    labelWidth: {
      type: [String, Number],
      default: () => "", //目前支持后台传入Base64码
      required: false, //非必填
      edit: "input-text", //输入框
      label: "图片类型", //名称
      description: "图片类型", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 图片是否禁用
     */
    disabled: {
      type: Boolean,
      default: false, //目前支持后台传入Base64码
      required: false, //非必填
      edit: "input-switch", //输入框
      label: "图片是否禁用", //名称
      description: "图片是否禁用", //描述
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
