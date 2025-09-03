import { Utils } from "@lcp/xrenderer";
import moment from "moment";
//图表组件的定义比较特殊
import charts from "./charts.js";
import extlibs from "./extlibs.js";

const { Identity } = Utils;
const tools = [
  {
    id: "c-1",
    name: "Layout",
    label: "布局",
    toolList: [
      // {
      //   id: "t-1-1",
      //   name: "Page",
      //   label: "页面",
      //   initSchema: {
      //     ctype: "c-page",
      //     toolbar: [],
      //     body: [],
      //   },
      // },
      {
        id: "t-1-2",
        name: "Form",
        label: "表单",
        initSchema: {
          ctype: "c-form",
          inline: true,
          body: [],
          buttons: [],
        },
      },
      {
        id: "t-1-3",
        name: "CRUD",
        label: "增删改查",
        initSchema: {
          ctype: "c-crud",
          pageMode: "client",
          currentPage:1,
          pageSize:10,
          stripe:true,
          columns: [
            {
              label: "序号",
              prop: "id",
              type: "index",
              width: 80,
            },
            {
              prop: "id",
              label: "id",
            },
            {
              prop: "field1",
              label: "字段1",
            },
            {
              prop: "field2",
              label: "字段2",
            },
            {
              prop: "field3",
              label: "字段3",
            },
          ],
        },
      },
      {
        id: "t-1-4",
        name: "Container",
        label: "Container",
        initSchema: {
          ctype: "c-container",
          wrapperComponent: "div",
          body: [],
        },
      },
      {
        id: "t-1-5",
        name: "Wrapper",
        label: "Wrapper",
        initSchema: {
          ctype: "c-wrapper",
          style: {},
          body: [],
        },
      },
      {
        id: "t-1-6",
        name: "flex",
        label: "flex",
        initSchema: {
          ctype: "c-n-flex",
          justify: "flex-start",
          alignItems: "center",
          direction: "row",
          body: [],
        },
      },
      {
        id: "t-1-7",
        name: "grid",
        label: "grid",
        initSchema: {
          ctype: "c-n-grid",
          grids: [
            {
              ctype: "c-n-grid-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
            {
              ctype: "c-n-grid-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
          ],
        },
      },
      {
        id: "t-1-8",
        name: "grid-2d",
        label: "grid-2d",
        initSchema: {
          ctype: "c-n-grid-2d",
          cols: 2,
          grids: [
            {
              ctype: "c-n-grid-2d-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
            {
              ctype: "c-n-grid-2d-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
          ],
        },
      },
      // {
      //   id: "t-1-9",
      //   name: "Hbox",
      //   label: "Hbox",
      //   initSchema: {
      //     ctype: "c-n-hbox",
      //     gap: "base",
      //     valign: "top",
      //     align: "left",
      //     body: [],
      //   },
      // },
      {
        id: "t-1-10",
        name: "Tabs",
        label: "Tabs",
        initSchema: {
          ctype: "c-n-tabs",
          tabsMode: "line",
          isToolbar: true,
          toolbar: [
            // {
            //   ctype: "c-action",
            //   content: "按钮",
            //   actionType: "dialog",
            //   dialog: {
            //     title: "弹窗标题",
            //     body: "你点击了",
            //   },
            // },
          ],
          tabs: [
            {
              title: "x_tabs_item",
              ctype: "c-n-tab-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
            {
              title: "x_tabs_item",
              ctype: "c-n-tab-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
            {
              title: "x_tabs_item",
              ctype: "c-n-tab-item",
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
          ],
        },
      },
      {
        id: "t-1-11",
        name: "collapseGroup",
        label: "折叠面板",
        initSchema: {
          ctype: "c-collapse-group",
          accordion: true,
          body: [
            {
              ctype: "c-collapse",
              "data-key": "1",
              header: "标题1",
              body: [],
            },
            {
              ctype: "c-collapse",
              "data-key": "2",
              header: "标题2",
              body: [],
            },
          ],
        },
      },
      {
        id: "t-1-12",
        name: "collapse",
        label: "折叠器",
        initSchema: {
          ctype: "c-collapse",
          header: "标题1",
          body: [],
        },
      },
    ],
  },
  {
    id: "c-2",
    name: "Data",
    label: "数据",
    toolList: [
      {
        id: "c-2-1",
        name: "TableTree",
        label: "TableTree",
        initSchema: {
          ctype: "c-table-tree",
          pageMode: "server",
          isDataProcessed: false,
          childrenKey: "RECIPE_ID",
          parentKey: "UPPER_RECIPE_ID",
          columns: [
            {
              prop: "id",
              label: "id",
            },
            {
              prop: "field1",
              label: "字段1",
            },
            {
              prop: "field2",
              label: "字段2",
            },
            {
              prop: "field3",
              label: "字段3",
            },
          ],
        },
      },
      {
        id: "c-2-2",
        name: "inputTree",
        label: "inputTree",
        initSchema: {
          ctype: "c-n-input-tree",
          name: "tree",
          label: "Tree",
          options: [
            {
              label: "Folder A",
              value: 1,
              children: [
                {
                  label: "file A",
                  value: 2,
                },
                {
                  label: "Folder B",
                  value: 3,
                  children: [
                    {
                      label: "file b1",
                      value: 3.1,
                    },
                    {
                      label: "file b2",
                      value: 3.2,
                    },
                  ],
                },
              ],
            },
            {
              label: "file C",
              value: 4,
            },
            {
              label: "file D",
              value: 5,
            },
          ],
        },
      },
    ],
  },
  {
    id: "c-3",
    name: "FormItem",
    label: "表单项",
    toolList: [
      {
        id: "c-3-1",
        name: "ColorPicker",
        label: "颜色选择",
        initSchema: {
          ctype: "c-color-picker",
          name: "COLOR",
        },
      },
      {
        id: "c-3-2",
        name: "Checkbox",
        label: "复选框",
        initSchema: {
          ctype: "c-checkboxs",
          name: "checkboxs",
          labelField: "label",
          valueField: "value",
          options: [
            {
              label: "选项1",
              value: "选项1",
            },
            {
              label: "选项2",
              value: "选项2",
            },
          ],
        },
      },
      {
        id: "c-3-3",
        name: "DateTimeSelect",
        label: "时间选择",
        initSchema: {
          ctype: "c-datetime-select",
          name: "dateTimeRange",
        },
      },
      {
        id: "c-3-4",
        name: "Image",
        label: "图片上传",
        initSchema: {
          ctype: "c-input-upload",
          name: "image",
          label: "图片",
        },
      },
      {
        id: "c-3-5",
        name: "Image",
        label: "文件上传",
        initSchema: {
          ctype: "c-input-file",
          name: "file",
          label: "文件",
        },
      },
      {
        id: "c-3-6",
        name: "number",
        label: "数字输入",
        initSchema: {
          ctype: "c-input-number",
          name: "number",
          label: "数字",
        },
      },
      {
        id: "c-3-7",
        name: "select",
        label: "下拉框",
        initSchema: {
          ctype: "c-input-select",
          name: "下拉框",
          label: "下拉框",
          options: [
            {
              label: "C",
              value: "C",
            },
            {
              label: "N",
              value: "N",
            },
          ],
        },
      },
      {
        id: "c-3-8",
        name: "inputText",
        label: "文本输入",
        initSchema: {
          ctype: "c-input-text",
          name: "text",
          label: "文本",
        },
      },
      {
        id: "c-3-9",
        name: "inputTextarea",
        label: "富文本",
        initSchema: {
          ctype: "c-input-textarea",
          name: "textarea",
          label: "多行输入框",
        },
      },
      {
        id: "c-3-9",
        name: "COutputFile",
        label: "导出文件",
        initSchema: {
          ctype: "c-output-file",
          name: "outpufile",
          label: "导出文件",
        },
      },
      {
        id: "c-3-10",
        name: "tag",
        label: "标签",
        initSchema: {
          ctype: "c-tag-group",
          tagOptions:["tag1","tag2","tag3"]
        },
      },
      // {
      //   id: "c-3-11",
      //   name: "tag",
      //   label: "标签",
      //   initSchema: {
      //     ctype: "c-tag",
      //     name: "tag",
      //     label: "tag",
      //   },
      // },
      {
        id: "c-3-12",
        name: "radio",
        label: "单选框",
        initSchema: {
          ctype: "c-radio",
          name: "radio",
          label: "radio",
          options: [
            { label: "option1", value: "option1" },
            { label: "option2", value: "option2" },
            { label: "option3", value: "option3" },
          ],
        },
      },
      {
        id: "c-3-13",
        name: "switch",
        label: "Switch",
        initSchema: {
          ctype: "c-switch",
          name: "switch",
          label: "switch",
        },
      },
      {
        id: "t-3-14",
        name: "transfer",
        label: "穿梭框",
        initSchema: {
          ctype: "c-transfer",
          isFormItem:true,
          filterable: true,
          filterPlaceholder: "请输入",
          titles: ["左边", "右边"],
          buttonTexts: ["向左", "向右"],
          format: {
            noChecked: "${total}",
            hasChecked: "${checked}/${total}",
          },
          leftDefaultChecked: [1, 2],
          rightDefaultChecked: [2, 3],
          data: [
            { value: 1, desc: "Option1" },
            { value: 2, desc: "Option2" },
            { value: 3, desc: "Option3" },
            { value: 4, desc: "Option4" },
            { value: 5, desc: "Option5" },
            { value: 6, desc: "Option6" },
            { value: 7, desc: "Option7" },
            { value: 8, desc: "Option8" },
            { value: 9, desc: "Option9" },
            { value: 10, desc: "Option10" },
            { value: 11, desc: "Option11" },
            { value: 12, desc: "Option12" },
            { value: 13, desc: "Option13" },
            { value: 14, desc: "Option14" },
            { value: 15, desc: "Option15" },
            { value: 16, desc: "Option16" },
            { value: 17, desc: "Option17" },
          ],
          targetOrder: "unshift",
          propsAlias: {
            key: "value",
            label: "desc",
          },
        },
      },
      {
        id: "t-3-15",
        name: "timeSelect",
        label: "时间下拉",
        initSchema: {
          ctype: "c-time-select",
          name: "dataName",
          label: "dataName",
          start: "00:00",
          step: "00:01",
          end: "23:59",
        },
      },
      {
        id: "t-3-16",
        name: "icon",
        label: "图标",
        initSchema: {
          ctype: "c-icon",
          icon: "Edit",
        },
      },
      {
        id: "t-3-17",
        name: "timeline",
        label: "时间轴",
        initSchema: {
          ctype: "c-timeline",
          isFormItem:true,
          items: [
            {
              ctype: "c-timeline-item",
              time: "2024-05-01",
              title: "节点示例数据1",
              hasExpand: true,
              isExpand: true,
              body: [],
              // dndKey: () => Identity.newDndKey(),
            },
          ],
        },
      },
      {
        id: "t-3-18",
        name: "panel",
        label: "panel面板",
        initSchema: {
          ctype: "c-panel",
          title: "标题",
          isFormItem:true,
          body: [],
        },
      },
    ],
  },
  {
    id: "c-4",
    name: "Ability",
    label: "功能",
    toolList: [
      {
        id: "t-4-1",
        name: "Button",
        label: "按钮",
        initSchema: {
          ctype: "c-button",
          content: "按钮1",
        },
      },
      {
        id: "t-4-2",
        name: "Action",
        label: "行为按钮",
        initSchema: {
          ctype: "c-action",
          content: "按钮1",
          actionType: "submit",
        },
      },
      {
        id: "t-4-3",
        name: "wafer",
        label: "Wafer",
        initSchema: {
          ctype: "c-wafer",
          waferMapData: {
            waferid: "0G4G8G17SLF6",
            row: 38,
            column: 36,
            sourceText:
              ".............XXXGGGXGXX........................XXXGGGGGGGGGGGX...................XXXXXGGGGGGGGGGGGX................XXXXXGGGGGGGGGGGGGGXGX.............XGGGXXGGGGGGGGGXGGGGGGGX...........XXXGGXGGGGGGGGGGXXGGGGGGXX.........XXXXGXXGGGGGGGGGGXXXGGGGXXXX........XXXXGXGGGGGGGGGGGGGGGGXGGXXXX......GXXXXXXGGGGGGGGGGGGGGGGGGGXGGX.....XGXXXGXGXXGGGGGXGGGGGGGGGGXGGXXX....XXXGXXGGGGGGGGGGGGGGGGGGGGGGGGXX...XXXXXGGGGGGGGGGGGGGGGGGGXGGGGGGXGX..XXXXXGXGGGGGGGGGXGGXGGGGGXGGGGGXGG..XXXXXXXGGGGGGGXGGXXGXGGGGGGGXXXXXGXXXXXXGXXXGGGGGXXXXXXXXXGGGGGGGXGGXGXXXXXXGXXXGGXGGXXXXXXXXXXGGGGGGGGXXXXXXXXXXXXXXXGXXXXXXXXXXXXXGGGXXXXXGXXXXXGGXXXXXGGXXXXGGGGGXXXXGGGXXXGGGGXXXXXXXXXXXXGXXXXXXGGGXXXXGGGXXXGGGGXXXXXGGXXGGXGXXXXGXXGGXXXXGGGGXXGGGXXXGXGGGGXXGXXXXXXGGGGGXXXXXGGXXXXGGXXXXGGGGXXXXGXXXXXXXGGXXXGGXXGXXXXXXXXXXGGGXXXXXXXXGXXXGGGGXGGGXGGXXXXXXGXXXXXXXXXXXXGGGGXGGGGGGGGGGXXXXXXXXXX.GXXXXGGGGXXGGGGGGGGGGGGGGXXGXXGGXXX.XGGGGGGGGGGGGGGGGXGGGGGGGGGGXGGXXX..XGGGGGGGGGGGGGGGGGGGGGGGGGXXXXXXXX...GGXGGGGGGGGGGGXGGGGGGXXGGXXXXXXX....XXGGXXGGGGGGGGGGGGGGGXXGGXXXXXXX.....XXGGGGGGGGGXGGGGGGGGXXGXGXXXXX.......XGGGGGGGGGGGGGGGGGXGGGXXXXXXX.......XXGXGGGGGGGGGGGGGGGGGGXXXXXX.........XGGGXXGGGGGGGGGGGGXGGGGXXX...........XGXXXXXGXXXGGGXGXXGGXXGX.............XXXXXXGXXXXGXXXXXXXXXX................XXXXXGGGXXGXXXGXXX....................XXGGGGGXXXXXXXX.......................XXGGGXXXXX.............",
            goodBin: ["G"],
          },
        },
      },
      {
        id: "t-4-4",
        name: "strip",
        label: "Strip",
        initSchema: {
          ctype: "c-strip",
          ww: 20,
          hh: 20,
          gap: 2,
          isShowGoldEdge: true,
          isCross: false,
          stripMapData: {
            stripid: "CRS2245N006.007-01",
            cellGrades:
              "0,9,0,0,9,0,0,0,0,0,0,9,0,0,0,0,9,0,0,9,0,0,0,0,0,0,9,0,0,9,0,9,0,0,9,0,0,0,0,9,0,9,0,0,0,0,9,0,0,9,0,0,0,9,0,0,9,0,0,9",
            row: 4,
            column: 15,
            block: 1,
            colormapping: {
              0: "00CC00",
              9: "0000FF",
              200: "FFFFFF",
              300: "FFFFFF",
              400: "FFFF00",
              999: "FF0000",
              "3XX": "FF0000",
              "4XX": "FF0000",
              "8XX": "00CC00",
              R: "FF0000",
              N: "FFFFFF",
            },
            goodCode: "0",
            dummyCode: "400",
          },
        },
      },
      {
        id: "t-4-5",
        name: "each",
        label: "循环组件",
        initSchema: {
          ctype: "c-n-each",
          source: [{}],
          body: [],
        },
      },
    ],
  },
  {
    id: "c-5",
    name: "Others",
    label: "其他",
    toolList: [
      {
        id: "t-5-1",
        name: "Tpl",
        label: "模板",
        initSchema: {
          ctype: "tpl",
          tpl: "模板1",
        },
      },
      {
        id: "t-5-2",
        name: "editData",
        label: "ace编辑器",
        initSchema: {
          ctype: "c-format-viewer",
          format:"text"
        },
      },
      {
        id: "t-5-3",
        name: "tooltips",
        label: "Tooltips",
        initSchema: {
          ctype: "c-tooltips",
          content: "测试数据",
          name: "tooltips",
          label: "tooltips",
          body: [],
        },
      },
      {
        id: "t-5-4",
        name: "dropdown",
        label: "下拉菜单",
        initSchema: {
          ctype: "c-dropdown",
          name: "dropdown",
          label: "下拉菜单",
          buttons: [],
        },
      },
      {
        id: "t-5-5",
        label: "摩纳哥编辑器",
        initSchema: {
          ctype: "c-monaco",
          isFormItem:true,
          language:"javascript",
          theme:"vs-dark"
        }
      },
    ],
  },
  //图表组件的定义比较特殊
  charts,
  //扩展组件包
  extlibs,
];
export { tools };
