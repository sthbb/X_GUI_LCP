<template>
    <el-container @click="hideCtxMenu">
        <el-aside width="315px">
            <div class="asideDiv">
                <div class="asideTopDiv">
                    <el-select v-model="apiDetail.ProjectId" class="projectSelect" @change="getApis" :disabled="isDisabled">
                        <el-option v-for="(item, index) in projectOptions" :key="index" :value="item.Value"
                            :label="item.Label"></el-option>
                    </el-select>
                    <el-input v-model="apiKey" :placeholder="$t('enter_keyword')" prefix-icon="Search" class="apiInput"
                        :disabled="isDisabled" @keyup.enter="getApis"></el-input>
                    <el-row class="mb-4 operate">
                        <el-checkbox @change="checkAll" v-model="isCheckAll" :disabled="isDisabled">{{ $t('choose_all')
                        }}</el-checkbox>
                        <div :class="batchTestClass" @click="beginBatchTest($event)">
                            <el-icon>
                                <Monitor />
                            </el-icon>
                            <div style="font-size:14px;padding: 0 3px;">
                                {{ $t('batch_test') }}
                            </div>
                        </div>
                        <el-button type="primary" :icon="Plus" size="small" @click="addApi" />
                        <el-button type="danger" :icon="Minus" size="small" @click="delApi" />
                        <el-button type="primary" :icon="Download" size="small" @click="downloadTest" />
                    </el-row>
                </div>
                <div class="asideBottomDiv">
                    <el-collapse>
                        <el-collapse-item v-for="(groupItem, gIndex) in aipGroupDatas" :name="gIndex">
                            <template #title>
                                <div class="apiTitle">
                                    <el-checkbox v-model="groupItem.IsChecked" @change="checkGroup($event, groupItem)"
                                        :disabled="isDisabled" @click.stop></el-checkbox>
                                    <div class="apiTags">{{ groupItem.Name }}</div>
                                    <div>
                                        <el-icon>
                                            <Edit @click.stop="editApiGroup(groupItem)" />
                                        </el-icon>
                                    </div>
                                </div>
                            </template>
                            <div style="padding-left:10px;">
                                <el-collapse>
                                    <el-collapse-item v-for="(item, index) in groupItem.ApiCollapses" :name="index">
                                        <template #title>
                                            <div class="apiTitle">
                                                <el-checkbox v-model="item.IsChecked"
                                                    @change="checkTag($event, item, groupItem)" :disabled="isDisabled"
                                                    @click.stop></el-checkbox>
                                                <div class="apiTags">{{ item.Tags }}</div>
                                            </div>
                                        </template>
                                        <ul>
                                            <li :class="liClassName(apiInfo, apiInfoIndex)"
                                                v-for="(apiInfo, apiInfoIndex) in item.Details">
                                                <el-row class="apiInfo" :key="apiInfoIndex" @click="getApiInfo(apiInfo)"
                                                    @click.right="showContentMenu($event, apiInfo, item, groupItem)">
                                                    <el-col :span="1">
                                                        <el-checkbox v-model="apiInfo.IsChecked" @click.stop
                                                            @change="checkApi($event, apiInfo, item, groupItem)"
                                                            :disabled="apiInfo.IsDisabled ? apiInfo.IsDisabled : isDisabled"></el-checkbox>
                                                    </el-col>
                                                    <el-col :span="18">
                                                        <elipsisShow :content="apiInfo.Path">
                                                        </elipsisShow>
                                                    </el-col>
                                                    <el-col :span="3">
                                                        <div class="eqpMethod">
                                                            <!-- {{ apiInfo.ReqMethod }} -->
                                                            <el-tooltip effect="dark"
                                                                :content="apiInfo.ReqMethod.toUpperCase()" placement="top">
                                                                <el-button circle
                                                                    :type="reqMethodType(apiInfo.ReqMethod.toUpperCase())">{{
                                                                        apiInfo.ReqMethod.substr(0, 1) }} </el-button>
                                                            </el-tooltip>
                                                        </div>
                                                    </el-col>
                                                    <el-col :span="1" v-show="isShowProgress && apiInfo.IsChecked"
                                                        style="padding-top:8px;">
                                                        <el-progress type="circle" :percentage="apiInfo.Progress"
                                                            :width="16" :show-text="false" :stroke-width="2" />
                                                    </el-col>
                                                    <el-col :span="1" v-show="!isDisabled && !isShowProgress"
                                                        style="padding-top:3px;">
                                                        <el-icon v-show="apiInfo.Status == testStatus.success"
                                                            color="#95d475">
                                                            <SuccessFilled />
                                                        </el-icon>
                                                        <el-icon v-show="apiInfo.Status == testStatus.warning"
                                                            color="#e6a23c">
                                                            <WarningFilled />
                                                        </el-icon>
                                                        <el-icon v-show="apiInfo.Status == testStatus.error"
                                                            color="#f56c6c">
                                                            <CircleCloseFilled />
                                                        </el-icon>
                                                    </el-col>
                                                </el-row>
                                            </li>
                                        </ul>

                                    </el-collapse-item>
                                </el-collapse>
                            </div>
                        </el-collapse-item>
                    </el-collapse>
                </div>
            </div>

        </el-aside>
        <el-main>
            <div class="progress" v-show="activeTabName == batchTestPaneName">
                <div style="width: 60px;float:left;font-size: 14px;line-height: 14px;">
                    {{ $t('total_progress') }}
                </div>
                <div style="width:200px;float:left;">
                    <el-progress :percentage="batchTestProgress"></el-progress>
                </div>

            </div>
            <div class="progress" v-show="activeTabName == detailPaneName">
                <div style="width: 60px;float:left;font-size: 14px;line-height: 14px;">
                    {{ $t('total_progress') }}
                </div>
                <div style="width:200px;float:left;">
                    <el-progress :percentage="detailTestProgress"></el-progress>
                </div>

            </div>

            <div class="mainDiv">
                <el-tabs v-model="activeTabName" class="tabs" @tab-change="tabChange">
                    <el-tab-pane :label="$t('common_settings')" :name="commonSettingPaneName">
                        <commonSettings ref="commonSettingsRef" :projectId="apiDetail.ProjectId"></commonSettings>
                    </el-tab-pane>
                    <el-tab-pane :label="$t('view_detail')" :name="detailPaneName">
                        <detail ref="detailRef" :apiId="apiDetail.Id" @updateProgress="updateDetailProgress" @updateInstanceCount="updateInstanceCount"></detail>
                    </el-tab-pane>
                    <el-tab-pane :label="$t('batch_test')" :name="batchTestPaneName">
                        <batchTest ref="batchTestRef" :chooseApis="chooseApis"
                            @testStatusChange="testStatusChange" @gotoDetail="gotoDetail">
                        </batchTest>
                    </el-tab-pane>

                </el-tabs>
            </div>

        </el-main>
    </el-container>
    <vxe-modal v-model="isShowEditGroupModel" @close="editGroupModelClose" width="580px">
        <template #title>
            {{ editGroupTitle }}
        </template>
        <template #default>
            <editGroup ref="editGroupRef" @saveSuccess="saveGroupSuccess"></editGroup>
        </template>
    </vxe-modal>
    <vxe-modal v-model="isShowEditModel" @close="editModelClose" width="580px">
        <template #title>
            {{ editTitle }}
        </template>
        <template #default>
            <edit ref="editRef" @saveSuccess="saveSuccess"></edit>
        </template>
    </vxe-modal>
    <el-menu v-if="isShowCtxMenu" :style="ctxMenuStyle" :collapse-transition="false">
        <el-menu-item index="1" @click="manualAddApi">
            <span>{{ t('manual_add') }}</span>
        </el-menu-item>
        <el-menu-item index="2" @click="editApi">
            <span>{{ t('edit_api') }}</span>
        </el-menu-item>

    </el-menu>
