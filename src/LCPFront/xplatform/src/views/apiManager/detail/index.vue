<template>
    <div style="display: flex; flex-direction: column;justify-content: space-between;height: 100%;" ref="topDivRef">
        <div style="flex:1;">
            <vxe-grid v-bind="gridOptions" ref="gridRef" v-on="gridEvents">
                <template #operate_header>
                    <div class="operateHeader">
                        <div>{{ $t('operation') }}</div>
                        <div style="cursor: pointer;" @click="showEdit"><el-icon>
                                <Plus />
                            </el-icon></div>
                        <div style="cursor: pointer;" @click="refreshData"><el-icon>
                                <Refresh />
                            </el-icon></div>
                    </div>
                </template>
                <template #operate="{ row }">
                    <div class="operateItem">
                        <div>
                            <el-icon @click="updateApiTestInstance(row)" style="cursor: pointer;">
                                <Edit />
                            </el-icon>
                        </div>
                        <div>
                            <el-icon @click="delApiTestInstance(row)" style="color: red;cursor: pointer;">
                                <Delete />
                            </el-icon>
                        </div>
                    </div>
                </template>
            </vxe-grid>
        </div>
        <div :style="responseResultStyle">
            <responseResult @expandOrCollapse="expandOrCollapse" ref="responseResultRef">
                <template #responses>
                    <response :responseInfo="responseInfo"></response>
                </template>
                <template #testHistory>
                    <testHistory ref="testHistoryRef"></testHistory>
                </template>
            </responseResult>
        </div>
    </div>
    <div>
        <el-button :type="isBeginTest ? 'danger' : 'success'" class="floating-button" circle
            :icon="isBeginTest ? VideoPause : VideoPlay" @click="testOperate()"></el-button>
    </div>

    <vxe-modal v-model="isShowEditModel" @close="editModelClose" width="660px">
        <template #title>
            {{ editTitle }}
        </template>
        <template #default>
            <edit ref="editRef" :apiTestInstanceDetail="apiTestInstanceDetail" @saveSuccess="saveSuccess"></edit>
        </template>
    </vxe-modal>
</template>
<script setup>
import { reactive, inject, ref, nextTick } from 'vue'
import { emitNames, provideNames, resCode,reqContentType,multipartHeader,isJson } from '@/common'
import { ElMessage, ElMessageBox } from 'element-plus';
import { useI18n } from 'vue-i18n';
import edit from './editMultiFileTestInstance'
import responseResult from './responseResult'
import { VideoPlay, VideoPause } from '@element-plus/icons-vue'
import response from './responseResult/response'
import testHistory from './responseResult/testHistory'
import axios from "axios";
//获取翻译方法
const { t } = useI18n();
const editRef = ref();
const gridRef = ref();
const topDivRef = ref();



/**
 * 属性定义区域
 */
//接口详情
const props = defineProps({
    apiId: {
        type: String,
    }
})



/**
 * 变量定义区域
 */
//注入api接口对象
const api = inject(provideNames.apiName);

//vxe-grid选项
const gridOptions = reactive({
    border: true,
    loading: false,
    showOverflow:true,
    columns: [
        { type: 'checkbox', width: 35 },
        { type: 'seq', width: 35 },
        { field: 'Name', title: t('instance_name') },
        { field: 'ReqMethod', title: t('req_method'), width: 100 },
        { field: 'QueryParams', title: t('params') },
        { field: 'Body', title: t('req_body') },
        { field: 'CreateTime', title: t('create_time') },
        {
            width: 100,
            slots: {
                header: 'operate_header',
                default: 'operate'
            }
        },
    ],
    data: [],
    rowConfig: {
        keyField: 'Id',
        isHover: true,
        isCurrent: true,
    },
    columnConfig: {
        resizable: true
    },
})

//vxe-grid事件
const gridEvents = {
    //当前行改变
    currentChange(params) {
        if(params.newValue)
        {
            //选中行发生改变
            chooseInstanceId.value=params.newValue.Id;
        }
        else
        {
            chooseInstanceId.value=params.Id;
        }
        //通过实例Id获取实例对应的响应结构以及测试历史
        testHistoryRef.value.getTestHistory(chooseInstanceId.value);
        const responseResCom = responseResultRef.value;
        //如果测试历史没显示则默认显示
        if (!responseResCom.isExpand) {
            responseResCom.toggleExpand();
        }
    }
}
//显示编辑弹框
const isShowEditModel = ref(false);
const editTitle = ref('');

