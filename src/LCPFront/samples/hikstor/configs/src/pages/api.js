const GetEqpCountReport = "/api/HomeData/GetEqpCountReport";
const GetFactory = "api/Common/GetFactory";
const GetAllEqpType = "api/eqpManagement/GetAllEqpStation";
const GetAllEqpModel = "api/eqpManagement/GetAllEqpModel";
const GetCheckFailReport = "api/Ept/GetCheckFailReport";
const GetEqpTypeByFacId = "api/Common/GetEqpTypeByFacId";
//设备报警记录
const EptEqpAlarmReport_START_TIME =
  import.meta.env.MODE === "production"
    ? new Date()
    : new Date(2021, 1, 1, 10, 10);
//产出报表分析
const EptOutPutReport_REPORT_TYPE = import.meta.env.MODE === "production" ? '' : "output"
const GetEqpType = "/api/Common/GetEqpType";
const GetEqpModelByTypeByFacId = "/api/Common/GetEqpModelByTypeByFacId";
const GetAlarmReportList = "/api/Ept/GetAlarmReportList";
const GetAlarmReportRequest = "/api/Ept/GetAlarmReportRequest";
const GetELReportRequest = "/api/Ept/GetELReportRequest";
const GetOutPutData = "/api/Mes/GetOutPutData";
const GetOutSumData = "/api/Mes/GetOutSumData";
const GetCheckFailNameInfoList = "/api/Ept/GetCheckFailNameInfoList";
const GetEqpOeeInfo = "/api/Ept/GetEqpOeeInfo";
const GetOeeEqpStateHist = "/api/Ept/GetOeeEqpStateHist";
const GetEqpFacId = "/api/Common/GetEqpFacId";
const GetEqpOeeChartInfo = "/api/Ept/GetEqpOeeChartInfo";
const GetEqpGlrChartInfo = "/api/Ept/GetEqpGlrChartInfo";
const GetEqpHist = "/api/Ept/GetEqpHist";
const GetEqpId = "/api/Common/GetEqpId";
const GetEqpIdByModel = "/api/Common/GetEqpIdByModel";
const GetEqpModelByType = "/api/Common/GetEqpModelByType";
const GetEqpRunTimePercentageInfo = "/api/Ept/GetEqpRunTimePercentageInfo";
const GetAllEqpInfo = "/api/EqpManagement/GetAllEqpInfo";
const getRecipeNgListByRecipeId = "/api/Ept/getRecipeNgListByRecipeId";
const getRecipeNgListByRecipeIdModelId = "/api/Ept/getRecipeNgListByRecipeIdModelId";
const getRecipeNgListQueryByCriteria = "/api/Ept/getRecipeNgListQueryByCriteria";
const getRecipeNgListInfo = "/api/Ept/getRecipeNgListInfo";
const GetSetEqpIds = "/api/Ept/GetSetEqpIds";
const SaveBatchEqpLockInfo = "/api/Ept/SaveBatchEqpLockInfo";
const GetSwitchConfigOptions = "/api/SystemManagement/GetSwitchConfigOptions";
const GetEqpFunManagerSummary = "/api/Ept/GetEqpFunManagerSummary";
const SaveEqpLockInfo = "/api/Ept/SaveEqpLockInfo";
const GetModelFunManagerSummary = "/api/Ept/GetModelFunManagerSummary";
const GetEqpFunManager = "/api/Ept/GetEqpFunManager";
const DeleteEqpFuncManager = "/api/Ept/DeleteEqpFuncManager";
const GetEnumDefValFull = "/api/SystemManagement/GetEnumDefValFull";
const InitComboProdType = "/api/Recipe/InitComboProdType";
const GetEQPTypeList = "/api/StripMap/GetEQPTypeList";
const GetRecipeListAction = "/api/Recipe/GetRecipeListAction";
const SaveMdmRecipeIdAlias = "/api/Recipe/SaveMdmRecipeIdAlias";
const GetRecipeAliasInfo = "/api/Recipe/GetRecipeAliasInfo";
const UploadRecipeAction = "/api/Recipe/UploadRecipeAction";
const GetRecipeDraftList = "/api/Recipe/GetRecipeDraftList";
const GetEQPListByModel = "/api/StripMap/GetEQPListByModel";
const GetEqpModelID = "/api/StripMap/GetEqpModelID";
const QueryRecipeListApprove = "/api/Recipe/QueryRecipeListApprove";
const DownLoadByOffFile  = "/api/Recipe/DownLoadByOffFile";
const DelByOffFile = "/api/Recipe/DelByOffFile";
const GetByOffFiles = "/api/Recipe/GetByOffFiles";
const GetParamSpecList = "/api/Recipe/GetParamSpecList";
const ApproveRecipe = "/api/Recipe/ApproveRecipe";
const UpByOffFile = "/api/Recipe/UpByOffFile";
const GetProcessTraceInfo = "/api/Bpm/GetProcessTraceInfo";

export {
  GetEqpCountReport,
  EptEqpAlarmReport_START_TIME,
  EptOutPutReport_REPORT_TYPE,
  GetFactory,
  GetAllEqpType,
  GetAllEqpModel,
  GetCheckFailReport,
  GetEqpType,
  GetEqpModelByTypeByFacId,
  GetAlarmReportList,
  GetAlarmReportRequest,
  GetELReportRequest,
  GetEqpTypeByFacId,
  GetOutPutData,
  GetOutSumData,
  GetCheckFailNameInfoList,
  GetEqpOeeInfo,
  GetOeeEqpStateHist,
  GetEqpFacId,
  GetEqpOeeChartInfo,
  GetEqpGlrChartInfo,
  GetEqpHist,
  GetEqpId,
  GetEqpIdByModel,
  GetEqpRunTimePercentageInfo,
  GetEqpModelByType,
  GetAllEqpInfo,
  getRecipeNgListByRecipeId,
  getRecipeNgListByRecipeIdModelId,
  getRecipeNgListQueryByCriteria,
  getRecipeNgListInfo,
  GetSetEqpIds,
  SaveBatchEqpLockInfo,
  GetSwitchConfigOptions,
  GetEqpFunManagerSummary,
  SaveEqpLockInfo,
  GetModelFunManagerSummary,
  GetEqpFunManager,
  DeleteEqpFuncManager,
  GetEnumDefValFull,
  InitComboProdType,
  GetEQPTypeList,
  GetRecipeListAction,
  SaveMdmRecipeIdAlias,
  GetRecipeAliasInfo,
  UploadRecipeAction,
  GetRecipeDraftList,
  GetEQPListByModel,
  GetEqpModelID,
  QueryRecipeListApprove,
  DownLoadByOffFile,
  DelByOffFile,
  GetByOffFiles,
  GetParamSpecList,
  ApproveRecipe,
  UpByOffFile,
  GetProcessTraceInfo,
};