</template>
<script setup>
import { provideNames, testStatus, resCode, reqMethod, multipartHeader, isJson, chooseType, apiAddMode } from '@/common'
import { inject, reactive, ref, onMounted, nextTick, computed, provide,onActivated } from 'vue';
import { ElMessageBox } from 'element-plus';
import { useI18n } from 'vue-i18n';
import editGroup from './editApiGroup'
import edit from './editApi'
import commonSettings from './commonSettings'
import batchTest from './batchTest'
import detail from './detail/index'
import {
    Edit,
    Plus,
    Minus,
    Download
} from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus';
import elipsisShow from '@/components/ellipsisShow'
import Axios from "axios";
import localData from '@/utils/localData'

//导入api对象
const api = inject(provideNames.apiName);
//获取翻译方法
const { t } = useI18n();


//定义变量
//项目下拉列表选项值
const projectOptions = ref([]);
//apis搜索关键字
const apiKey = ref(undefined);
//是否显示接口组编辑框
const isShowEditGroupModel = ref(false);
//接口组标题
const editGroupTitle = ref('');
//接口组编辑ref对象
const editGroupRef = ref();
//显示编辑弹框
const isShowEditModel = ref(false);
const isCheckAll = ref(false);
const editTitle = ref('');
//获取接口编辑ref对象
const editRef = ref();
//获取用用设置ref对象
const commonSettingsRef = ref();
//获取详情ref对象
const detailRef = ref();
//获取批量测试ref对象
const batchTestRef = ref();
//是否禁用
const isDisabled = ref(false);
//批量测试进度
const batchTestProgress = ref(0);
//详情测试进度
const detailTestProgress = ref(0);
//批量测试样式类
const batchTestClass = ref("batchTest");
//通用设置标签名称
const commonSettingPaneName = ref("commonSetting");
//详情标签名称
const detailPaneName = ref('detail');
//批量测试标签名称
const batchTestPaneName = ref('batchTest');
//激活的tab名称
const activeTabName = ref(commonSettingPaneName.value);
//选择的总实例数
const totalInstanceCount = ref(0);
//已执行的实例数
const execInstanceCount = ref(0);
//是否显示进度条
const isShowProgress = ref(false);
//取消请求controller
const abortCtrl = ref(undefined);