//测试实例详情
const apiTestInstanceDetail = ref({
    Id: undefined,
    ApiId: undefined,
    Name: undefined,
    ReqMethod: undefined,
    Path: undefined,
    QueryParams: undefined,
    ContentType: undefined,
    Body: undefined,
    FormData:undefined,
});
//结果标签样式
const responseResultStyle = reactive({
    flex: undefined,
    height: 'auto',
})
//父div高度
const topDivHeight = ref(undefined);
//当前结果和历史结果tab高度
const responseTabHeight = ref(40);
//结果是否折叠
const resExpand = ref(false);
//是否开始测试
const isBeginTest = ref(false);
//底部结果对象
const responseResultRef = ref();
//测试历史对象
const testHistoryRef = ref();
//是否加载过数据
const isLoaded = ref(false);
//取消请求controller
const abortCtrl = ref(undefined);


//接口响应结构
const responseInfo = ref([]);

//选择的实例
const chooseInstanceId=ref('');

/**
 * 定义事件区域
 */
const emits = defineEmits([emitNames.updateProgress,emitNames.updateInstanceCount]);


/**
 * 定义方法区域
 */
//显示编辑
const showEdit = () => {
    if (!props.apiId) {
        ElMessage.warning(t('please_choose_api'));
        return;
    }
    //获取接口详情
    api.apiManager.getApiDetail(props.apiId).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        isShowEditModel.value = true;
        editTitle.value = t('add_test_instance');
        const instanceDetail = {
            ApiId: resData.Data.Id,
            ReqMethod: resData.Data.ReqMethod,
            Path: resData.Data.Path,
            QueryParams: resData.Data.QueryParams,
            ContentType: resData.Data.ContentType,
            Body: undefined,
            FileParamName:resData.Data.FileParamName,
            FormData:resData.Data.FormData,
        }
        if (isJson(resData.Data.Body)) {
            instanceDetail.Body = JSON.stringify(JSON.parse(resData.Data.Body), null, 2)
        }
        else{
            instanceDetail.Body = resData.Data.Body
        }
        nextTick(() => {
            editRef.value.setFormValue(instanceDetail);
        })

    });
}

