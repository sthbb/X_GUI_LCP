//TOP10报警记录 
const EptAlarmReport_FAC_ID = process.env.NODE_ENV === "production" ? '' : "CZHY-C"
const EptAlarmReport_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//设备报警记录
const EptEqpAlarmReport_START_TIME = process.env.NODE_ENV === "production" ? new Date() : new Date(2021, 1, 1, 10, 10)
//OEE报表
const EptEqpOeeReport_STRAT_TIME = process.env.NODE_ENV === "production" ? new Date() : new Date(2021, 10, 1, 10, 10)
//程序参数对比
const EptRecipeParaCheckReport_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "WaferSaw"
//设备锁机状态
const EptLockStatus_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const EptLockStatus_EQP_ID = process.env.NODE_ENV === "production" ? '' : "HDB005"
//产出报表分析
const EptOutPutReport_REPORT_TYPE = process.env.NODE_ENV === "production" ? '' : "output"


export {
    EptAlarmReport_FAC_ID,
    EptAlarmReport_EQP_TYPE,
    EptEqpAlarmReport_START_TIME,
    EptRecipeParaCheckReport_EQP_TYPE,
    EptLockStatus_MODEL_ID,
    EptLockStatus_EQP_ID,
    EptOutPutReport_REPORT_TYPE,
    EptEqpOeeReport_STRAT_TIME
  };