//选择的接口
const chooseApi = ref(undefined);

//是否显示右击菜单
const isShowCtxMenu = ref(false);

//右击菜单样式
const ctxMenuStyle = reactive({
    position: 'fixed',
    top: undefined,
    left: undefined,
    zIndex: 1000,
})

//接口组
const apiGroup = ref({
    ProjectId: undefined,
    Id: undefined,
    Name: undefined,
    ServerProxy: undefined,
    AppKey: undefined,
    AppSecret: undefined,
    OpenApiLink: undefined,
    File: undefined,
    AddMode: undefined,
});


//接口详情
const apiDetail = ref({
    ProjectId: undefined,
    ApiGroupId: undefined,
    Id: undefined,
    Tags: undefined,
    ReqMethod: undefined,
    Path: undefined,
    QueryParams: undefined,
    ContentType: undefined,
    Body: undefined,
    Response: undefined,
    AddMode: undefined,
});

const addMode = ref(0);

//左侧接口数据
const aipGroupDatas = ref([]);

//选中的接口
const chooseApis = reactive([]);
//选中的组
const chooseGroup = ref('');

//选中的Tags
const chooseTags = ref('');


//提供模式
provide(provideNames.apiAddMode, ref(addMode));

//提供接口组信息
provide(provideNames.apiGroupInfo, apiGroup);

//提供接口信息
provide(provideNames.apiDetailInfo, apiDetail);

/**
 * 生命周期方法
 */
onMounted(() => {
    getProjectOptions();
});

onActivated(()=>{

    //获取本地存储中的项目名称
    let projectName=localData.projectName.get();
    if(projectName&&projectOptions.value.length>0&&!projectOptions.value.some(w=>w.Label===projectName))
    {
        //根据项目名称获取项目并添加到下拉列表
        api.projectManager.getProjectByName(projectName).then(res=>{
            const resData = res.data;
            //后台返回异常
            if (resData.Code != resCode.normal) {
                ElMessage.error(resData.Msg);
                return;
            }
            projectOptions.value.unshift({
                Value:resData.Data.Id,
                Label:projectName
            });
        });
    }
})

/**
 * 计算属性
 */
//获取li对应的样式
const liClassName = computed(() => (item, index) => {
    if (item.IsActive) {
        return 'pathLiActive';
    }
    return 'pathLi'
})
//获取请求类型对应的按钮type
const reqMethodType = computed(() => (item) => {
    if (item == reqMethod.get) {
        return 'success';
    }
    if (item == reqMethod.post) {
        return 'warning';
    }
    if (item == reqMethod.put) {
        return 'primary';
    }
    if (item == reqMethod.delete) {
        return 'danger';
    }
})



/**
 * 定义方法区域
 */
