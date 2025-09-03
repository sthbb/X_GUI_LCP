<template>
    <el-form ref="apiTestInstanceFormRef" :model="apiTestInstanceForm" :rules="apiRules" label-width="120px"
        :size="formSize" status-icon>
        <el-form-item :label="$t('api_path')">
            <el-input v-model="apiTestInstanceForm.Path"
                :placeholder="formatMessage($t('input_place_holder'), $t('api_path'))" :disabled="true">
                <template #prepend>
                    <el-select v-model="apiTestInstanceForm.ReqMethod" style="width: 115px"
                        :placeholder="$t('choose_place_holder')" :disabled="true">
                        <el-option value="GET" label="GET"></el-option>
                        <el-option value="POST" label="POST"></el-option>
                        <el-option value="PUT" label="PUT"></el-option>
                        <el-option value="DELETE" label="DELETE"></el-option>
                    </el-select>
                </template>
            </el-input>
        </el-form-item>
        <el-form-item :label="$t('instance_name')" prop="Name">
            <el-input v-model="apiTestInstanceForm.Name"
                :placeholder="formatMessage($t('input_place_holder'), $t('instance_name'))"></el-input>
        </el-form-item>
        <el-form-item :label="$t('params')" prop="QueryParams" v-if="isShowQuery">
            <el-input ref="queryParamsRef" v-model="apiTestInstanceForm.QueryParams"
                :placeholder="formatMessage($t('input_place_holder'), $t('params'))"></el-input>
        </el-form-item>
        <el-form-item label="Content-Type" v-if="isShowContentType">
            <el-select v-model="apiTestInstanceForm.ContentType" :placeholder="$t('choose_place_holder')" :disabled="true">
                <el-option v-for="item in contentTypeDatas" :key="item.value" :value="item.value" :label="item.label" />
            </el-select>
        </el-form-item>
        <el-form-item :label="$t('req_body')" prop="Body" :placeholder="$t('alert_require_02')" v-if="isShowBody">
            <codemirror v-model="apiTestInstanceForm.Body" :extensions="extensions" :indent-with-tab="true"
                :style="{ height: '300px', width: '100%' }" :tab-size="2"></codemirror>
        </el-form-item>
        <!-- <el-form-item v-if="isShowFile" :label="$t('file')" prop="TestFile">
            <el-upload drag action="#" :auto-upload="false"  accept=".jpg,.png,.zip" :on-change="handleFileChange" :before-remove="removeFile" :file-list="apiTestInstanceForm.FileList">
                <el-icon class="el-icon--upload"><upload-filled /></el-icon>
                <div class="el-upload__text">
                    Drop file here or <em>click to upload</em>
                </div>
                <template #tip>
                    <div class="el-upload__tip">
                        jpg/png/zip files with a size less than 2MB111
                    </div>
                </template>
            </el-upload>

        </el-form-item> -->
        <div v-if="isShowFile" style="margin-bottom: 20px;">
            <!-- <el-form-item :label="t('表单参数')"> -->
            <vxe-grid ref="paramGridRef" v-bind="gridOptions">
                <template #param_name_edit="{ row }">
                    <vxe-input v-model="row.ParamName"></vxe-input>
                </template>
                <template #param_type_default="{ row }">
                    <span>{{ formatParamType(row.ParamType) }}</span>
                </template>
                <template #param_type_edit="{ row }">
                    <vxe-select v-model="row.ParamType" transfer>
                        <vxe-option v-for="item in paramTypeDatas" :key="item.value" :value="item.value"
                            :label="item.label"></vxe-option>
                    </vxe-select>
                </template>
                <template #param_value_default="{ row }">
                    <span v-if="row.ParamType == formDataParamType.Text">{{ row.ParamValue }}</span>
                    <span v-else>
                        {{ row.FileName }}
                    </span>
                </template>
                <template #param_value_edit="{ row }">
                    <vxe-input v-if="row.ParamType == formDataParamType.Text" v-model="row.ParamValue"></vxe-input>
                    <input v-else type="file" @change="fileChange($event, row)">
                </template>
                <template #operate_header>
                    <div class="operateHeader">
                        <div>{{ $t('operation') }}</div>
                        <div style="cursor: pointer;" @click="addParam"><el-icon>
                                <Plus />
                            </el-icon></div>
                    </div>
                </template>
                <template #operate="{ row }">
                    <div class="operateItem">
                        <div v-if="hasActiveEditRow(row)">
                            <el-icon @click="clearRowEvent" style="cursor: pointer;">
                                <Close />
                            </el-icon>
                        </div>
                        <div v-if="hasActiveEditRow(row)">
                            <el-icon @click="saveRow(row)" style="cursor: pointer;">
                                <Document />
                            </el-icon>
                        </div>
                        <div v-else>
                            <el-icon @click="editRowEvent(row)" style="cursor: pointer;">
                                <Edit />
                            </el-icon>
                        </div>
                        <div>
                            <el-icon @click="delParam(row)" style="color: red;cursor: pointer;">
                                <Delete />
                            </el-icon>
                        </div>
                    </div>
                </template>
            </vxe-grid>
            <!-- </el-form-item> -->
        </div>
        <div v-show="isShowMinioFile" style="margin-bottom: 20px;">
                <!-- <el-form-item :label="t('表单参数')"> -->
                <vxe-grid ref="paramMinioGridRef" v-bind="gridMinioOptions">
                    <template #param_type_default="{ row }">
                        <span>{{ formatParamType(row.ParamType) }}</span>
                    </template>
                    <template #param_value_default="{ row }">
                        <span v-if="row.ParamType == formDataParamType.Text">{{ row.ParamValue }}</span>
                        <span v-else>
                            {{ row.FileName }}
                        </span>
                    </template>
                    <template #param_value_edit="{ row }">
                        <vxe-input v-if="row.ParamType == formDataParamType.Text" v-model="row.ParamValue"
                            @change="objectChange"></vxe-input>
                        <input v-else type="file" @change="fileChange($event, row)">
                    </template>
                    <template #operate="{ row }">
                        <div class="operateItem">
                            <div v-if="hasMinioActiveEditRow(row)">
                                <el-icon @click="clearMinioRowEvent" style="cursor: pointer;">
                                    <Close />
                                </el-icon>
                            </div>
                            <div v-if="hasMinioActiveEditRow(row)">
                                <el-icon @click="saveMinioRow(row)" style="cursor: pointer;">
                                    <Document />
                                </el-icon>
                            </div>
                            <div v-else>
                                <el-icon @click="editMinioRowEvent(row)" style="cursor: pointer;">
                                    <Edit />
                                </el-icon>
                            </div>
                        </div>
                    </template>
                </vxe-grid>
                <!-- </el-form-item> -->
            </div>
        <el-form-item>
            <el-button type="primary" @click="submitForm(apiTestInstanceFormRef)">
                {{ $t('save') }}
            </el-button>
            <el-button @click="resetForm(apiTestInstanceFormRef)">{{ $t('reset') }}</el-button>
        </el-form-item>
    </el-form>
