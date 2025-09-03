import CI18nSelect from "@/widgets/base/i18nselect";
import CThemeBgSelect from "@/widgets/base/themeBgSelect";
import CThemeSelect from "@/widgets/base/themeSelect";

// import CApp from "@/widgets/base/app";
import CRouterApp from "@/widgets/base/routerApp";
import CPage from "@/widgets/base/page";

import CTable from "@/widgets/base/table";
import CDataGrid from "@/widgets/base/datagrid";
import CCRUD from "@/widgets/base/crud";

import CDivider from "@/widgets/base/divider";

import CButton from "@/widgets/base/button";
import CAction from "@/widgets/base/action";

import CForm from "@/widgets/base/form";
import CInputText from "@/widgets/base/formitem/inputtext";
import CInputSelect from "@/widgets/base/formitem/inputselect";
import CDateTimeSelect from "@/widgets/base/formitem/date";
import CContainer from "@/widgets/base/container";
import CFlex from "@/widgets/base/flex";
import CGrid from "@/widgets/base/grid";
import CGrid2D from "@/widgets/base/grid2d";
import CHBox from "@/widgets/base/hbox";
import CCollapseGroup from "@/widgets/base/collapseGroup";
import CCollapse from "@/widgets/base/collapse";
import CPagination from "@/widgets/base/pagination";
import CPanel from "@/widgets/base/panel";

import CCheckBox from "@/widgets/base/formitem/checkbox";
import CCheckBoxs from "@/widgets/base/formitem/checkboxs";
import CTag from "@/widgets/base/formitem/tag";
import CNotification from "@/widgets/base/notification";
import CTooltips from "@/widgets/base/tooltips";
import CSwitch from "@/widgets/base/switch";
import CRadio from "@/widgets/base/radio";
import CIcon from "@/widgets/base/icon";
import CDropDown from "@/widgets/base/dropdown";
import CInputTree from "@/widgets/base/tree";
import CEach from "@/widgets/base/each";
import CApproval from "@/widgets/business/approval";
import CInputTable from "@/widgets/base/inputTable";
import COutputFile from "@/widgets/base/formitem/outputfile";
import CInputFile from "@/widgets/base/formitem/inputfile";
import CStrip from "@/widgets/base/strip";
import { CWafer, CNewWafer } from "@/widgets/base/wafer/index.js";
import CStripHist from "@/widgets/base/striphist";
import CInputNumber from "@/widgets/base/formitem/inputnumber";

import CColorPicker from "@/widgets/base/colorPicker";
import CInputTextarea from "@/widgets/base/formitem/inputtextarea";
import CInputUpload from "@/widgets/base/formitem/inputUpload";
import CTabs from "@/widgets/base/tabs";
import CWrapper from "@/widgets/base/wrapper";
import CPortlet from "@/widgets/base/portlet";
import CTimeline from "@/widgets/base/timeline";
import CImage from "@/widgets/base/formitem/image";
import CButtonToolbar from "@/widgets/base/buttonToolbar";
import CThemeSetting from "@/widgets/base/themeSetting";

import CColor from "@/widgets/base/colorShow";

import CDialog from "@/widgets/base/dialog";
import CTransfer from "@/widgets/base/transfer";
import CTimeSelect from "@/widgets/base/timeSelect";
import CTagGroup from "@/widgets/base/tagGroup";
import CFormatViewer from "@/widgets/base/formatViewer";
import CTableTree from "@/widgets/base/tableTree";

import CEChart from "@/widgets/base/echart";
import CRawEchart from "@/widgets/base/rawechart";

import CNFlex from "@/widgets/base/nflex";
import CNTabs from "@/widgets/base/nTabs";
import CNGrid from "@/widgets/base/nGrid";
import CNHBox from "@/widgets/base/nHBox";
import CNGrid2D from "@/widgets/base/nGrid2d";
import CNEach from "@/widgets/base/nEach";
import CNInputTree from "@/widgets/base/nTree";
import CMonaco from "@/widgets/base/monaco";