//获取项目下拉列表数据
const getProjectOptions = () => {
    api.projectManager.getProjectOptions().then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        projectOptions.value = resData.Data;
    });
}
//新增api
const addApi = async () => {
    //判断是否选中项目
    if (!apiDetail.value.ProjectId) {
        ElMessage.warning(t('please_choose_project'));
        return;
    }
    //获取项目对应的模式
    const { data: addModeRes } = await api.projectManager.getProjectInfo(apiDetail.value.ProjectId);
    //后台返回异常
    if (addModeRes.Code != resCode.normal) {
        ElMessage.error(addModeRes.Msg);
        return;
    }
    isShowEditGroupModel.value = true;
    editGroupTitle.value = t('add_api_group');
    nextTick(() => {
        editGroupRef.value.resetForm();
        apiGroup.value.ProjectId = apiDetail.value.ProjectId;
        apiGroup.value.AddMode = addModeRes.Data.AddMode;
        apiGroup.value.ServerProxy = addModeRes.Data.ServerProxy;
        apiGroup.value.AppKey = addModeRes.Data.AppKey;
        apiGroup.value.AppSecret = addModeRes.Data.AppSecret;
    })
}

//获取接口折叠数据
const getApis = () => {
    api.apiManager.getApiGroups({
        projectId: apiDetail.value.ProjectId,
        key: apiKey.value,
    }).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        aipGroupDatas.value = resData.Data;
        //清空选择的API数据
        chooseApis.splice(0);
        //循环新增选择的API数据
        aipGroupDatas.value.forEach(g => {
            g.ApiCollapses.forEach(tag => {
                tag.Details.forEach(d => {
                    if (d.IsChecked == true) {
                        d.GroupName = g.Name;
                        chooseApis.push(d);
                    }
                })
            })

        });
        chooseApis.sort(compareChooseApi('Path')).sort(compareChooseApi('ReqMethod'));
        apiDetail.value.Id = undefined;
        resetData();
        checkAllSet();
        commonSettingsRef.value.getApiGroupDatas();
    });
}
//编辑接口
const editApi = () => {
    //获取项目详情
    api.apiManager.getApiDetail(chooseApi.value.Id).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        isShowEditModel.value = true;
        editTitle.value = t('edit_api');
        apiDetail.value = resData.Data;
        apiDetail.value.Name = chooseGroup.value.Name;
        if (isJson(apiDetail.value.Body)) {
            apiDetail.value.Body = JSON.stringify(JSON.parse(apiDetail.value.Body), null, 2)
        }
        if (isJson(apiDetail.value.Response)) {
            apiDetail.value.Response = JSON.stringify(JSON.parse(apiDetail.value.Response), null, 2)
        }
        isShowCtxMenu.value = false;
        nextTick(() => {
            editRef.value.reqMethodChange();
            editRef.value.setFormData();
        })
    });
}
//设置激活样式
const setActive = (item) => {
    aipGroupDatas.value.forEach(g => {
        g.ApiCollapses.forEach(a => {
            a.Details.forEach(t => {
                t.IsActive = false;
            })
        })
    })

    item.IsActive = true;
}
//选中接口并设置样式，重置对应的实例信息
const getApiInfo = (apiInfo) => {
    //设置选中样式
    setActive(apiInfo);
    apiDetail.value.Id = apiInfo.Id;
    addMode.value = apiInfo.AddMode;
    isShowCtxMenu.value = false;
    //不是批量测试时并且不是详情标签时跳转到详情标签
    if (!isDisabled.value && activeTabName.value != detailPaneName.value) {
        activeTabName.value = detailPaneName.value;
        return;
    }
    resetData();
}
//删除接口
const delApi = () => {
    //查询选中的接口组编号
    const chooseApiGroupIds = aipGroupDatas.value.filter(w => w.IsChecked).map(m => m.Id);
    //查询不在接口组里面的接口
    const realChooseApis = chooseApis.filter(w => chooseApiGroupIds.indexOf(w.ApiGroupId) === -1);
    //将接口组到选中的接口里面
    chooseApiGroupIds.forEach(c => {
        realChooseApis.push({
            Id: c,
            ChooseType: chooseType.group
        })
    });

    //判断是否有选择
    if (realChooseApis.length == 0) {
        ElMessage.warning(t('please_choose_api'));
        return;
    }
    //删除确认提示
    ElMessageBox.confirm(
        t('del_choose_confirm'),
        t('warning'),
        {
            confirmButtonText: t('confirm'),
            cancelButtonText: t('cancel'),
            type: 'warning',
        }).then(() => {
            //删除接口
            api.apiManager.delApiGroup({
                data: realChooseApis
            }).then(res => {
                const resData = res.data;
                //后台返回异常
                if (resData.Code != resCode.normal) {
                    ElMessage.error(resData.Msg);
                    getApis();
                    return;
                }
                ElMessage.success(t('del_success'));
                isCheckAll.value = false;
                getApis();
                detailRef.value.refreshData();

            });
        })
        .catch(() => { })
}
//全选
const checkAll = (val) => {
    chooseApis.splice(0, chooseApis.length);
    aipGroupDatas.value.forEach(g => {
        g.IsChecked = val;
        g.ApiCollapses.forEach(d => {
            d.IsChecked = val;
            d.Details.forEach(de => {
                if (!de.IsDisabled) {
                    de.IsChecked = val;
                    if (val === true) {
                        de.GroupName = g.Name;
                        chooseApis.push(de)
                    }
                }
            })
        })
    });
    chooseApis.sort(compareChooseApi('Path')).sort(compareChooseApi('ReqMethod'));
}
//分组选择
const checkGroup = (val, group) => {
    group.ApiCollapses.forEach(t => {
        t.IsChecked = val;
        checkTag(val, t, group);
    });
    checkAllSet();
}

