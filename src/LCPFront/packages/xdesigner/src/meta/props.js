import {
  htmlTags,
  paddingClass,
  displayTypes,
  positionTypes,
  flexWraps,
  overflows,
  wOrHSetting,
  stickyLocs,
  internalAlignment,
  gridGaps,
  gridAligns,
  gridVAligns,
  grids,
  grid2DAligns,
  grid2DVAligns,
  marginClass,
  tabsMode,
  borderRadius,
  borderSizes,
  borderStyles,
  marginList,
  shadowList,
} from "../components/utils/simpleSelectData";
import { deleteStyleProps } from "../components/utils/comData.js";
import { camelToHyphen } from "../components/utils/flexSettingInit";
import { Utils } from "@lcp/xwidgets";
const { getCommonStyle } = Utils;
const defaultStyle = [
  {
    propLabel: "common_style",
    propBind: "className",
    editor: "x-simple-select-v2",
    className: "flex-column",
    options: getCommonStyle().map((v) => {
      return { value: v, label: v };
    }),
    filterable: true,
  },
  {
    propLabel: "custom_style",
    propBind: "class",
    editor: "x-simple-select-v2",
    className: "flex-column",
    options: getCommonStyle(2).map((v) => {
      return { value: v, label: v };
    }),
    filterable: true,
  },
  {
    propLabel: "custom_border",
    propBind: "customStyle",
    editor: "x-style-border",
    className: "flex-column",
    options: borderSizes,
    sOptions: borderStyles,
    filterable: true,
    clearable: false,
  },
  {
    propLabel: "custom_border_radius",
    propBind: "customStyle",
    propChildBind: "borderRadius",
    editor: "x-border-radius",
    className: "flex-column",
    options: borderRadius,
    filterable: true,
    clearable: false,
  },
  {
    propLabel: "custom_margin",
    propBind: "customStyle",
    editor: "x-style-margin",
    className: "flex-column",
    options: marginList,
    filterable: true,
    clearable: false,
  },
  {
    propLabel: "custom_shadow",
    propBind: "customStyle",
    propChildBind: "boxShadow",
    editor: "x-style-shadow",
    className: "flex-column",
    defaultValue: "0px 0px 0px 0px transparent",
    options: shadowList,
    filterable: true,
    clearable: false,
  },
  {
    propLabel: "custom_background",
    propBind: "customStyle",
    propChildBind: "background",
    className: "flex-column",
    editor: "x-style-background",
    clearable: false,
  },
  {
    propLabel: "custom_self_style",
    className: "flex-column",
    propBind: "wrapperCustomStyle",
    editor: "x-style-bind",
  },
];
const _map = new Map();
_map.set("c-page", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        // {
        //   propLabel: "data",
        //   propBind: "data",
        //   editor: "x-data-bind",
        // }, //暂时注释
        {
          propLabel: "toolbar",
          propBind: "toolbar",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "page_is_flex",
          propBind: "isFlex",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
    },
    {
      label: "数据",
    },
  ],
  areas: [
    {
      label: "工具栏",
      prop: "toolbar",
    },
    {
      label: "内容",
      prop: "body",
    },
  ],
  methods: [
    {
      _name: "loaded",
    },
  ],
});
_map.set("c-form", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "行内表单",
          propBind: "inline",
          defaultValue:true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-number-text",
        },
        {
          propLabel: "按钮位置",
          propBind: "buttonPosition",
          editor: "x-option-bind",
          visible: "${!inline}",
          options: [
            {
              label: "right",
              value: "c-h-right",
            },
            {
              label: "center",
              value: "c-h-center",
            },
            {
              label: "left",
              value: "c-h-left",
            },
          ],
          visible: "${IF(inline,false,true)}",
        },
        {
          propLabel: "按钮区域左距",
          propBind: "buttonLabelWidth",
          editor: "x-simple-text",
          visible: "${IF(inline,false,true)}",
        },
        {
          propLabel: "可以访问上级数据",
          propBind: "canAccessSuperData",
          editor: "x-boolean-switch",
          defaultValue: true,
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "初始接口",
          propBind: "initApi",
          editor: "x-api-bind",
        },
        {
          propLabel: "提交接口",
          propBind: "submitApi",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
    {
      label: "按钮栏",
      prop: "buttons",
    },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
    {
      _name: "validate",
    },
    {
      _name: "submit",
    },
  ],
});
_map.set("c-crud", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否是斑马纹",
          propBind: "stripe",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "无数据时影藏表头和分页",
          propBind: "hideHeaderAndPage",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "表格列配置",
          propBind: "columns",
          editor: "x-columns-bind",
        },
        {
          propLabel: "分页模式",
          propBind: "pageMode",
          editor: "x-option-bind",
          options: [
            {
              label: "客户端分页",
              value: "client",
            },
            {
              label: "服务端分页",
              value: "server",
            },
            {
              label: "不分页",
              value: "none",
            },
          ],
        },
        {
          propLabel: "默认当前页",
          propBind: "currentPage",
          editor: "x-number-text",
          visible: "${AND(!ISEMPTY(pageMode) , pageMode != 'none')}",
        },
        {
          propLabel: "默认每页条数",
          propBind: "pageSize",
          defaultValue: 10,
          editor: "x-simple-select",
          options: [
            {
              label: 10,
              value: 10,
            },
            {
              label: 20,
              value: 20,
            },
            {
              label: 30,
              value: 30,
            },
            {
              label: 40,
              value: 40,
            },
            {
              label: 50,
              value: 50,
            },
            {
              label: 100,
              value: 100,
            },
          ],
          visible: "${AND(!ISEMPTY(pageMode) , pageMode != 'none')}",
        },
        {
          propLabel: "开启排序",
          propBind: "sortable",
          editor: "x-boolean-switch",
          visible: "${IF(pageMode == 'client',true,false)}",
        },
        {
          propLabel: "行内样式",
          propBind: "rowStyle",
          editor: "x-style-bind",
          visible: "${IF(stripe,false,true)}",
        },
        {
          propLabel: "单元格样式",
          propBind: "cellStyle",
          editor: "x-style-bind",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["rowclick", "rowdbclick", "cellclick"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
        {
          propLabel: "列表列数据接口",
          propBind: "columnsSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [
    {
      label: "列集合",
      prop: "columns",
    },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
    {
      _name: "getSelectionRows",
    },
    {
      _name: "getTableData",
    },
  ],
});
_map.set("c-column", {
  tabs: [
    {
      label: "属性",
    },
    {
      label: "事件",
    },
    {
      label: "数据",
    },
  ],
  areas: [],
});
_map.set("c-column-operation", {
  tabs: [
    {
      label: "属性",
    },
    {
      label: "事件",
    },
    {
      label: "数据",
    },
  ],
  areas: [
    {
      label: "操作栏",
      prop: "render",
    },
  ],
});
_map.set("c-button", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "type",
          propBind: "type",
          editor: "x-option-bind",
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
        },
        {
          propLabel: "文本",
          propBind: "content",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "朴素按钮",
          propBind: "plain",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示为圆",
          propBind: "round",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "链接",
          propBind: "link",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "图标",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "tooltip_text",
          propBind: "title",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "tb_position",
          propBind: "placement",
          defaultValue: "bottom",
          editor: "x-simple-select",
          options: ["top", "bottom", "right", "left"].map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "trigger",
          propBind: "trigger",
          defaultValue: "hover",
          editor: "x-simple-select",
          options: ["hover", "click", "focus", "contextmenu"].map((v) => {
            return { value: v, label: v };
          }),
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["click"],
        },
      ],
    },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
  methods: [
    {
      _name: "doClick",
    },
  ],
});
_map.set("c-action", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "type",
          propBind: "type",
          editor: "x-option-bind",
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
        },
        {
          propLabel: "动作设置",
          propBind: "*",
          editor: "x-action-bind",
        },
        {
          propLabel: "文本",
          propBind: "content",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "朴素按钮",
          propBind: "plain",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示为圆",
          propBind: "round",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "链接",
          propBind: "link",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "图标",
          propBind: "icon",
          editor: "x-icon-bind",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
  methods: [
    {
      _name: "doClick",
    },
  ],
});
_map.set("c-dialog", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "标题",
          propBind: "title",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "宽度",
          propBind: "width",
          defaultValue:"60%",
          min:"300px",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["close"],
        },
      ],
    },
    {
      label: "数据",
    },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-input-text", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "默认值",
          propBind: "defaultValue",
          editor: "x-simple-text",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        // {
        //   propLabel: "默认值",
        //   propBind: "defaultValue",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "占位文本",
          propBind: "placeholder",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "输入框样式",
          propBind: "inputStyle",
          editor: "x-style-bind",
        },
        {
          propLabel: "最大输入长度",
          propBind: "maxlength",
          editor: "x-simple-text",
        },
        {
          propLabel: "前缀图标",
          propBind: "preIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "后缀图标",
          propBind: "sufIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "密码框",
          propBind: "showPassword",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["change", "enter"],
        },
      ],
    },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-checkboxs", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "选项",
          propBind: "options",
          editor: "x-drag-list",
        },
        // {
        //   propLabel: "选项",
        //   propBind: "options",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "全选/不选",
          propBind: "checkAll",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示字段",
          propBind: "labelField",
          editor: "x-simple-text",
        },
        {
          propLabel: "值字段",
          propBind: "valueField",
          editor: "x-simple-text",
        },
        {
          propLabel: "按钮模式",
          propBind: "optionType",
          editor: "x-option-bind",
          options: [
            {
              label: "默认",
              value: "default",
            },
            {
              label: "按钮",
              value: "button",
            },
          ],
        },
        {
          propLabel: "是否一行显示",
          propBind: "inline",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "show_string",
          propBind: "joinValues",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_grid_column_num",
          propBind: "columnsCount",
          min: 1,
          editor: "x-number-text",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["change"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [],
  methods: [
    {
      _name: "reload",
    },
    {
      _name: "getOptions",
    },
  ],
});
_map.set("c-datetime-select", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "默认值",
          propBind: "*",
          editor: "x-datetime-select",
        },
        // {
        //   propLabel: "时间选择模式",
        //   propBind: "dateMode",
        //   defaultValue: "datetimerange",
        //   editor: "x-option-bind",
        //   options: [
        //     {
        //       label: "datetimerange",
        //       value: "datetimerange",
        //     },
        //     {
        //       label: "datetime",
        //       value: "datetime",
        //     },
        //   ],
        // },
        {
          propLabel: "显示值的格式",
          propBind: "format",
          editor: "x-simple-text",
        },
        {
          propLabel: "值格式",
          propBind: "valueFormat",
          editor: "x-simple-text",
        },
        {
          propLabel: "是否可清除",
          propBind: "clearable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "初始值范围",
          propBind: "rangeDays",
          editor: "x-number-text",
          min: 1,
        },
        {
          propLabel: "快捷选项",
          propBind: "shortcuts",
          editor: "x-simple-text",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    //   propsList: [
    //     {
    //       propLabel: "数据接口",
    //       propBind: "dataSource",
    //       editor: "x-api-bind",
    //     },
    //   ],
    // },
  ],
  areas: [
    {
      label: "列集合",
      prop: "columns",
    },
  ],
});
_map.set("c-input-upload", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "是否显示已上传文件列表",
          propBind: "showFileList",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "图片类型",
          propBind: "accept",
          editor: "x-simple-text",
        },
        // {
        //   propLabel: "上传文件接口",
        //   propBind: "receiver",
        //   editor: "x-api-bind",
        // },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-input-file", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        // {
        //    propLabel: "c_name",
        //   propBind: "name",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "字段映射",
          propBind: "mapField",
          editor: "x-simple-text",
        },
        {
          propLabel: "上传文件接口",
          propBind: "receiver",
          editor: "x-api-bind",
        },
        {
          propLabel: "是否处理文件",
          propBind: "isHandle",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "指定文件格式",
          propBind: "accept",
          editor: "x-simple-text",
        },
        {
          propLabel: "朴素按钮",
          propBind: "plain",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示为圆",
          propBind: "round",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "链接",
          propBind: "link",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "图标",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "tooltip_text",
          propBind: "title",
          editor: "x-i18n-bind",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["click"],
        },
      ],
    }
    // {
    //   label: "数据",
    // }, // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-input-number", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "默认值",
          propBind: "defaultValue",
          editor: "x-number-text",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "custom_self_style",
          propBind: "inputStyle",
          editor: "x-style-bind",
        },
        {
          propLabel: "最小值",
          propBind: "min",
          editor: "x-number-text",
        },
        {
          propLabel: "最大值",
          propBind: "max",
          editor: "x-number-text",
        },
        {
          propLabel: "精度",
          propBind: "precision",
          editor: "x-number-text",
          stepStrictly: true,
        },
        {
          propLabel: "步进值",
          propBind: "step",
          editor: "x-number-text",
        },
        {
          propLabel: "按钮位置",
          propBind: "controlPosition",
          editor: "x-simple-text",
        },
        {
          propLabel: "占位文本",
          propBind: "placeholder",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["change"],
        },
      ],
    },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-input-select", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "默认值",
          propBind: "defaultValue",

          editor: "x-simple-text",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        // {
        //   propLabel: "默认值",
        //   propBind: "defaultValue",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "配置样式类名",
        //   propBind: "className",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "显示字段",
          propBind: "labelField",
          editor: "x-simple-text",
        },
        {
          propLabel: "值字段",
          propBind: "valueField",
          editor: "x-simple-text",
        },
        {
          propLabel: "其他字段",
          propBind: "scopedDataField",
          editor: "x-simple-text",
        },
        {
          propLabel: "选项",
          propBind: "options",
          editor: "x-option-setting",
        },
        {
          propLabel: "是否可清空",
          propBind: "clearable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否多选",
          propBind: "multiple",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "占位文本",
          propBind: "placeholder",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "立刻触发change事件",
          propBind: "triggerChangeOnMounted",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "option自定义",
          propBind: "custom",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否展示tag",
          propBind: "tag",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["change", "enter"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [],
  methods: [
    {
      _name: "reload",
    },
    {
      _name: "getOptions",
    },
  ],
});
_map.set("c-input-textarea", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "默认值",
          propBind: "defaultValue",
          editor: "x-simple-text",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "是否开启计数",
          propBind: "showWordLimit",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "input_max_length",
          propBind: "maxLength",
          editor: "x-number-text",
        },
        {
          propLabel: "input_min_length",
          propBind: "minLength",
          editor: "x-number-text",
        },
        {
          propLabel: "input_limit_height",
          propBind: "autosize",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "input_limit_max_height",
          propBind: "autosize",
          propChildBind: "maxRows",
          editor: "x-number-text",
          visible: "${IF(autosize,true,false)}",
        },
        {
          propLabel: "input_limit_min_height",
          propBind: "autosize",
          propChildBind: "minRows",
          editor: "x-number-text",
          visible: "${IF(autosize,true,false)}",
        },
        {
          propLabel: "placeholder",
          propBind: "placeholder",
          editor: "x-simple-text",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-container", {
  tabs: [
    {
      label: "属性",
      propsList: [
        // {
        //   propLabel: "容器标签名",
        //   propBind: "wrapperComponent",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "配置样式类名",
        //   propBind: "className",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "配置样式",
        //   propBind: "style",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_container_tag",
          propBind: "wrapperComponent",
          filterable: true,
          editor: "x-simple-select",
          options: htmlTags.map((v) => {
            return { value: v, label: v };
          }),
          disabled: true,
        },
        {
          propLabel: "x_inner_padding",
          propBind: "className",
          editor: "x-simple-select",
          defaultValue: "c-gap-base",
          options: paddingClass.map((v) => {
            return { value: v.slice(2).replaceAll("_", "-"), label: v };
          }),
        },
        {
          propLabel: "x_position_mode",
          propBind: "style",
          propChildBind: "position",
          defaultValue: "static",
          editor: "x-simple-select",
          options: positionTypes.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
        {
          propLabel: "x_display_type",
          propBind: "style",
          propChildBind: "display",
          defaultValue: "block",
          editor: "x-simple-select",
          options: displayTypes.map((v) => {
            return {
              value: camelToHyphen(v.split("_")[v.split("_").length - 1]),
              label: v,
            };
          }),
        },
        {
          propLabel: "x_flex_setting",
          propBind: "style",
          editor: "x-flex-setting",
          defaultValue: {
            flexDirection: "row",
            justifyContent: "flex-start",
            alignItems: "stretch",
          },
          visible: "${IF(style.display == 'flex',true,false)}",
        },
        {
          propLabel: "x_how_wrap",
          propBind: "style",
          propChildBind: "flexWrap",
          editor: "x-simple-select",
          defaultValue: "no-wrap",
          visible: "${IF(style.display == 'flex',true,false)}",
          options: flexWraps.map((v) => {
            return {
              value: camelToHyphen(v.split("_")[v.split("_").length - 1]),
              label: v,
            };
          }),
        },
        {
          propLabel: "x_height_setting",
          propBind: "style",
          propChildBind: "height",
          editor: "x-simple-tag",
          options: wOrHSetting,
        },
        {
          propLabel: "x_height",
          propBind: "style",
          propChildBind: "height",
          editor: "x-number-unit",
          visible: "${IF(style.height,true,false)}",
        },
        {
          propLabel: "x_overflow_y",
          propBind: "style",
          propChildBind: "overflowY",
          editor: "x-simple-select",
          defaultValue: "visible",
          options: overflows.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
          visible: "${IF(style.height,true,false)}",
        },
        {
          propLabel: "x_max_height",
          propBind: "style",
          propChildBind: "maxHeight",
          editor: "x-number-unit",
          visible: "${IF(style.height,false,true)}",
        },
        {
          propLabel: "x_min_height",
          propBind: "style",
          propChildBind: "minHeight",
          editor: "x-number-unit",
          visible: "${IF(style.height,false,true)}",
        },
        {
          propLabel: "x_width_setting",
          propBind: "style",
          propChildBind: "width",
          editor: "x-simple-tag",
          options: wOrHSetting,
        },
        {
          propLabel: "x_width",
          propBind: "style",
          propChildBind: "width",
          editor: "x-number-unit",
          visible: "${IF(style.width,true,false)}",
        },
        {
          propLabel: "x_overflow_x",
          propBind: "style",
          propChildBind: "overflowX",
          editor: "x-simple-select",
          defaultValue: "visible",
          options: overflows.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
          visible: "${IF(style.width,true,false)}",
        },
        {
          propLabel: "x_max_width",
          propBind: "style",
          propChildBind: "maxWidth",
          editor: "x-number-unit",
        },
        {
          propLabel: "x_min_width",
          propBind: "style",
          propChildBind: "minWidth",
          editor: "x-number-unit",
        },
        {
          propLabel: "x_Internal_alignment",
          propBind: "style",
          propChildBind: "textAlign",
          options: internalAlignment,
          defaultValue: "left",
          editor: "x-simple-tag",
        },
        {
          propLabel: "x_position_zindex",
          propBind: "style",
          propChildBind: "zIndex",
          defaultValue: 10,
          editor: "x-number-text",
          visible: "${IF(style.position == 'sticky',true,false)}",
        },
        {
          propLabel: "x_position_loction",
          propBind: "style",
          propChildBind: "inset",
          editor: "x-simple-tag",
          options: stickyLocs,
          visible: "${IF(style.position == 'sticky',true,false)}",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-output-file", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "导出列",
          propBind: "columns",
          editor: "x-simple-text",
        },
        {
          propLabel: "按钮图标",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        // {
        //   propLabel: "数据映射名称",
        //   propBind: "dataName",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "导出文件名",
          propBind: "fileName",
          editor: "x-simple-text",
        },
        {
          propLabel: "使用下载文件名",
          propBind: "useSelfFileName",
          editor: "x-boolean-switch",
        },
        // {
        //   propLabel: "是否预览",
        //   propBind: "isPreview",
        //   editor: "x-boolean-switch",
        // },
        {
          propLabel: "是否模板导出",
          propBind: "isTemplate",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "导出文件类型",
          propBind: "type",
          editor: "x-option-bind",
          options: [
            {
              label: "csv",
              value: "csv",
            },
            {
              label: "html",
              value: "html",
            },
            {
              label: "xml",
              value: "xml",
            },
            {
              label: "txt",
              value: "txt",
            },
            {
              label: "json",
              value: "json",
            },
            {
              label: "sfm",
              value: "sfm",
            },
          ],
        },
        {
          propLabel: "按钮类型",
          propBind: "buttonType",
          editor: "x-option-bind",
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
        },
        {
          propLabel: "文本",
          propBind: "content",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "朴素按钮",
          propBind: "plain",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示为圆",
          propBind: "round",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "链接",
          propBind: "link",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "图标",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "tooltip_text",
          propBind: "title",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "tb_position",
          propBind: "placement",
          defaultValue: "bottom",
          editor: "x-simple-select",
          options: ["top", "bottom", "right", "left"].map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "trigger",
          propBind: "trigger",
          defaultValue: "hover",
          editor: "x-simple-select",
          options: ["hover", "click", "focus", "contextmenu"].map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "导出数据",
          propBind: "source",
          editor: "x-simple-text",
        },
        {
          propLabel: "表头字段映射",
          propBind: "mapField",
          editor: "x-simple-text",
        },
        {
          propLabel: "接口请求的必填项",
          propBind: "requireParams",
          editor: "x-simple-text",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据源获取导出数据",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [],
});
_map.set("c-tag-group", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "show_border",
          propBind: "isBorder",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "标签是否可关闭",
          propBind: "closable",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
        {
          propLabel: "选项",
          propBind: "tagOptions",
          editor: "x-drag-list",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-tag", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        // {
        //    propLabel: "c_name",
        //   propBind: "name",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "标签宽度",
        //   propBind: "labelWidth",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "验证规则",
        //   propBind: "rules",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "前置图标",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "展示关闭按钮",
          propBind: "closable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "颜色主题",
          propBind: "color",
          editor: "x-option-bind",
          options: [
            { label: "active", value: "active" },
            { label: "processing", value: "processing" },
            { label: "inactive", value: "inactive" },
            { label: "success", value: "success" },
            { label: "warning", value: "warning" },
            { label: "error", value: "error" },
          ],
        },
        {
          propLabel: "展现模式",
          propBind: "displayMode",
          editor: "x-option-bind",
          options: [
            { label: "status", value: "status" },
            { label: "normal", value: "normal" },
            { label: "rounded", value: "rounded" },
          ],
        },
        {
          propLabel: "自定义样式",
          propBind: "style",
          editor: "x-style-bind",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
    },
    {
      label: "数据",
    },
  ],
  areas: [],
});
_map.set("c-radio", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "显示字段",
          propBind: "labelField",
          editor: "x-simple-text",
        },
        {
          propLabel: "值字段",
          propBind: "valueField",
          editor: "x-simple-text",
        },
        {
          propLabel: "按钮模式",
          propBind: "optionType",
          editor: "x-option-bind",
          defaultValue: "default",
          options: [
            { label: "default", value: "default" },
            { label: "button", value: "button" },
          ],
        },
        {
          propLabel: "选项大小",
          propBind: "size",
          editor: "x-option-bind",

          options: [
            { label: "large", value: "large" },
            { label: "default", value: "default" },
            { label: "small", value: "small" },
          ],
        },

        {
          propLabel: "是否一行显示",
          propBind: "inline",
          editor: "x-boolean-switch",
          defaultValue: true,
          visible: "${optionType=='button'}",
        },
        {
          propLabel: "x_grid_column_num",
          propBind: "columnsCount",
          min: 1,
          visible: "${optionType=='default'}",
          editor: "x-number-text",
        },
        {
          propLabel: "选项",
          propBind: "options",
          editor: "x-drag-list",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["change"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [],
  methods: [
    {
      _name: "reload",
    },
    {
      _name: "getOptions",
    },
  ],
});
_map.set("c-transfer", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "添加顺序",
          propBind: "targetOrder",
          editor: "x-option-bind",
          options: [
            { label: "original", value: "original" },
            { label: "push", value: "push" },
            { label: "unshift", value: "unshift" },
          ],
        },
        // {
        //   propLabel: "初始状态下左侧列表的已勾选项的key数组",
        //   propBind: "leftDefaultChecked",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "初始状态下右侧列表的已勾选项的key数组",
        //   propBind: "rightDefaultChecked",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "是否可搜索",
          propBind: "filterable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "配置搜索文案",
          propBind: "filterPlaceholder",
          editor: "x-simple-text",
        },
        // {
        //   propLabel: "列表顶部勾选状态文案",
        //   propBind: "format",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "字段别名",
        //   propBind: "propsAlias",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "标题",
        //   propBind: "titles",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "配置按钮文字",
        //   propBind: "buttonTexts",
        //   editor: "x-simple-text",
        // },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    // {
    //   label: "事件",
    // },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [],
});
_map.set("c-time-select", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "默认值",
          propBind: "defaultValue",
          editor: "x-simple-text",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "文本框可输入",
          propBind: "editable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示清除按钮",
          propBind: "clearable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "占位文本",
          propBind: "placeholder",
          editor: "x-i18n-bind",
        },
        {
          propLabel: "输入框尺寸",
          propBind: "size",
          editor: "x-option-bind",
          options: [
            { label: "large", value: "large" },
            { label: "default", value: "default" },
            { label: "small", value: "small" },
          ],
        },
        {
          propLabel: "前缀图标",
          propBind: "prefixIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "清除图标",
          propBind: "clearIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "frm_item_strip_modifyRecords_startTime",
          propBind: "start",
          start: "00:00",
          step: "00:01",
          end: "23:59",
          clearable: false,
          editor: "x-time-select",
        },
        {
          propLabel: "frm_item_strip_modifyRecords_endTime",
          propBind: "end",
          start: "00:00",
          step: "00:01",
          end: "23:59",
          clearable: false,
          editor: "x-time-select",
        },
        {
          propLabel: "IntervalSecond",
          propBind: "step",
          start: "00:00",
          step: "00:01",
          end: "23:59",
          clearable: false,
          editor: "x-time-select",
        },
        // {
        //   propLabel: "最早时间点，早于该时间的时间段将被禁用",
        //   propBind: "minTime",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "最晚时间点，晚于该时间的时间段将被禁用",
        //   propBind: "maxTime",
        //   editor: "x-simple-text",
        // },
        {
          propLabel: "设置时间格式",
          propBind: "format",
          editor: "x-simple-text",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [],
});
_map.set("c-n-grid-item", {
  tabs: [
    // {
    //   label: "属性",
    //   propsList: [],
    // },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-n-grid", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_grid_gap",
          propBind: "gap",
          editor: "x-simple-tag",
          options: gridGaps.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
        {
          propLabel: "x_gap_aligns",
          propBind: "align",
          editor: "x-simple-tag",
          options: gridAligns.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
        {
          propLabel: "x_grid_column_number",
          propBind: "grids",
          editor: "x-grid-setting",
          options: grids.map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "x_gap_v_aligns",
          propBind: "valign",
          editor: "x-simple-tag",
          options: gridVAligns.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "子项",
      prop: "grids",
    },
  ],
});
_map.set("c-n-grid-2d-item", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "x",
          propBind: "x",
          editor: "x-number-text",
        },
        {
          propLabel: "y",
          propBind: "y",
          editor: "x-number-text",
        },
        {
          propLabel: "w",
          propBind: "w",
          editor: "x-number-text",
        },
        {
          propLabel: "h",
          propBind: "h",
          editor: "x-number-text",
        },
        {
          propLabel: "x_width",
          propBind: "width",
          editor: "x-number-unit",
        },
        {
          propLabel: "x_height",
          propBind: "height",
          editor: "x-number-unit",
        },
        {
          propLabel: "x_grid_2d_align",
          propBind: "align",
          defaultValue: "auto",
          editor: "x-simple-tag",
          options: grid2DAligns.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
        {
          propLabel: "x_grid_2d_valign",
          propBind: "valign",
          defaultValue: "auto",
          editor: "x-simple-tag",
          options: grid2DVAligns.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-n-grid-2d", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_grid_column_number",
          propBind: "grids",
          editor: "x-grid-setting",
          options: grids.map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "x_grid_horizontal_area",
          propBind: "cols",
          defaultValue: 12,
          editor: "x-simple-select",
          options: grids.map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "x_grid_total_gap",
          propBind: "gap",
          min: 1,
          editor: "x-number-unit",
        },
        {
          propLabel: "x_grid_row_gap",
          propBind: "rowGap",
          min: 1,
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "grids",
    },
  ],
});
_map.set("c-n-hbox", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_height",
          propBind: "style",
          propChildBind: "height",
          editor: "x-number-unit",
        },
        {
          propLabel: "x_grid_total_gap",
          propBind: "gap",
          editor: "x-simple-select",
          options: paddingClass.map((v) => {
            return { value: v.slice(2).replaceAll("_", "-"), label: v };
          }),
        },
        // {
        //   propLabel: "x_gap_aligns",
        //   propBind: "align",
        //   editor: "x-simple-tag",
        //   options: gridAligns.map((v) => {
        //     return { value: v.split("_")[v.split("_").length - 1], label: v };
        //   }),
        // },
        {
          propLabel: "x_gap_v_aligns",
          propBind: "valign",
          editor: "x-simple-tag",
          options: gridVAligns.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-collapse-group", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_collapse_active",
          propBind: "activeKey",
          editor: "x-simple-text",
        },
        {
          propLabel: "x_collapse_accordion",
          propBind: "accordion",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_collapse_expand_icon",
          propBind: "expandIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "x_collapse_icon_loc",
          propBind: "expandIconPosition",
          editor: "x-simple-select",
          options: [
            { value: "left", label: "x_collapse_left" },
            { value: "right", label: "x_collapse_right" },
          ],
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-collapse", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "dataKey",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_collapse_disabled",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "panel_title",
          propBind: "header",
          editor: "x-simple-text",
        },
        {
          propLabel: "x_collapse_show_icon",
          propBind: "showArrow",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_collapse_expand_icon",
          propBind: "expandIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "x_collapse_icon_loc",
          propBind: "expandIconPosition",
          editor: "x-simple-select",
          options: [
            { value: "left", label: "x_collapse_left" },
            { value: "right", label: "x_collapse_right" },
          ],
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-n-flex", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_position_mode",
          propBind: "style",
          propChildBind: "position",
          defaultValue: "static",
          editor: "x-simple-select",
          options: positionTypes.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
        {
          propLabel: "tb_position",
          propBind: "style",
          propChildBind: "position",
          editor: "x-position-setting",
          visible:
            "${AND(!ISEMPTY(style.position) , style.position != 'static')}",
        },
        {
          propLabel: "x_flex_setting",
          propBind: "style",
          editor: "x-flex-setting",
          defaultValue: {
            flexDirection: "row",
            justifyContent: "flex-start",
            alignItems: "stretch",
          },
        },
        {
          propLabel: "x_how_wrap",
          propBind: "style",
          propChildBind: "flexWrap",
          editor: "x-simple-select",
          defaultValue: "no-wrap",
          options: flexWraps.map((v) => {
            return {
              value: camelToHyphen(v.split("_")[v.split("_").length - 1]),
              label: v,
            };
          }),
        },
        {
          propLabel: "x_height_setting",
          propBind: "style",
          propChildBind: "height",
          editor: "x-simple-tag",
          options: wOrHSetting,
        },
        {
          propLabel: "x_height",
          propBind: "style",
          propChildBind: "height",
          editor: "x-number-unit",
          visible: "${IF(style.height,true,false)}",
        },
        {
          propLabel: "x_overflow_y",
          propBind: "style",
          propChildBind: "overflowY",
          editor: "x-simple-select",
          defaultValue: "visible",
          options: overflows.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
          visible: "${IF(style.height,true,false)}",
        },
        {
          propLabel: "x_max_height",
          propBind: "style",
          propChildBind: "maxHeight",
          editor: "x-number-unit",
          min: "${minHeight}",
          visible: "${IF(style.height,false,true)}",
        },
        {
          propLabel: "x_min_height",
          propBind: "style",
          propChildBind: "minHeight",
          editor: "x-number-unit",
          max: "${maxHeight}",
          visible: "${IF(style.height,false,true)}",
        },
        {
          propLabel: "x_width_setting",
          propBind: "style",
          propChildBind: "width",
          editor: "x-simple-tag",
          options: wOrHSetting,
        },
        {
          propLabel: "x_width",
          propBind: "style",
          propChildBind: "width",
          editor: "x-number-unit",
          visible: "${IF(style.width,true,false)}",
        },

        {
          propLabel: "x_overflow_x",
          propBind: "style",
          propChildBind: "overflowX",
          editor: "x-simple-select",
          defaultValue: "visible",
          options: overflows.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
          visible: "${IF(style.width,true,false)}",
        },
        {
          propLabel: "x_margin",
          propBind: "className",
          editor: "x-simple-tag",
          defaultValue: "margin-left",
          options: marginClass.map((v) => {
            return { value: v.slice(2).replaceAll("_", "-"), label: v };
          }),
          visible: "${IF(style.width,true,false)}",
        },
        {
          propLabel: "x_max_width",
          propBind: "style",
          propChildBind: "maxWidth",
          min: "${minWidth}",
          editor: "x-number-unit",
          visible: "${IF(style.width,false,true)}",
        },
        {
          propLabel: "x_min_width",
          propBind: "style",
          propChildBind: "minWidth",
          max: "${maxWidth}",
          editor: "x-number-unit",
          visible: "${IF(style.width,false,true)}",
        },
        {
          propLabel: "x_position_zindex",
          propBind: "style",
          propChildBind: "zIndex",
          defaultValue: 10,
          editor: "x-number-text",
          visible: "${IF(style.position == 'sticky',true,false)}",
        },
        {
          propLabel: "x_position_loction",
          propBind: "style",
          propChildBind: "inset",
          editor: "x-simple-tag",
          options: stickyLocs,
          visible: "${IF(style.position == 'sticky',true,false)}",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-wrapper", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_inner_padding",
          propBind: "size",
          editor: "x-simple-select",
          defaultValue: "c-gap-base",
          options: paddingClass.map((v) => {
            return { value: v.slice(2).replaceAll("_", "-"), label: v };
          }),
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-n-tabs", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_collapse_disabled",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "初始化是否调用接口",
          propBind: "isInitData",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "page_is_flex",
          propBind: "isFlex",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_tabs_show_toolbar",
          propBind: "isToolbar",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_tabs_show_tip",
          propBind: "showTip",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_tabs_hide_header",
          propBind: "hideHeader",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_tabs_mode",
          propBind: "tabsMode",
          defaultValue: "line",
          editor: "x-simple-select",
          options: tabsMode.map((v) => {
            return { value: v.split("_")[v.split("_").length - 1], label: v };
          }),
        },
        {
          propLabel: "x_tabs_lable_position",
          propBind: "sidePosition",
          editor: "x-simple-select",
          defaultValue: "left",
          options: [
            { value: "left", label: "x_collapse_left" },
            { value: "right", label: "x_collapse_right" },
          ],
          visible: "${IF(tabsMode == 'sidebar',true,false)}",
        },
        {
          propLabel: "x_tabs_collapse_number",
          propBind: "collapseOnExceed",
          editor: "x-number-text",
          visible: "${IF(tabsMode == 'tiled',true,false)}",
        },
        {
          propLabel: "x_tabs_collapse_text",
          propBind: "collapseBtnLabel",
          editor: "x-simple-text",
          visible: "${IF(tabsMode == 'tiled',true,false)}",
        },
        {
          propLabel: "x_tabs_active_key",
          propBind: "activeKey",
          editor: "x-number-text",
        },
        {
          propLabel: "x_tabs_default_key",
          propBind: "defaultKey",
          editor: "x-number-text",
        },
        {
          propLabel: "x_tabs",
          propBind: "tabs",
          editor: "x-drag-list",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["tabclick"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [
    {
      label: "子项",
      prop: "tabs",
    },
  ],
});
_map.set("c-n-tab-item", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "hash",
          editor: "x-id-bind",
        },
        {
          propLabel: "x_collapse_disabled",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_tab_close",
          propBind: "closable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "tb_menu_icon",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "x_tabs_lable_position",
          propBind: "iconPosition",
          editor: "x-simple-select",
          defaultValue: "left",
          options: [
            { value: "left", label: "x_collapse_left" },
            { value: "right", label: "x_collapse_right" },
          ],
        },
      ],
    },
    {
      label: "事件",
    },
    {
      label: "数据",
    },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});

