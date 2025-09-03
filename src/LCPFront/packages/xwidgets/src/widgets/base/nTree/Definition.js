import { baseWidgetDefinition } from "@/registers/definitions";

export const Definition = {
  name: "CNInputTree",
  label: "InputTree", //程序的显示名称
  description: "树形组件",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create

  propsDefinition: {
    ...baseWidgetDefinition.propsDefinition,
    /**
     * 唯一标识每个树节点
     */
    nodeKey: {
      type: String,
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "唯一标识", //名称
      description: "唯一标识每个树节点", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 选中父节点是否自动选中子节点
     */
    autoCheckChildren: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => true, //默认值
      edit: "input-switch", //选择或表达式编辑器
      label: "父子节点是否互联", //名称
      description: "选中父节点是否自动选中子节点", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 是否展开所有节点
     */
    initiallyOpen: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "展开所有节点", //名称
      description: "是否展开所有节点", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 是否显示展开线
     */
    showOutLine: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "显示展开线", //名称
      description: "是否显示展开线", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 是否展示复选框
     */
    multiple: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "展示复选框", //名称
      description: "是否展示复选框", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 树形控件配置选项
     */
    prop: {
      type: Object, //类型
      required: false, //非必填
      default: () => {
        return { children: "children", label: "label" };
      }, //默认值   true:展开所有    false:不展开
      edit: "input-text", //选择或表达式编辑器
      label: "配置选项", //名称
      description: "树形控件配置选项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 是否可拖拽
     */
    draggable: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "是否可拖拽", //名称
      description: "是否可拖拽", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 获取树形控件展示数据
     */
    initApi: {
      type: Object, //类型
      required: true, //必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-api", //选择或表达式编辑器
      label: "初始化Api", //名称
      description: "获取树形控件展示数据", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 节点前置图标
     */
    preIcon: {
      type: String, //类型
      required: false, //非必填
      default: () => "Edit", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "节点前置图标", //名称
      description: "节点前置图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 新增选项
     */
    creatable: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "新增选项", //名称
      description: "新增选项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 新增按钮图标
     */
    addIcon: {
      type: String, //类型
      required: false, //非必填
      default: () => "plus", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "新增按钮图标", //名称
      description: "新增按钮图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 修改选项
     */
    editable: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "修改选项", //名称
      description: "修改选项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 编辑按钮图标
     */
    editIcon: {
      type: String, //类型
      required: false, //非必填
      default: () => "Edit", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "编辑按钮图标", //名称
      description: "编辑按钮图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 删除选项
     */
    removable: {
      type: Boolean, //类型
      required: false, //非必填
      default: () => false, //默认值   true:展开所有    false:不展开
      edit: "input-switch", //选择或表达式编辑器
      label: "删除选项", //名称
      description: "删除选项", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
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
    },
    /**
     * 删除按钮图标
     */
    deleteIcon: {
      type: String, //类型
      required: false, //非必填
      default: () => "delete", //默认值
      edit: "input-text", //选择或表达式编辑器
      label: "删除按钮图标", //名称
      description: "删除按钮图标", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
    /**
     * 选项组
     */
    options: {
      type: Array, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      edit: "input-options", //选择或表达式编辑器

      label: "选项组", //名称
      description: "选项组", //描述
      isExpression: false, // 是支持表达式
      isI18n: true, //是否支持多国语言
    },
    /**
     * 数据源
     */
    getCheckedData: {
      type: Object, //类型
      required: false, //非必填
      default: () => undefined, //默认值
      autoResolve: false, //是否自动解析,默认手动
      edit: "input-api", //选择或表达式编辑器
      label: "数据源", //名称
      description: "获取树形控件中被选中的数据", //描述
      isExpression: false, // 是支持表达式
      isI18n: false, //是否支持多国语言
    },
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [
      ...baseWidgetDefinition.methodsDefinition.supports,
      {
        name: "getCheckedNodes",
        args: {},
      },
      {
        name: "reloadAll",
      },
      {
        name: "reloadChecked",
      },
      {
        name: "getTreeData",
      },
    ],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      {
        name: "addNode",
        label: "新增点击事件",
        description: "新增点击事件",
      },
      {
        name: "editNode",
        label: "编辑点击事件",
        description: "编辑点击事件",
      },
      {
        name: "deleteNode",
        label: "删除点击事件",
        description: "删除点击事件",
      },
      {
        name: "nodeClick",
        label: "节点点击事件",
        description: "节点点击事件",
      },
    ],
  },
};