//Tags复选框改变
const checkTag = (val, tagData, group) => {
    tagData.Details.forEach(d => {
        const dataIndex = chooseApis.findIndex(w => w.Id == d.Id);
        d.IsChecked = val;
        if (val === true) {
            if (dataIndex === -1) {
                d.GroupName = group.Name;
                //循环新增
                chooseApis.push(d)
            }
        }
        else {
            //取消删除
            if (dataIndex > -1) {
                chooseApis.splice(dataIndex, 1);
            }
        }
    });
    chooseApis.sort(compareChooseApi('Path')).sort(compareChooseApi('ReqMethod'));
    checkGroupSet(group);
    checkAllSet();
}
//接口复选框改变
const checkApi = (val, apiData, tagData, group) => {
    if (val === true) {
        apiData.GroupName = group.Name;
        //选中新增
        chooseApis.push(apiData);
    }
    else {
        //取消删除
        const dataIndex = chooseApis.findIndex(w => w.Id == apiData.Id);
        if (dataIndex > -1) {
            chooseApis.splice(dataIndex, 1);
        }
    }

    //获取详情数量
    const detailsCount = tagData.Details.length;
    //查询详情选择数量
    const detailsChooseCount = tagData.Details.filter(w => w.IsChecked).length;
    //如果选择的数量和分组记录数一样则选中否则不选中
    if (detailsCount == detailsChooseCount) {
        tagData.IsChecked = true;
    }
    else {
        tagData.IsChecked = false;
    }
    chooseApis.sort(compareChooseApi('Path')).sort(compareChooseApi('ReqMethod'));
    checkGroupSet(group);
    checkAllSet();
}
//组判断方法
const checkGroupSet = (group) => {
    //判断所有的标签是否都选中
    const tagCount = group.ApiCollapses.length;
    const tagChooseCount = group.ApiCollapses.filter(w => w.IsChecked).length;
    if (tagCount == tagChooseCount) {
        group.IsChecked = true;
    }
    else {
        group.IsChecked = false;
    }
}
//全选判断方法
const checkAllSet = () => {
    //判断全选是否要选中
    const groupCount = aipGroupDatas.value.length;
    //查询选中的分组
    const groupChooseCount = aipGroupDatas.value.filter(w => w.IsChecked).length;
    if (groupCount == groupChooseCount) {
        isCheckAll.value = true;
    }
    else {
        isCheckAll.value = false;
    }
}
//关闭编辑组窗口
const editGroupModelClose = () => {
    editGroupRef.value.resetForm();
}
//关闭编辑窗口
const editModelClose = () => {
    editRef.value.resetForm();
}
//保存接口组成功方法
const saveGroupSuccess = () => {
    isShowEditGroupModel.value = false;
    getApis();
}
//保存成功方法
const saveSuccess = () => {
    isShowEditModel.value = false;
    getApis();
}
//测试状态更事件
const testStatusChange = (flag) => {
    isDisabled.value = flag;
    if (isDisabled.value) {
        batchTestClass.value = "batchTestDisabled";
    }
    else {
        batchTestClass.value = "batchTest";
        abortCtrl.value.abort();
        //延时2秒隐藏进度条
        setTimeout(() => {
            isShowProgress.value = false;
        }, 2000);
    }

}
//开始批量测试
const beginBatchTest = async (el) => {
    //判断样式为禁用则直接return
    if (batchTestClass.value === 'batchTestDisabled') {
        return;
    }
    //判断是否有选中的记录
    if (chooseApis.length == 0) {
        ElMessage.warning(t('please_choose_api'));
        return;
    }
    abortCtrl.value = new AbortController();
    //取消配置
    const cancelConfig = {
        signal: abortCtrl.value.signal
    }
    if (activeTabName.value != batchTestPaneName.value) {
        activeTabName.value = batchTestPaneName.value;
    }
    batchTestRef.value.changeTestStatus();
    resetProgress();
    isShowProgress.value = true;
    //清空api选择
    const { data: clearRes } = await api.apiManager.clearApiChoose({
        projectId: apiDetail.value.ProjectId
    }, cancelConfig);
    //后台返回异常
    if (clearRes.Code != resCode.normal) {
        ElMessage.error(clearRes.Msg);
        batchTestRef.value.changeTestStatus();
        return;
    }

    //获取接口对应的实例
    const { data: instanceRes } = await api.apiManager.getInstanceInfos(chooseApis.map(m => m.Id), cancelConfig);
    //后台返回异常
    if (instanceRes.Code != resCode.normal) {
        ElMessage.error(instanceRes.Msg);
        batchTestRef.value.changeTestStatus();
        return;
    }
    //实例数据
    const instanceInfos = instanceRes.Data;

    //错误汇总
    const errorSummary = [];

    //执行数量重置
    execInstanceCount.value = 0;
    //重置成功和失败数量
    chooseApis.forEach(a=>{
        a.SuccessCount=0;
        a.FailCount=0;
    });
    totalInstanceCount.value = instanceInfos.length;
    for (let i = 0; i < chooseApis.length; i++) {
        const apiInfo = chooseApis[i];
        const apiId = apiInfo.Id;
        //查找接口对应的实例
        let apiInstanceInfos = instanceInfos.filter(w => w.ApiId == apiId);
        if (apiInstanceInfos && apiInstanceInfos.length > 0) {
            //接口状态默认成功
            let apiStatus = testStatus.success;
            //接口对应实例数量
            const apiInstanceInfoCount = apiInstanceInfos.length;
            //实例成功数量
            let instanceSuccessCount=0;
            //实例失败数量
            let instanceFailCount=0;
            for (let j = 0; j < apiInstanceInfoCount; j++) {
                const instanceInfo = apiInstanceInfos[j];
                let formData = new FormData();
                formData.append("apiId", apiId);
                formData.append("instanceId", instanceInfo.Id);
                cancelConfig.headers = multipartHeader;
                const { data: testRes, error: testErr } = await api.apiManager.instanceTest(formData, cancelConfig);
                if (testErr) {
                    instanceFailCount++;
                    apiStatus = testStatus.error;
                    errorSummary.push({
                        groupName:apiInfo.GroupName,
                        name: instanceInfo.Name,
                        errMsg: testErr,
                    });
                }
                else if (testRes.Code != resCode.normal) {
                    instanceFailCount++;
                    if (testRes.Code == resCode.warning) {
                        apiStatus = testStatus.warning;
                    }
                    else {
                        apiStatus = testStatus.error;
                    }
                    errorSummary.push({
                        groupName:apiInfo.GroupName,
                        name: instanceInfo.Name,
                        errMsg: testRes.Msg,
                    });
                }
                else {
                    //请求返回不是200也算警告
                    if (testRes.Data != 200) {
                        instanceFailCount++;
                        apiStatus = testStatus.warning;
                    }
                    else
                    {
                        instanceSuccessCount++;
                    }
                }
                apiInfo.Progress = Math.round((j + 1) / apiInstanceInfoCount * 100);
                apiInfo.SuccessCount=instanceSuccessCount;
                apiInfo.FailCount=instanceFailCount;
                apiInfo.Status=apiStatus;
                execInstanceCount.value++;
                batchTestProgress.value = Math.round(execInstanceCount.value / totalInstanceCount.value * 100);
                //接口对应的实例请求完
                if (j == apiInstanceInfoCount - 1) {
                    await createApiHist(cancelConfig, apiId, apiStatus,apiInstanceInfoCount,instanceSuccessCount,instanceFailCount);
                }
            }
        }
        else {
            //无测试实例则状态为警告
            apiInfo.Status=testStatus.warning;
            await createApiHist(cancelConfig, apiId, testStatus.warning,0,0);
        }
    }
    batchTestRef.value.changeTestStatus();
    //延时2秒隐藏进度条
    setTimeout(() => {
        //重新获取最新列表
        // getApis();
        isShowProgress.value = false;
    }, 2000);
    if (errorSummary.length > 0) {
        let errorSummaryMsg = '<ul style="padding-left:10px;">';
        errorSummary.forEach(mar => {
            errorSummaryMsg += '<li>' +mar.groupName+'|'+ mar.name + ',' + mar.errMsg + '</li>';
        })
        errorSummaryMsg + '</ul>';
        ElMessage.error({
            dangerouslyUseHTMLString: true,
            message: errorSummaryMsg
        })

        return;
    }
    ElMessage.success(t('batch_test_finish'));
}
//创建api历史
const createApiHist = async (cancelConfig, apiId, apiStatus,instanceCount,successCount,failCount) => {
    cancelConfig.headers = undefined;
    const addHistName = t('add_api_hist');
    //创建接口历史
    const { data: apiChooseHistRes, error: apiChooseHisErr } = await api.apiManager.createApiChooseHist({
        projectId: apiDetail.value.ProjectId,
        apiId,
        testStatus: apiStatus,
        instanceCount,
        successCount,
        failCount
    }, cancelConfig);
    if (apiChooseHisErr) {
        errorSummary.push({
            name: addHistName,
            errMsg: apiChooseHisErr,
        });
    }
    else if (apiChooseHistRes.Code != resCode.normal) {
        errorSummary.push({
            name: addHistName,
            errMsg: apiChooseHistRes.Msg,
        });
    }
}
//tab改变事件
const tabChange = () => {
    const detailRefValue = detailRef.value;
    //跳转到详情并没有加载过数据则调用加载方法
    if (activeTabName.value == detailPaneName.value && detailRefValue.isLoaded == false) {
        detailRefValue.refreshData();
        detailRefValue.getApiResponse();
        detailRefValue.clearHistData();
    }
}
//更新详情总进度
const updateDetailProgress = (val) => {
    detailTestProgress.value = val;
}
//重置数据
const resetData = () => {
    nextTick(() => {
        //如果激活的tab为detail则直接调用测试实例刷新
        if (activeTabName.value === detailPaneName.value) {
            detailRef.value.clearChooseInstanceId();
            detailRef.value.refreshData();
            detailRef.value.getApiResponse();
            detailRef.value.clearHistData();
            return;
        }
        detailRef.value.resetIsLoaded();
    })
}
//重置进度条
const resetProgress = () => {
    batchTestProgress.value = 0;
    chooseApis.forEach(api => {
        api.Progress = 0;
    });
}