</template>
<script setup>
import { reactive, ref, watch, onMounted, computed, toRef } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '@/apis';
import { emitNames, resCode, formatMessage, reqMethod, reqContentType, multipartHeader, formDataParamType } from '@/common'
import { ElMessage, ElMessageBox } from 'element-plus';
import { Codemirror } from 'vue-codemirror'
import { json } from '@codemirror/lang-json'
import { isJson } from '../../../common';

//获取翻译方法
const { t } = useI18n();
const queryParamsRef = ref();
const paramGridRef = ref();
const paramMinioGridRef = ref();

/**
 * 属性定义区域
 */
//接口详情
const props = defineProps({
    apiTestInstanceDetail: {
        type: Object,
    }
})

/**
 * 计算属性定义区域
 */
const formatParamType = computed(() => (paramType) => {
    const paramTypeData = paramTypeDatas.find(w => w.value === paramType);
    if (paramTypeData) {
        return paramTypeData.label;
    }
    return '';
})

/**
 * 生命周期方法
 */
onMounted(() => {
    if (props.apiTestInstanceDetail) {
        setFormValue(props.apiTestInstanceDetail)
    }
})

/**
 * 表单自定义验证方法事件
 */
//验证文件
const validateFile = (rule, value, callback) => {
    if (!apiTestInstanceForm.TestFile && apiTestInstanceForm.FileList.length == 0) {
        callback(new Error(formatMessage(t('input_required'), t('file'))));
    } else {
        callback();
    }
}
//验证body
const validateBody = (rule, value, callback) => {
    if (!isJson(value)) {
        callback(new Error(formatMessage(t('non_json_format'), t('req_body'))));
    } else {
        callback();
    }
}