//刷新测试实例
const refreshData = () => {
    //不存在Id则不查询
    if (!props.apiId) {
        gridOptions.data=[];
        return;
    }
    gridOptions.loading = true;
    //获取测试实例
    api.apiManager.getTestInstances({
        apiId: props.apiId
    }).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            gridOptions.loading = false;
            return;
        }
        isLoaded.value = true;
        gridOptions.loading = false;
        gridOptions.data = resData.Data.Datas;
        getLastInstanceChoose();
        nextTick(() => {
            expandOrCollapse(resExpand.value);
        })
    })
}
//获取最新测试实例选择
const getLastInstanceChoose = () => {
    //获取最新选择的测试实例
    api.apiManager.getLastInstanceChoose({
        apiId: props.apiId
    }).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        responseResultRef.value.setTestHisShow();
        //查询需要选中的行
        const checkRows = gridRef.value.data.filter(w => resData.Data.indexOf(w.Id) > -1);
        if (checkRows.length == 0) {
            gridRef.value.clearCheckboxRow();
            if(gridOptions.data.length>0)
            {
                gridRef.value.setCurrentRow(gridOptions.data[0]);
                gridEvents.currentChange(gridOptions.data[0]);
            }
            
            return;
        }
        gridRef.value.setCheckboxRow(checkRows, true);
        nextTick(()=>{
            gridRef.value.setCurrentRow(checkRows[0]);
            gridEvents.currentChange(checkRows[0]);
        })
    })
}
//保存成功方法
const saveSuccess = (isAdd) => {
    isShowEditModel.value = false;
    if(isAdd===true)
    {
        emits(emitNames.updateInstanceCount,props.apiId,1);
    }
    refreshData();
}
//关闭编辑窗口
const editModelClose = () => {
    editRef.value.resetForm();
}
//更新测试实例
const updateApiTestInstance = (row) => {
    //获取测试实例详情
    api.apiManager.getTestInstancesDetail(row.Id).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        isShowEditModel.value = true;
        editTitle.value = t('edit_test_instance');
        apiTestInstanceDetail.value = resData.Data;

    });
}
//删除实例
const delApiTestInstance = (row) => {
    //删除确认提示
    ElMessageBox.confirm(
        t('del_confirm'),
        t('warning'),
        {
            confirmButtonText: t('confirm'),
            cancelButtonText: t('cancel'),
            type: 'warning',
        }).then(() => {
            api.apiManager.delTestInstances(row.Id).then(res => {
                const resData = res.data;
                //后台返回异常
                if (resData.Code != resCode.normal) {
                    ElMessage.error(resData.Msg);
                    return;
                }
                ElMessage.success(t('del_success'));
                refreshData();
                emits(emitNames.updateInstanceCount,row.ApiId,-1);
            })
        })
        .catch(() => { })
}
//展开或收缩方法
const expandOrCollapse = (isExpand) => {
    resExpand.value = isExpand;
    topDivHeight.value = topDivRef.value.offsetHeight;
    if (isExpand) {
        const avgHeight = topDivHeight.value / 2;
        const tableHeight = avgHeight - 50;
        const reponseResultHeight = avgHeight + 50
        expandOrCollapseSetting(tableHeight, reponseResultHeight, undefined);
        //response和测试历史tab标签高度
        const resHeaderHeight = 36;
        const resContentHeight = reponseResultHeight - resHeaderHeight;
        responseResultRef.value.setResContentHeight(resContentHeight);
        testHistoryRef.value.setUlHeight(resContentHeight);
        return;
    }
    expandOrCollapseSetting(topDivHeight.value - responseTabHeight.value, 'auto', undefined);
}