//
const downloadTest = async () => {
    const response = await Axios.get('Project/download?fileName=2.png', {
        responseType: 'arraybuffer'
    });
    const blob = new Blob([response.data], {
        type: 'application/octet-stream' // 设置文件类型为二进制流
    });

    const downloadUrl = window.URL.createObjectURL(blob);

    const link = document.createElement('a');
    link.href = downloadUrl;
    link.download = '2.png'; // 设置文件名

    link.click();

    URL.revokeObjectURL(downloadUrl); // 释放URL对象
}

//修改接口组
const editApiGroup = (group) => {
    //获取接口组详情
    api.apiManager.getApiGroupDetail(group.Id).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(res.Msg);
            return;
        }
        //显示编辑弹框
        isShowEditGroupModel.value = true;
        editGroupTitle.value = t('update_api_group');
        nextTick(() => {
            editGroupRef.value.resetForm();
            apiGroup.value.Id = resData.Data.Id;
            apiGroup.value.ProjectId = resData.Data.ProjectId;
            apiGroup.value.Name = resData.Data.Name;
            apiGroup.value.ServerProxy = resData.Data.ServerProxy;
            apiGroup.value.AppKey = resData.Data.AppKey;
            apiGroup.value.AppSecret = resData.Data.AppSecret;
            apiGroup.value.OpenApiLink = resData.Data.OpenApiLink;
            apiGroup.value.AddMode = resData.Data.AddMode;
        })
    })
}
//显示右击菜单
const showContentMenu = (obj, apiData, tagData, groupData) => {
    //阻止右击原始菜单显示
    obj.preventDefault();
    chooseApi.value = apiData;
    chooseGroup.value = groupData;
    chooseTags.value = tagData;
    ctxMenuStyle.top = obj.clientY + 'px';
    ctxMenuStyle.left = obj.clientX + 'px';
    setActive(apiData);
    isShowCtxMenu.value = true;
}
//手动新增接口
const manualAddApi = () => {
    isShowEditModel.value = true;
    editTitle.value = t('manual_add_api');
    apiDetail.value.ApiGroupId = chooseGroup.value.Id;
    apiDetail.value.Name = chooseGroup.value.Name;
    apiDetail.value.Tags = chooseTags.value.Tags;
    apiDetail.value.AddMode = apiAddMode.manualAdd;
    isShowCtxMenu.value = false;
}
//隐藏菜单
const hideCtxMenu = () => {
    isShowCtxMenu.value = false
}
//跳转到详情
const gotoDetail = (apiId) => {
    let transferApiInfo = getApiInfoByApiId(apiId);
    getApiInfo(transferApiInfo);
}