/**
* 变量定义区域
*/
//接口测试实例对象
const apiTestInstanceForm = reactive({
    Id: undefined,
    Name: undefined,
    Path: undefined,
    ReqMethod: undefined,
    QueryParams: undefined,
    ContentType: undefined,
    Body: undefined,
    TestFile: undefined,
    FileParamName: undefined,
    FileList: [],
    FormData: undefined,
})
//获取form表单的ref对象
const apiTestInstanceFormRef = ref()
//表单大小
const formSize = ref('default')

//测试实例表单验证规则
const apiRules = reactive({
    Name: [
        { required: true, message: formatMessage(t('input_required'), t('instance_name')), trigger: 'blur' },
    ],
    // QueryParams:[
    //     { required: true, message: formatMessage(t('input_required'),t('params')), trigger: 'blur' },
    // ],
    ContentType: [
        { required: true, message: formatMessage(t('input_required'), t('Content-Type')), trigger: 'blur' },
    ],
    Body: [
        { required: true, message: formatMessage(t('input_required'), t('req_body')), trigger: 'blur' },
        { validator: validateBody, trigger: 'blur' },
    ],
    TestFile: [
        { validator: validateFile, trigger: 'blur' },
    ],
});
//codemirror对应的extension
const extensions = [json()];

//是否显示参数
const isShowQuery = ref(true);

//是否显示contentType
const isShowContentType = ref(true);

//是否显示body
const isShowBody = ref(true);

//是否显示文件
const isShowFile = ref(false);

//是否显示minio文件
const isShowMinioFile = ref(false);

//参数类型
const paramTypeDatas = reactive([
    {
        label: t('text'),
        value: formDataParamType.Text,
    },
    {
        label: t('file'),
        value: formDataParamType.File,
    },
]);

//Content-Type选项数据
const contentTypeDatas = reactive([
    {
        label: 'JSON',
        value: reqContentType.json,
    },
    {
        label: t('file'),
        value: reqContentType.multipart,
    },
    {
        label: t('minio_file'),
        value: reqContentType.minio,
    }
])

//表格编辑验证
const editRules = ref({
    ParamName: [
        { required: true, message: formatMessage(t('input_required'), t('param_name')), trigger: 'blur' }
    ],
    ParamType: [
        { required: true, message: formatMessage(t('input_required'), t('param_type')), trigger: 'blur' }
    ],
    ParamValue: [
        { required: true, message: formatMessage(t('input_required'), t('param_value')), trigger: 'blur' }
    ]
})

//vxe-grid选项
const gridOptions = reactive({
    border: true,
    loading: false,
    keepSource: true,
    editRules: editRules,
    height: '330px',
    editConfig: {
        trigger: 'manual',
        mode: 'row',
        showStatus: true
    },
    columns: [
        { type: 'seq', width: 50 },
        { field: 'ParamName', title: t('param_name'), editRender: { autofocus: '.vxe-input--inner' }, slots: { edit: 'param_name_edit' } },
        { field: 'ParamType', width: 110, title: t('param_type'), editRender: {}, slots: { default: 'param_type_default', edit: 'param_type_edit' } },
        { field: 'ParamValue', title: t('param_value'), editRender: {}, slots: { default: 'param_value_default', edit: 'param_value_edit' } },
        {
            width: 100,
            slots: {
                header: 'operate_header',
                default: 'operate'
            }
        },
    ],
    data: [],
    width: 'auto',
    columnConfig: {
        resizable: true
    }
})

//minio文件vxe-grid选项
const gridMinioOptions = reactive({
    border: true,
    loading: false,
    keepSource: true,
    editRules: editRules,
    height: '330px',
    editConfig: {
        trigger: 'manual',
        mode: 'row',
        showStatus: true
    },
    columns: [
        { type: 'seq', width: 50 },
        { field: 'ParamName', title: t('param_name') },
        { field: 'ParamType', width: 110, title: t('param_type') },
        { field: 'ParamValue', title: t('param_value'), editRender: {}, slots: { default: 'param_value_default', edit: 'param_value_edit' } },
        {
            title: t('operation'),
            width: 100,
            slots: {
                default: 'operate'
            }
        },
    ],
    data: [],
    width: 'auto',
    columnConfig: {
        resizable: true
    }
})


/**
 * 定义方法区域
 */