_map.set("c-icon", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "icon_tip",
          propBind: "label",
          editor: "x-simple-text",
        },
        {
          propLabel: "tb_menu_icon",
          propBind: "icon",
          editor: "x-icon-bind",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
});
_map.set("c-switch", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "switch_on_desc",
          propBind: "onText",
          editor: "x-simple-text",
        },
        {
          propLabel: "switch_off_desc",
          propBind: "offText",
          editor: "x-simple-text",
        },
        {
          propLabel: "size",
          propBind: "size",
          editor: "x-simple-select",
          options: [
            { value: "medium", label: "medium" },
            { value: "small", label: "small" },
            { value: "mini", label: "mini" },
          ],
        },
        // {
        //   propLabel: "trueValue",
        //   propBind: "trueValue",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "falseValue",
        //   propBind: "falseValue",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "options",
        //   propBind: "options",
        //   editor: "x-simple-text",
        // },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
});
_map.set("c-color-picker", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "默认值",
          propBind: "defaultValue",
          editor: "x-simple-text",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        // {
        //   propLabel: "是否显示",
        //   propBind: "visible",
        //   defaultValue: true,
        //   editor: "x-boolean-switch",
        // },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "color_picker_format",
          propBind: "format",
          editor: "x-simple-select",
          options: [
            { value: "hsl", label: "hsl" },
            { value: "hsv", label: "hsv" },
            { value: "hex", label: "hex" },
            { value: "rgb", label: "rgb" },
          ],
        },
        // {
        //   propLabel: "presetColors",
        //   propBind: "presetColors",
        //   editor: "x-simple-text",
        // },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
});