//根据接口编号获取接口信息
const getApiInfoByApiId = (apiId) => {
    let transferApiInfo = undefined;
    //查找接口信息
    for (let i = 0; i < aipGroupDatas.value.length; i++) {
        let g = aipGroupDatas.value[i];
        for (let k = 0; k < g.ApiCollapses.length; k++) {
            let a = g.ApiCollapses[k];
            transferApiInfo = a.Details.find(w => w.Id == apiId);
            if (transferApiInfo) {
                return transferApiInfo;
            }
        }
    }
    return transferApiInfo;
}

//比较选择的接口
const compareChooseApi = (propertyName) => {
    return function (a, b) {
        var aValue=a[propertyName];
        var bValue=b[propertyName];
        if (aValue > bValue) {
            return 1;
        }
        else if (aValue < bValue) {
            return -1;
        }
        else {
            return 0;
        }
    }
}
//更新接口实例数量
const updateInstanceCount=(apiId,num)=>{
    //查找对应的api
    const updApi=chooseApis.find(w=>w.Id==apiId);
    if(updApi)
    {
        updApi.InstanceCount+=num;
    }
}


/**
 * 暴露对象
 */
defineExpose({
    batchTestProgress,
    detailTestProgress
})
</script>
<style scoped type="scss">
.projectSelect {
    padding-top: 5px;
    width: 100%;
}

