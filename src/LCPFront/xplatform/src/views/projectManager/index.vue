<template>
    <el-container>
        <el-header height="30px">

            <el-row class="search">
                <el-form inline>
                    <el-form-item :label="$t('keyword')">
                        <el-input v-model="projectInput.key" :placeholder="$t('enter_keyword')"></el-input>
                    </el-form-item>
                    <el-form-item :label="$t('add_mode')">
                        <el-select v-model="projectInput.addMode" :placeholder="$t('select_add_mode')" clearable>
                            <el-option :value="'0'" :label="$t('open_api_3.0_link')"></el-option>
                            <el-option :value="'1'" :label="$t('open_api_3.0_file')"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item>
                        <el-button @click="search">{{ $t('btn_query') }}</el-button>
                        <el-button @click="addProject">{{ $t('btn_add') }}</el-button>
                    </el-form-item>
                </el-form>
            </el-row>
        </el-header>
        <el-main>
            <vxe-grid v-bind="gridOptions">
                <template #addModeStr="{ row }">
                    {{ addModeStr(row.AddMode) }}
                </template>
                <template #operate="{ row }">
                    <div class="operateItem">
                        <div>
                            <el-icon @click="copyProject(row)" style="color: #409eff;cursor: pointer;">
                                <CopyDocument />
                            </el-icon>
                        </div>
                        <div>
                            <el-icon @click="updateProject(row)" style="cursor: pointer;">
                                <Edit />
                            </el-icon>
                        </div>
                        <div>
                            <el-icon @click="delProject(row)" style="color: red;cursor: pointer;">
                                <Delete />
                            </el-icon>
                        </div>
                    </div>
                </template>
            </vxe-grid>
        </el-main>
        <el-footer>
            <vxe-pager :layouts="['Sizes', 'PrevJump', 'PrevPage', 'Number', 'NextPage', 'NextJump', 'FullJump', 'Total']"
                v-model:current-page="projectInput.currentPage" v-model:page-size="projectInput.pageSize"
                :total="projectInput.total" @page-change="getProjects">
            </vxe-pager>
        </el-footer>
    </el-container>
    <vxe-modal v-model="isShowEditModel" @close="editModelClose" width="580px">
        <template #title>
            {{ editTitle }}
        </template>
        <template #default>
            <edit ref="editRef" :projectDetail="projectDetail" @saveSuccess="saveSuccess"></edit>
        </template>
    </vxe-modal>
    <vxe-modal v-model="isShowCopyModel" @close="copyModelClose" width="580px">
        <template #title>
            {{ t('create_project_copy') }}
        </template>
        <template #default>
            <copy ref="copyRef" @saveSuccess="copySuccess"></copy>
        </template>
    </vxe-modal>
</template>
<script setup>
import { reactive, inject, ref, computed,provide } from 'vue'
import { provideNames, resCode, apiAddMode } from '@/common'
import { ElMessage, ElMessageBox } from 'element-plus';
import { useI18n } from 'vue-i18n';
import edit from './edit'
import copy from './copy'
//获取翻译方法
const { t } = useI18n();

/**
 * 变量定义区域
 */
//注入api接口对象
const api = inject(provideNames.apiName);
//项目查询条件
const projectInput = reactive({
    key: null,
    addMode: undefined,
    currentPage: 1,
    pageSize: 10,
    total: 0
})
//是否显示编辑弹框
const isShowEditModel = ref(false);
//是否显示拷贝副本弹框
const isShowCopyModel=ref(false);
const editTitle = ref('');
//项目详情
const projectDetail = ref({
    Id: undefined,
    Name: undefined,
    Desc: undefined,
    ServerProxy: undefined,
    DataSourceName: undefined,
    DataSourceDesc: undefined,
    EndPoint: undefined,
    Bucket: undefined,
    addMode: 0,
});


//vxe-grid选项
const gridOptions = reactive({
    border: true,
    loading: false,
    columns: [
        { type: 'seq', width: 50 },
        { field: 'Name', title: t('project_name') },
        { field: 'Desc', title: t('project_desc') },
        { field: 'ServerProxy', title: t('server_proxy') },
        {
            title: t('add_mode'),
            slots: {
                default: 'addModeStr'
            }
        },
        { field: 'CreateUser', title: t('create_user') },
        { field: 'CreateTime', title: t('create_time') },
        {
            title: t('operation'),
            width: 100,
            slots: {
                default: 'operate'
            }
        },
    ],
    data: [],
    columnConfig: {
        resizable: true
    }
})

const editRef = ref();
const copyRef = ref();
//提供项目编号
provide(provideNames.projectInfo, projectDetail);


/**
 * 
 * 计算属性定义区域
 */
const addModeStr = computed(() => (val) => {
    if (val == apiAddMode.openApiLink) {
        return t('open_api_3.0_link');
    }
    if (val == apiAddMode.openApiFile) {
        return t('open_api_3.0_file');
    }
    if (val == apiAddMode.manualAdd) {
        return t('manual_add');
    }
})

/**
 * 定义方法区域
 */
//查询
const search = () => {
    projectInput.currentPage = 1;
    getProjects();
}
//获取项目集合
const getProjects = () => {
    gridOptions.loading = true;
    api.projectManager.getProjects(projectInput).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            gridOptions.loading = false;
            return;
        }
        gridOptions.data = resData.Data.Datas;
        projectInput.total = resData.Data.Total;
        gridOptions.loading = false;
    })
}

//新增项目方法
const addProject = () => {
    editTitle.value = t('add_project');
    isShowEditModel.value = true;
}
//创建项目副本
const copyProject=(row)=>{
    projectDetail.value.Id=row.Id;
    projectDetail.value.Name=row.Name;
    isShowCopyModel.value=true;
}
//编辑项目方法
const updateProject = (row) => {
    //获取项目详情
    api.projectManager.getProjectDetail(row.Id).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        isShowEditModel.value = true;
        editTitle.value = t('edit_project');
        projectDetail.value = resData.Data;

    });
}
//关闭编辑窗口
const editModelClose = () => {
    editRef.value.resetForm();
}
//关闭副本窗口
const copyModelClose=()=>{

    copyRef.value.resetForm();
}
//删除项目
const delProject = (row) => {
    //删除确认提示
    ElMessageBox.confirm(
        t('del_confirm'),
        t('warning'),
        {
            confirmButtonText: t('confirm'),
            cancelButtonText: t('cancel'),
            type: 'warning',
        }).then(() => {
            api.projectManager.delProject(row.Id).then(res => {
                const resData = res.data;
                //后台返回异常
                if (resData.Code != resCode.normal) {
                    ElMessage.error(resData.Msg);
                    return;
                }
                ElMessage.success(t('del_success'));
                getProjects();
            })
        })
        .catch(() => { })
}
//保存成功方法
const saveSuccess = () => {
    isShowEditModel.value = false;
    getProjects();
}
//创建副本成功方法
const copySuccess=()=>{
    isShowCopyModel.value=false;
    getProjects();
}
</script>
<style scoped>
.search {
    padding-top: 10px;
}

.operateItem {
    display: flex;
    justify-content: space-around;
}
</style>