_map.set("c-echart", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "样式",
          propBind: "style",
          editor: "x-style-bind",
        },
        {
          propLabel: "图表配置",
          propBind: "option",
          editor: "x-echart-option",
        },
        {
          propLabel: "x轴绑定",
          propBind: "option",
          editor: "x-echart-option-x-axis",
        },
        {
          propLabel: "数据绑定",
          propBind: "option",
          editor: "x-echart-option-x-series",
        },
      ],
    },
    {
      label: "事件",
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
  ],
});

_map.set("c-raw-echart", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "样式",
          propBind: "style",
          editor: "x-style-bind",
        },
        {
          propLabel: "图表配置",
          propBind: "option",
          editor: "x-rawechart-option",
        },
      ],
    },
    {
      label: "事件",
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
  ],
});
_map.set("c-wafer", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示白块",
          propBind: "isTrace",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示十字架",
          propBind: "isCross",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        // {
        //   propLabel: "是否启用编辑功能",
        //   propBind: "isEdit",
        //   editor: "x-boolean-switch",
        // },
        {
          propLabel: "是否启用多选",
          propBind: "isMultiple",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否展示标尺",
          propBind: "isShowRuler",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        // {
        //   propLabel: "当前闪烁的die是否需要展示在可视化区域内",
        //   propBind: "isMove",
        //   editor: "x-boolean-switch",
        // },
        // {
        //   propLabel: "wafer角度",
        //   propBind: "waferAngle",
        //   editor: "x-simple-text",
        // },
        // {
        //   propLabel: "图表配置",
        //   propBind: "die作业的起始角度",
        //   editor: "x-option-bind",
        //   options: [
        //     {
        //       label: "圆心",
        //       value: 0,
        //     },
        //     {
        //       label: "左上角",
        //       value: 1,
        //     },
        //     {
        //       label: "左下角",
        //       value: 2,
        //     },
        //     {
        //       label: "右上角",
        //       value: 3,
        //     },
        //     {
        //       label: "右下角",
        //       value: 4,
        //     },
        //   ],
        // },
        // {
        //   propLabel: "是否框选",
        //   propBind: "isFrameSelection",
        //   editor: "x-boolean-switch",
        // },
        // {
        //   propLabel: "wafer数据",
        //   propBind: "waferMapData",
        //   editor: "x-simple-text",
        // },
      ],
    },
    {
      label: "事件",
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
  ],
});
_map.set("c-timeline", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "direction",
          propBind: "direction",
          editor: "x-simple-select",
          defaultValue: "vertical",
          options: [
            { value: "vertical", label: "vertical" },
            { value: "horizontal", label: "horizontal" },
          ],
        },
        {
          propLabel: "mode",
          propBind: "mode",
          defaultValue: "left",
          editor: "x-simple-select",
          options: [
            { value: "left", label: "left" },
            { value: "right", label: "right" },
            { value: "alternate", label: "alternate" },
          ],
        },
        {
          propLabel: "time_format",
          propBind: "format",
          editor: "x-simple-select",
          options: [
            { label: "format_y", value: "YYYY" },
            { label: "format_y_m", value: "YYYY-MM" },
            { label: "format_y_m_d", value: "YYYY-MM-DD" },
            { label: "format_y_m_d_h", value: "YYYY-MM-DD hh" },
            { label: "format_y_m_d_h_m", value: "YYYY-MM-DD hh:mm" },
            { label: "format_y_m_d_h_m_s", value: "YYYY-MM-DD hh:mm:ss" },
          ],
        },
        {
          propLabel: "is_reverse",
          propBind: "reverse",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "列表",
          propBind: "items",
          editor: "x-timeline",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [
    {
      label: "子项",
      prop: "items",
    },
  ],
});
_map.set("c-timeline-item", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "tb_log_time",
          propBind: "time",
          editor: "x-simple-text",
        },
        {
          propLabel: "is_expand",
          propBind: "hasExpand",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "panel_title",
          propBind: "title",
          editor: "x-simple-text",
        },
        {
          propLabel: "expanded_title",
          propBind: "detailExpandedText",
          editor: "x-simple-text",
        },
        {
          propLabel: "collapsed_title",
          propBind: "detailCollapsedText",
          editor: "x-simple-text",
        },
        {
          propLabel: "colorset_color",
          propBind: "color",
          editor: "x-style-background",
        },
        {
          propLabel: "tb_menu_icon",
          propBind: "icon",
          editor: "x-icon-bind",
        },
      ],
    },
    // {
    //   label: "样式",
    //   propsList: defaultStyle,
    // },
    {
      label: "事件",
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
});
_map.set("c-panel", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "panel_title",
          propBind: "title",
          editor: "x-simple-text",
        },
        {
          propLabel: "fixed_bottom_container",
          propBind: "affixFooter",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "x_width_setting",
          propBind: "width",
          editor: "x-number-unit",
        },
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
    // {
    //   label: "事件",
    // },
  ],
  methods: [],
});
_map.set("c-format-viewer", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${IF(isFormItem,true,false)}",
        },
        {
          propLabel: "tb_param_name",
          propBind: "dataValue",
          editor: "x-simple-text",
        },
        {
          propLabel: "color_picker_format",
          propBind: "format",
          editor: "x-simple-select",
          defaultValue: "text",
          options: ["text", "javascript", "xml", "html", "json"].map((v) => {
            return { label: v, value: v };
          }),
        },
      ],
    },
    // {
    //   label: "事件",
    // },
    // {
    //   label: "数据",
    // },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
  ],
});
_map.set("c-table-tree", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "表格列配置",
          propBind: "columns",
          editor: "x-columns-bind",
        },
        {
          propLabel: "默认当前页",
          propBind: "currentPage",
          defaultValue: 1,
          editor: "x-number-text",
        },
        {
          propLabel: "默认每页条数",
          propBind: "pageSize",
          defaultValue: 10,
          editor: "x-simple-select",
          options: [
            {
              label: "10",
              value: "10",
            },
            {
              label: "20",
              value: "20",
            },
            {
              label: "30",
              value: "30",
            },
            {
              label: "40",
              value: "40",
            },
            {
              label: "50",
              value: "50",
            },
            {
              label: "100",
              value: "100",
            },
          ],
        },
        {
          propLabel: "数据是否已处理",
          propBind: "isDataProcessed",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "子节点名称",
          propBind: "childrenName",
          editor: "x-simple-text",
        },
        {
          propLabel: "子节点标识符",
          propBind: "childrenKey",
          editor: "x-simple-text",
        },
        {
          propLabel: "父节点唯一标识符",
          propBind: "parentKey",
          editor: "x-simple-text",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["rowclick", "rowdbclick"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [
    {
      label: "列集合",
      prop: "columns",
    },
  ],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
    {
      _name: "getSelectionRows",
    },
    {
      _name: "getTableData",
    },
  ],
});
_map.set("c-n-input-tree", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "唯一标识",
          propBind: "nodeKey",
          editor: "x-simple-text",
        },
        {
          propLabel: "父子节点互联",
          propBind: "autoCheckChildren",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "展开所有节点",
          propBind: "initiallyOpen",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示展开线",
          propBind: "showOutLine",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "展示复选框",
          propBind: "multiple",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "前置图标",
          propBind: "preIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "新增选项",
          propBind: "creatable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "新增图标",
          propBind: "addIcon",
          editor: "x-icon-bind",
          defaultValue: "Plus",
          visible: "${IF(creatable ==true,true,false)}",
        },
        {
          propLabel: "编辑选项",
          propBind: "editable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "编辑图标",
          propBind: "editIcon",
          defaultValue: "Edit",
          visible: "${IF(editable ==true,true,false)}",
          editor: "x-icon-bind",
        },
        {
          propLabel: "删除选项",
          propBind: "removable",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "删除按钮",
          propBind: "deleteIcon",
          editor: "x-icon-bind",
          defaultValue: "Delete",
          visible: "${IF(removable ==true,true,false)}",
        },
        {
          propLabel: "自定义数据",
          propBind: "options",
          editor: "x-simple-text",
        },
      ],
    },
    {
      label: "样式",
      propsList: deleteStyleProps(defaultStyle, [
        "custom_style",
        "custom_background",
        "custom_self_style",
      ]),
    },
    {
      label: "事件",
      propsList: [
        {
          propLabel: "事件",
          propBind: "events",
          editor: "x-events-bind",
          supportEvents: ["addNode", "editNode", "deleteNode", "nodeClick"],
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "初始化数据",
          propBind: "initApi",
          editor: "x-api-bind",
        },
        {
          propLabel: "获取选中节点数据",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  areas: [],
  methods: [
    {
      _name: "setValue",
    },
    {
      _name: "getValue",
    },
    {
      _name: "reload",
    },
    {
      _name: "getCheckedNodes",
    },
    {
      _name: "reloadAll",
    },
    {
      _name: "reloadChecked",
    },
    {
      _name: "getTreeData",
    },
  ],
});
_map.set("c-n-each", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "可以访问上级数据",
          propBind: "canAccessSuperData",
          editor: "x-boolean-switch",
          defaultValue: true,
        },
        // {
        //   propLabel: "变量",
        //   propBind: "source",
        //   editor: "x-simple-text",
        // }
      ],
    },
    {
      label: "样式",
      propsList: defaultStyle,
    },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
  methods: [],
});
_map.set("tpl", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "tb_text_content",
          propBind: "tpl",
          editor: "x-simple-text",
        },
        {
          propLabel: "自定义样式",
          propBind: "style",
          editor: "x-style-bind",
        },
      ],
    },
  ],
  areas: [],
  methods: [],
});
_map.set("c-tooltips", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "tb_text_content",
          propBind: "content",
          editor: "x-simple-text",
        },
        {
          propLabel: "tb_position",
          propBind: "placement",
          defaultValue: "bottom",
          editor: "x-simple-select",
          options: ["top", "bottom", "right", "left"].map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "trigger",
          propBind: "trigger",
          defaultValue: "hover",
          editor: "x-simple-select",
          options: ["hover", "click", "focus", "contextmenu"].map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "是否禁用",
          propBind: "disabled",
          editor: "x-boolean-switch",
        },
        {
          propLabel: "show_html_string",
          propBind: "rawContent",
          editor: "x-boolean-switch",
        },
      ],
    },
  ],
  areas: [
    {
      label: "内容",
      prop: "body",
    },
  ],
  methods: [],
});
_map.set("c-dropdown", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "trigger",
          propBind: "trigger",
          defaultValue: "hover",
          editor: "x-simple-select",
          options: ["hover", "click", "focus", "contextmenu"].map((v) => {
            return { value: v, label: v };
          }),
        },
        {
          propLabel: "icon",
          propBind: "icon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "right_icon",
          propBind: "rightIcon",
          editor: "x-icon-bind",
        },
        {
          propLabel: "列表",
          propBind: "buttons",
          editor: "x-dropdown",
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "dataSource",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  methods: [],
});
_map.set("c-strip", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "defaultValue",
          propBind: "defaultValue",
          editor: "x-simple-text",
        },
        {
          propLabel: "单元格宽度",
          propBind: "ww",
          editor: "x-number-text",
        },
        {
          propLabel: "单元格高度",
          propBind: "hh",
          editor: "x-number-text",
        },
        {
          propLabel: "单元格间隔",
          propBind: "gap",
          editor: "x-number-text",
        },
        {
          propLabel: "是否显示坐标",
          propBind: "isShowLoacation",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否平铺",
          propBind: "isTile",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示基板详情",
          propBind: "isShowStripDetail",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否显示金边",
          propBind: "isShowGoldEdge",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否交互",
          propBind: "interactive",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否框选",
          propBind: "isFrameSelection",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "坐标从1开始",
          propBind: "isOffSetOne",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示十字架",
          propBind: "isCross",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "显示Die边框",
          propBind: "isTrace",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "多选",
          propBind: "isMultiSelected",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否生成新基板",
          propBind: "isNew",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "画板最小宽度",
          propBind: "minWidth",
          editor: "x-number-text",
        },
      ],
    },
    {
      label: "数据",
      propsList: [
        {
          propLabel: "数据接口",
          propBind: "stripMapData",
          editor: "x-api-bind",
        },
      ],
    },
  ],
  methods: [],
});
_map.set("c-monaco", {
  tabs: [
    {
      label: "属性",
      propsList: [
        {
          propLabel: "id",
          propBind: "id",
          editor: "x-id-bind",
        },
        {
          propLabel: "是否显示",
          propBind: "visible",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "is_form",
          propBind: "isFormItem",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "标签宽度",
          propBind: "labelWidth",
          editor: "x-simple-text",
          visible: "${isFormItem}",
        },
        {
          propLabel: "验证规则",
          propBind: "rules",
          editor: "x-rules-setting",
          visible: "${isFormItem}",
        },
        {
          propLabel: "标签文本",
          propBind: "label",
          editor: "x-i18n-bind",
          visible: "${isFormItem}",
        },
        {
          propLabel: "c_name",
          propBind: "name",
          editor: "x-simple-text",
        },
        {
          propLabel: "是否对比",
          propBind: "isCompare",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "对比项名称",
          propBind: "oldName",
          editor: "x-simple-text",
          visible: "${isCompare}",
        },
        {
          propLabel: "是否格式化",
          propBind: "isFormat",
          defaultValue: true,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "是否只读",
          propBind: "readOnly",
          defaultValue: false,
          editor: "x-boolean-switch",
        },
        {
          propLabel: "语言",
          propBind: "language",
          defaultValue: "javascript",
          editor: "x-option-bind",
          options: [
            {
              label: "json",
              value: "json",
            },
            {
              label: "css",
              value: "css",
            },
            {
              label: "xml",
              value: "xml",
            },
            {
              label: "sql",
              value: "sql",
            },
            {
              label: "html",
              value: "html",
            },
            {
              label: "typescript",
              value: "typescript",
            },
            {
              label: "javascript",
              value: "javascript",
            },
          ],
        },
        {
          propLabel: "主题",
          propBind: "theme",
          defaultValue: "vs-dark",
          editor: "x-option-bind",
          options: [
            {
              label: "vs-dark",
              value: "vs-dark",
            },
            {
              label: "vs",
              value: "vs",
            },
            {
              label: "hc-black",
              value: "hc-black",
            },
          ],
        },
      ],
    },
  ],
  methods: [],
});
export { _map as propsMap };