//设置表单值
const setFormValue = (apiTestInstanceInfo) => {
    apiTestInstanceForm.Id = apiTestInstanceInfo.Id;
    apiTestInstanceForm.ApiId = apiTestInstanceInfo.ApiId;
    apiTestInstanceForm.Name = apiTestInstanceInfo.Name;
    apiTestInstanceForm.ReqMethod = apiTestInstanceInfo.ReqMethod;
    apiTestInstanceForm.Path = apiTestInstanceInfo.Path;
    apiTestInstanceForm.QueryParams = apiTestInstanceInfo.QueryParams;
    apiTestInstanceForm.ContentType = apiTestInstanceInfo.ContentType;
    apiTestInstanceForm.Body = apiTestInstanceInfo.Body;
    apiTestInstanceForm.FileParamName = apiTestInstanceInfo.FileParamName;
    apiTestInstanceForm.FileList = apiTestInstanceInfo.FileList ?? [];
    if (apiTestInstanceInfo.FormData) {
        if (apiTestInstanceInfo.ContentType == reqContentType.multipart) {
            gridOptions.data = JSON.parse(apiTestInstanceInfo.FormData);
        }
        else {
            gridMinioOptions.data = JSON.parse(apiTestInstanceInfo.FormData);
        }
    }
    if (apiTestInstanceForm.ReqMethod) {
        reqMethodChange(apiTestInstanceForm.ReqMethod.toUpperCase(), apiTestInstanceForm.ContentType);
    }
}

//请求方式改变
const reqMethodChange = (met, contentType) => {
    if (met == reqMethod.get) {
        isShowQuery.value = true;
        isShowBody.value = false;
        isShowContentType.value = false;
        isShowFile.value = false;
        isShowMinioFile.value = false;
        return;
    }
    if (met == reqMethod.post) {
        isShowQuery.value = false;
        isShowBody.value = true;
        isShowContentType.value = true;
        isShowFile.value = false;
        isShowMinioFile.value = false;
        //如果content-type为文件则不显示body
        if (contentType == reqContentType.multipart) {
            isShowBody.value = false;
            isShowFile.value = true;
        }
        return;
    }
    if (met == reqMethod.put) {
        isShowQuery.value = false;
        isShowBody.value = true;
        isShowContentType.value = true;
        isShowMinioFile.value = false;
        if (contentType == reqContentType.minio) {
            isShowBody.value = false;
            isShowFile.value = false;
            isShowMinioFile.value = true;
        }
        return;
    }
    if (met == reqMethod.delete) {
        isShowQuery.value = false;
        isShowBody.value = true;
        isShowContentType.value = true;
        isShowFile.value = false;
        isShowMinioFile.value = false;
        return;
    }
}

//提交表单
const submitForm = async (formEl) => {
    if (!formEl) return
    //表单验证
    await formEl.validate(async (valid, fields) => {
        if (!valid) return;
        //如果是文件则要对表单参数进行验证
        if (apiTestInstanceForm.ContentType == reqContentType.multipart) {
            const paramGrid = paramGridRef.value;
            if (paramGrid) {
                const errMap = await paramGrid.validate(true)
                if (errMap) {
                    return;
                }
            }
        }
        //提交方法
        const submitFunc = apiTestInstanceForm.Id ? api.apiManager.updateTestInstances : api.apiManager.addTestInstances;
        //成功提示语
        const successMsg = apiTestInstanceForm.Id ? t('alert_strip_edit_07') : t('insert_success');
        const formData = new FormData(); // 创建FormData对象
        for (let key in apiTestInstanceForm) {
            if (apiTestInstanceForm[key]) {
                formData.append(key, apiTestInstanceForm[key]);
            }
        }
        //文件则需要新增表单参数
        if (apiTestInstanceForm.ContentType == reqContentType.multipart) {
            gridOptions.data.forEach((d, index) => {
                for (let key in d) {
                    formData.append(`FormDataParams[${index}].${key}`, d[key]);
                }
            })
        }
        else if (apiTestInstanceForm.ContentType == reqContentType.minio) {
            gridMinioOptions.data.forEach((d, index) => {
                for (let key in d) {
                    formData.append(`FormDataParams[${index}].${key}`, d[key]);
                }
            })
        }
        submitFunc(formData, {
            headers: multipartHeader,
        }).then(res => {
            const resData = res.data;
            //后台返回异常
            if (resData.Code != resCode.normal) {
                ElMessage.error(resData.Msg);
                return;
            }
            ElMessage.success(successMsg);
            //触发成功事件
            if (apiTestInstanceForm.Id) {
                emits(emitNames.saveSuccess);
                return;
            }
            //新增触发新增测试实例数量
            emits(emitNames.saveSuccess, true);
            resetForm(apiTestInstanceFormRef.value);
            //触发成功事件
            emits(emitNames.saveSuccess);
        })
    })
}
//重置表单
const resetForm = (formEl) => {
    if (!formEl) return
    formEl.resetFields()
    gridOptions.data = [];
}