//展开或者折叠设置
const expandOrCollapseSetting = (gridHeightValue, resHeightValue, flexValue) => {
    if (gridOptions.data.length > 0) {
        gridOptions.height = gridHeightValue + 'px';
    }
    nextTick(() => {
        responseResultStyle.height = resHeightValue == 'auto' ? resHeightValue : resHeightValue + 'px';
        responseResultStyle.flex = flexValue;
    })
}
//测试操作
const testOperate = async () => {
    if (isBeginTest.value) {
        //暂停确认提示
        ElMessageBox.confirm(
            t('pause_confirm'),
            t('warning'),
            {
                confirmButtonText: t('confirm'),
                cancelButtonText: t('cancel'),
                type: 'warning',
            }).then(() => {
                abortCtrl.value.abort();
                isBeginTest.value = !isBeginTest.value;
            })
            .catch(() => { })
        return;
    }

    //判断是否有选中的记录
    const checkRows = gridRef.value.getCheckboxRecords(true);
    if (checkRows.length == 0) {
        ElMessage.warning(t('please_choose_test_instance'));
        return;
    }
    // let isMinIO=checkRows.some(s=>s.ContentType==reqContentType.minio);
    // //判断是否是minio
    // if(isMinIO&&checkRows.some(s=>!s.UpFile))
    // {
    //     ElMessage.warning(t('select_file_error'));
    //     return;
    // }
    isBeginTest.value = true;
    abortCtrl.value = new AbortController();
    //取消配置
    const cancelConfig = {
        signal: abortCtrl.value.signal,
    }
    const { data: clearRes } = await api.apiManager.clearInstanceChoose({
        apiId: props.apiId
    }, cancelConfig);

    //后台返回异常
    if (clearRes.Code != resCode.normal) {
        ElMessage.error(resData.Msg);
        isBeginTest.value = false;
        return;
    }
    //将总进度重置为0
    emits(emitNames.updateProgress, 0);
    //错误汇总
    const errorSummary = [];
    const totalCount = checkRows.length;
    for (let i = 0; i < totalCount; i++) {
        let row = checkRows[i];
        let formData=new FormData();
        if(row.UpFile)
        {
            formData.append("upFile",row.UpFile);
        }
        // if(isMinIO)
        // {
        //     const token=api.token.get();
        //     api.token.del();
        //     const res = await api.apiManager.uploadMinIO(row.Path,formData,cancelConfig);
        //     api.token.set(token);
        //     const questionMarkIndex=res.config.url.indexOf('?')
        //     const queryParams = new URLSearchParams(res.config.url.substr(questionMarkIndex));

        //     // 定义一个空对象
        //     const queryObject = {};

        //     // 遍历URLSearchParams，将每个查询参数添加到对象中
        //     for (const [key, value] of queryParams) {
        //         queryObject[key] = value;
        //     }
        //     //插入历史记录
        //     const hist={
        //         apiId:row.ApiId,
        //         instanceId:row.Id,
        //         name:row.Path,
        //         statusCode:res.statusText,
        //         general:JSON.stringify({
        //             'Request URL':res.config.url,
        //             'Request Method':res.config.method,
        //             'Status Code':res.status,
        //         }),
        //         ResponseHeader:JSON.stringify(res.headers),
        //         RequestHeader:JSON.stringify(res.config.headers),
        //         QueryParameters:JSON.stringify(queryObject),
        //         RequestPaylod:'upFile(binary)',
        //         ResponseBody:res.data
        //     }
        //     const {data:histRes,error:hisError}=await api.apiManager.createInstanceTestHist(hist,cancelConfig);
        //     if (hisError || histRes.Code != resCode.normal) {
        //         errorSummary.push({
        //             name: row.Name,
        //             errMsg: hisError ?? histRes.Msg,
        //         });
        //     }

        // }
        // else
        // {
            formData.append("apiId",row.ApiId);
            formData.append("instanceId",row.Id);
            cancelConfig.headers=multipartHeader;
            //测试
            const { data: testRes, error: testErr } = await api.apiManager.instanceTest(formData, cancelConfig)
            if (testErr || testRes.Code != resCode.normal) {
                errorSummary.push({
                    name: row.Name,
                    errMsg: testErr ?? testRes.Msg,
                });
            }
        // }
        
        const curIndex = i + 1;
        //触发成功事件
        emits(emitNames.updateProgress, (curIndex / totalCount * 100));
    }
    isBeginTest.value = false;
    if(chooseInstanceId.value)
    {
        testHistoryRef.value.getTestHistory(chooseInstanceId.value);
    }
    if (errorSummary.length > 0) {
        let errorSummaryMsg = '<ul style="padding-left:10px;">';
        errorSummary.forEach(mar => {
            errorSummaryMsg += '<li>' + mar.name + ',' + mar.errMsg + '</li>';
        })
        errorSummaryMsg + '</ul>';
        ElMessage.error({
            dangerouslyUseHTMLString: true,
            message: errorSummaryMsg
        })

        return;
    }
    ElMessage.success(t('test_success'));

}
//获取接口响应
const getApiResponse = () => {
    //不存在Id则不查询
    if (!props.apiId) {
        return;
    }
    api.apiManager.getApiReponse({
        apiId: props.apiId
    }).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        if(isJson(resData.Data))
        {
            responseInfo.value = JSON.parse(resData.Data);
        }
        
    })
}
//清空选择的实例Id
const clearChooseInstanceId=()=>{
    chooseInstanceId.value=undefined;
}

//清空历史
const clearHistData=()=>{
    testHistoryRef.value.clearHistData();
}


//重置是否加载
const resetIsLoaded=()=>{
    isLoaded.value=false;
}

/**
 * 定义暴露对象
 * 
 */

defineExpose({
    refreshData,
    isLoaded,
    resetIsLoaded,
    getApiResponse,
    clearHistData,
    clearChooseInstanceId
})

</script>
<style scoped type="scss">
.operateHeader {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-around;
}

.operateItem {
    display: flex;
    justify-content: space-around;
}

.floating-button {
    position: fixed;
    right: 50px;
    bottom: 100px;
    z-index: 988;
}

:deep(.vxe-header--column) {
    color: white;
    background-color: #3c4154 !important;
}
</style>