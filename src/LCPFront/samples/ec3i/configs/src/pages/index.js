import CustomPage from "./CustomPage.vue";
import CustomRecipeReport from "./CustomRecipeReport.vue";
import CStripMapEdit from "./stripMapManagement/stripMapEdit/index.js";
import CStripMapMergeStripFile from "./stripMapManagement/stripMappingMergeStripFile/index.js";
import CStripMapMergeOriginFile from "./stripMapManagement/stripMappingMergeOriginFile/index.js";
import CStripMapTraceList from "./stripMapManagement/stripMapTraceList/index.js";
import CStripMapTransferList from "./stripMapManagement/stripMapTransferList/index.js";
import CWaferMapPreviewSecond from "./waferMapPreviewSecond/index.js";
import CWaferMapListSearchSecond from "./waferMapListSearchSecond/index.js";
import CustomAbnormalCrlReport from "./abnormalCrlReport/index.js";
import CustomeqpLockStatus from "./eqpLockStatus/index.js";
import CustomrecipeUpload from "./recipeUpload/index.js";
import CustombyOffFile from "./byOffFile/index.js";
import CustomrecipeApproveConfirm from "./recipeApproveConfirm/index.js";
import CustomrecipeApprove from "./recipeApprove/index.js";
import CustomthreeAuditSelect from "./threeAuditSelect/index.js";
import CeptAlarmReport from "./eptAlarmReport/eptAlarmReport.vue";
import CeptEqpOeeReport from "./eptEqpOeeReport.vue";
import CWaferMapSearchSecond from "./waferMapSearchSecond/index.js";
import CustomoutputStateAnalysis from "./outputStateAnalysis/src/CustomoutputStateAnalysis.vue";
import CWaferMapEditSecond from "./waferMapEditSecond/index.js";
import CWaferMapSpinSecond from "./waferMapSpinSecond/index.js";
import CWaferMapMergeSecond from "./waferMapMergeSecond/index.js";
import CWaferMapRealTimeOpeSecond from "./waferMapRealTimeOpeSecond/index.js";
import CeptEqpOeeChart from "./eptEqpOeeChart/eptEqpOeeChart.vue";
import CeptGLRByHourReport from "./eptGLRByHourReport.vue";
import CeptRecipeParaCheckReport from "./eptRecipeParaCheckReport.vue";
import CppcManualVaild from "./ppcManualVaild/index.js";
import WbTable from "./ppc/wbTable";
import UpdateRecipe from "./ppc/updateRecipe.vue";
import RecipeCompareDetail from "./ppc/recipeCompareDetail.vue";
import WbRecipeUpload from "./ppc/wbRecipeUpload.vue";
import CTaskList from "./taskList/index.js";
import EMapWi from "./eMapWi/eMapWi.vue";
import CThreeAudit from "./threeAudit/index.js";
import PageDesign from "./pageDesign/index.js";
import CFmbHomePage from "./fmbHomePage/index.js";
const pages = {
  "custom-page": CustomPage,
  "c-stripmap-edit": CStripMapEdit,
  "c-stripmap-merge-stripfile": CStripMapMergeStripFile,
  "c-stripmap-merge-originfile": CStripMapMergeOriginFile,
  "c-stripmap-transferlist": CStripMapTransferList,
  "custom-stripMapTraceList": CStripMapTraceList,
  "custom-RecipeReport": CustomRecipeReport,
  "custom-waferMapPreviewSecond-page": CWaferMapPreviewSecond, //waferMap预览，完全自定义页面
  "custom-waferMapListSearchSecond-page": CWaferMapListSearchSecond, //waferMap清单查询，完全自定义页面
  "custom-AbnormalCrlReport": CustomAbnormalCrlReport,
  "custom-outputStateAnalysis": CustomoutputStateAnalysis,
  "custom-eqpLockStatus": CustomeqpLockStatus,
  "custom-recipeUpload": CustomrecipeUpload,
  "custom-byOffFile": CustombyOffFile,
  "custom-recipeApproveConfirm": CustomrecipeApproveConfirm,
  "custom-recipeApprove": CustomrecipeApprove,
  "custom-threeAuditSelect": CustomthreeAuditSelect,
  "c-eptAlarmReport": CeptAlarmReport,
  "c-ppcManualVaild": CppcManualVaild,
  "c-eptEqpOeeReport": CeptEqpOeeReport,
  "c-eptEqpOeeChart": CeptEqpOeeChart,
  "c-eptGLRByHourReport": CeptGLRByHourReport,
  "c-eptRecipeParaCheckReport": CeptRecipeParaCheckReport,
  "custom-waferMapSearchSecond-page": CWaferMapSearchSecond, //waferMap查询，完全自定义页面
  "custom-waferMapEditSecond-page": CWaferMapEditSecond, //waferMap编辑，完全自定义页面
  "custom-waferMapSpinSecond-page": CWaferMapSpinSecond, //waferMap旋转，完全自定义页面
  "custom-waferMapMergeSecond-page": CWaferMapMergeSecond, //waferMap合并，完全自定义页面
  "custom-waferMapRealTimeOpeSecond-page": CWaferMapRealTimeOpeSecond, //wafer实时作业展示，完全自定义页面
  "custom-wb-table": WbTable,
  "custom-update-recipe": UpdateRecipe,
  "custom-recipe-compare-detail": RecipeCompareDetail,
  "custom-wb-recipe-upload": WbRecipeUpload,
  "custom-system-taskList": CTaskList,
  "custom-eMapWi": EMapWi,
  "custom-threeAudit": CThreeAudit,
  "custom-pageDesign": PageDesign,
  "c-fmb-home-page": CFmbHomePage,
};

export default pages;