//文件改变
const handleFileChange = (file) => {
    //判断文件大小是否超过2M
    if (file.size > 2097152) {
        ElMessage.warning("file_size_2m_limit");
        return;
    }
    apiTestInstanceForm.TestFile = file.raw;
    apiTestInstanceForm.FileList = [];
    apiTestInstanceForm.FileList.push({
        name: file.name
    })
}
//删除文件
const removeFile = () => {
    apiTestInstanceForm.TestFile = undefined;
    apiTestInstanceForm.FileList = [];
}

//新增参数
const addParam = () => {
    gridOptions.data.unshift({
        ParamName: undefined,
        ParamType: undefined
    });
}
//删除参数
const delParam = (row) => {
    //删除确认提示
    ElMessageBox.confirm(
        t('del_confirm'),
        t('warning'),
        {
            confirmButtonText: t('confirm'),
            cancelButtonText: t('cancel'),
            type: 'warning',
        }).then(() => {
            const rowIndex = gridOptions.data.indexOf(row);
            if (rowIndex != -1) {
                gridOptions.data.splice(rowIndex, 1);
            }
        })
        .catch(() => { })
}

//行编辑
const editRowEvent = (row) => {
    const paramGrid = paramGridRef.value
    if (paramGrid) {
        paramGrid.setEditRow(row)
    }
}

//minio行编辑
const editMinioRowEvent = (row) => {
    const paramMinioGrid = paramMinioGridRef.value
    if (paramMinioGrid) {
        paramMinioGrid.setEditRow(row)
    }
}

//是否编辑状态
const hasActiveEditRow = (row) => {
    const paramGrid = paramGridRef.value
    if (paramGrid) {
        return paramGrid.isEditByRow(row)
    }
    return false
}

//minio是否编辑状态
const hasMinioActiveEditRow = (row) => {
    const paramMinioGrid = paramMinioGridRef.value
    if (paramMinioGrid) {
        return paramMinioGrid.isEditByRow(row)
    }
    return false
}

//清楚编辑状态
const clearRowEvent = () => {
    const paramGrid = paramGridRef.value
    if (paramGrid) {
        paramGrid.clearEdit()
    }
}


//清除minio编辑状态
const clearMinioRowEvent = () => {
    const paramMinioGrid = paramMinioGridRef.value
    if (paramMinioGrid) {
        paramMinioGrid.clearEdit()
    }
}

//保存行信息
const saveRow = async (row) => {
    const errMap = await paramGridRef.value.validate(row)
    if (errMap) {
        return;
    }
    clearRowEvent();
}

//保存minio行信息
const saveMinioRow = async (row) => {
    const errMap = await paramMinioGridRef.value.validate(row)
    if (errMap) {
        return;
    }
    clearMinioRowEvent();
}

//文件改变事件
const fileChange = (event, rowData) => {
    const upFile = event.target.files[0];
    rowData.ParamFileValue = upFile;
    rowData.FileName = upFile.name;
    rowData.ParamValue = upFile.name;
}

/**
 * 监视区域
 */
watch(() => props.apiTestInstanceDetail,
    (newVal) => {
        setFormValue(newVal)
    },
    {
        deep: true
    }
)

/**
* 定义事件
*/
//表单提交成功事件
const emits = defineEmits([emitNames.saveSuccess]);



/**
* 定义暴露对象
* 
*/

defineExpose({
    resetForm: () => {
        resetForm(apiTestInstanceFormRef.value);
    },
    setFormValue,
})

</script>
<style scoped>
.input-with-select .el-input-group__prepend {
    background-color: var(--el-fill-color-blank);
}

.required {
    color: red;
    margin-right: 4px;
}

.operateHeader {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-around;
}

.operateItem {
    display: flex;
    justify-content: space-around;
}
</style>