.apiInput {
    padding-top: 5px;
}

.asideDiv {
    display: flex;
    flex-direction: column;
    padding: 0 5px;
    width: 100%;
    height: 100%;
}

.asideTopDiv {
    flex-basis: auto;
}

.asideBottomDiv {
    flex: 1;
    overflow-y: auto;
}

.apiTitle {
    display: flex;
    align-items: center;
}

.apiTags {
    font-weight: bolder;
    padding-left: 10px;
}

.apiPath {
    padding-left: 10px;
}

.apiInfo {
    display: flex;
    align-items: center;
    padding-left: 10px;
    cursor: pointer;
}

.pathLi:hover {
    background-color: #f5f7fa;
}

.pathLiActive {
    background-color: #f5f7fa;
}

.eqpMethod {
    font-size: 8px;
    font-weight: lighter;
    -webkit-transform: scale(0.6);
}

.mainDiv {
    border-left: 1px solid #e4e7ed;
    height: 100%;
    width: 100%;
}

.tabs {
    padding-left: 5px;
}

.operate {
    align-items: center;
}

.el-tabs {
    height: 100%;
    display: flex;
    flex-direction: column;
}

.el-tab-pane {
    height: 100%;
}

:deep(.el-tabs__content) {
    flex: 1
}

.progress {
    position: absolute;
    right: 20px;
    top: 45px;

    &:deep(.el-progress__text) {
        font-size: 14px !important;
    }
}

.batchTest {
    display: flex;
    justify-content: center;
    margin-left: 2px;
    cursor: pointer;
}

.batchTestDisabled {
    display: flex;
    justify-content: center;
    margin-left: 2px;
    opacity: 0.6;
    cursor: not-allowed;
}

.el-menu-item {
    height: 30px !important;
}

.el-menu-item:hover {
    background-color: #efefef !important;
}
</style>