//扩展库包
import CPlotly from "./extlibs/plotly";
import CVTable from "./extlibs/visactor/vtable";
import CVChart from "./extlibs/visactor/vchart";

const widgets = {
  install(app, options) {
    app.component("c-i18n-select", CI18nSelect); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-theme-bg-select", CThemeBgSelect); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-theme-select", CThemeSelect); //依照官方推荐,此处尽可能采用大驼峰命名格式

    // 配置此应用
    // app.component("c-app", CApp); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-router-app", CRouterApp); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-page", CPage); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-table", CTable); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-datagrid", CDataGrid); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-crud", CCRUD); //依照官方推荐,此处尽可能采用大驼峰命名格式

    app.component("c-divider", CDivider); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-button", CButton); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-action", CAction); //依照官方推荐,此处尽可能采用大驼峰命名格式

    app.component("c-form", CForm); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-input-text", CInputText); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-input-select", CInputSelect); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-datetime-select", CDateTimeSelect); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-container", CContainer);
    app.component("c-flex", CFlex);

    app.component("c-grid", CGrid);
    app.component("c-grid-2d", CGrid2D);
    app.component("c-hbox", CHBox);
    app.component("c-collapse-group", CCollapseGroup);
    app.component("c-collapse", CCollapse);
    app.component("c-checkbox", CCheckBox); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-checkboxs", CCheckBoxs); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-tag", CTag); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-notification", CNotification); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-tooltips", CTooltips); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-switch", CSwitch); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-radio", CRadio); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-icon", CIcon); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-dropdown", CDropDown); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-input-tree", CInputTree); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-each", CEach); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-approval", CApproval); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-input-table", CInputTable); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-output-file", COutputFile); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-input-file", CInputFile); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-strip", CStrip); //依照官方推荐,此处尽可能采用大驼峰命名格式
    // app.component("c-wafer", CWafer); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-striphist", CStripHist); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-input-number", CInputNumber); //依照官方推荐,此处尽可能采用大驼峰命名格式

    app.component("c-pagination", CPagination);
    app.component("c-panel", CPanel);
    app.component("c-color-picker", CColorPicker);
    app.component("c-input-textarea", CInputTextarea);
    app.component("c-input-upload", CInputUpload);
    app.component("c-tabs", CTabs);
    app.component("c-wrapper", CWrapper);
    app.component("c-portlet", CPortlet);
    app.component("c-timeline", CTimeline);
    app.component("c-image", CImage);
    app.component("c-color", CColor);
    app.component("c-button-toolbar", CButtonToolbar);

    app.component("c-dialog", CDialog);
    app.component("c-theme-setting", CThemeSetting);
    app.component("c-transfer", CTransfer);
    app.component("c-time-select", CTimeSelect);
    app.component("c-tag-group", CTagGroup);
    app.component("c-format-viewer", CFormatViewer);
    app.component("c-table-tree", CTableTree);

    app.component("c-echart", CEChart);
    app.component("c-raw-echart", CRawEchart);

    app.component("c-n-flex", CNFlex);
    app.component("c-n-tabs", CNTabs);
    app.component("c-n-grid", CNGrid);
    app.component("c-n-hbox", CNHBox);
    app.component("c-n-grid-2d", CNGrid2D);
    app.component("c-n-each", CNEach);
    app.component("c-wafer", CNewWafer); //依照官方推荐,此处尽可能采用大驼峰命名格式
    app.component("c-n-input-tree", CNInputTree); //依照官方推荐,此处尽可能采用大驼峰命名格式

    //扩展库包
    app.component("c-plotly", CPlotly);
    app.component("c-vtable", CVTable);
    app.component("c-vchart", CVChart);
    app.component("c-monaco", CMonaco);
  },
};

const components = {
  CStrip: CStrip,
  CStripHist: CStripHist,
  CTag: CTag,
  CWafer: CWafer,
  COutputFile: COutputFile,
};
export { components };

export default widgets;
