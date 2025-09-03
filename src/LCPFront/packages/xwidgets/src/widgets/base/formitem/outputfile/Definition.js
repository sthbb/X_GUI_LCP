import { baseButtonDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CExportData",
  label: "CExportData", //程序的显示名称
  description: "数据导出组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseButtonDefinition.propsDefinition,
    /**
     * 按钮类型
     */
    buttonType: {
      type: String, //类型
      required: false, //非必填
      default: () => "xlsx",
      edit: "input-options", //选择或表达式编辑器
      label: "按钮类型", //名称
      description: "按钮类型", //描述
      options: [
        {
          label: "primary",
          value: "primary",
        },
        {
          label: "success",
          value: "success",
        },
        {
          label: "info",
          value: "info",
        },
        {
          label: "warning",
          value: "warning",
        },
        {
          label: "danger",
          value: "danger",
        },
      ],
      //属性的选项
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
     * 需要导出的列,自定义导出列
     */
    columns: {
      type: Array,
      required: false,
      default: () => [],
      edit: "input-columns", //表格列编辑器
      label: "导出列", //名称
      description: "导出列", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 按钮图标
     */
    icon: {
      type: String, //类型
      required: false, //非必填
      default: () => undefined, //默认文件名
      edit: "input-text", //选择或表达式编辑器
      label: "按钮图标", //名称
      description: "按钮图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 数据映射名称
     */
    dataName: {
      type: String, //类型
      required: false, //非必填
      default: () => "records", //默认文件名
      edit: "input-text", //选择或表达式编辑器
      label: "数据名称", //名称
      description: "数据映射名称", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 导出文件名
     */
    fileName: {
      type: String, //类型
      required: false, //非必填
      default: () => "导出文件", //默认文件名
      edit: "input-text", //选择或表达式编辑器
      label: "文件名", //名称
      description: "导出文件名", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 是否使用下载文件原本的文件名
     */
    useSelfFileName: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false,
      edit: "input-switch", //选择或表达式编辑器
      label: "使用下载文件原本的文件名", //名称
      description: "是否使用下载文件原本的文件名", //描述
      //属性的选项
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
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否预览
     */
    // isPreview: {
    //   type: Boolean, //类型
    //   required: false, //非必填
    //   default: () => false,
    //   edit: "input-switch", //选择或表达式编辑器
    //   label: "文件类型", //名称
    //   description: "是否预览", //描述
    //   //属性的选项
    //   options: [
    //     {
    //       label: "是",
    //       value: true,
    //     },
    //     {
    //       label: "否",
    //       value: false,
    //     },
    //   ],
    //   isExpression: false, // 是支持表达式
    //   isI18n: false, //是否支持多国语言
    // },
    /**
     * 是否禁用
     */
    disabled: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false,
      edit: "input-switch", //选择或表达式编辑器
      label: "禁用", //名称
      description: "是否禁用", //描述
      //属性的选项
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
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 导出文件类型
     */
    type: {
      type: String, //类型
      required: false, //非必填
      default: () => "xlsx",
      edit: "input-options", //选择或表达式编辑器
      label: "文件类型", //名称
      description: "导出文件类型", //描述
      //属性的选项
      options: [
        {
          label: "csv",
          value: "csv",
        },
        // {
        //   label: "html",
        //   value: "html",
        // },
        // {
        //   label: "xml",
        //   value: "xml",
        // },
        // {
        //   label: "txt",
        //   value: "txt",
        // },
      ],
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 直接给出数据进行导出
     */
    source: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-api", //选择或表达式编辑器
      label: "导出数据", //名称
      description: "直接给出数据进行导出", //描述
      isExpression: true, // 是支持表达式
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
      isI18n: true, //是否支持多国语言
    },
    /**
     * 数据源必填项
     */
    requireParams: {
      type: Object, //类型
      required: false, //非必填
      default: () => [], //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-text", //选择或表达式编辑器
      label: "必填项", //名称
      description: "导出文件的接口请求的必填项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
      label: "数据源", //名称
      description: "是否通过数据源获取导出数据", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否是模板导出（模板导出为true时 可以导出为空的数据）
     */
    isTemplate: {
      type: Boolean,
      required: false,
      default: () => false,
      edit: "input-columns", //表格列编辑器
      label: "模板导出", //名称
      description: "模板导出", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否直接下载文件流
     */
    downloadFileStream: {
      type: Boolean,
      required: false,
      default: () => false,
      edit: "input-columns", //表格列编辑器
      label: "下载文件流", //名称
      description: "下载文件流", //描述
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
      default: () => {}, //默认值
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
    supports: [
      ...baseButtonDefinition.methodsDefinition.supports,
      {
        name: "downloadSourceData2Excel",
        label: "直接给出数据进行导出Excel",
        description: "直接给出数据进行导出Excel",
      },
      {
        name: "downloadSourceData",
        label: "给出数据直接进行文件导出",
        description: "给出数据直接进行文件导出",
      },
    ],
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
