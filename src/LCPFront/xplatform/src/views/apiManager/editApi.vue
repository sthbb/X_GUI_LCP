<template>
    <el-form ref="apiFormRef" :model="apiForm" :rules="apiRules" label-width="120px" :size="formSize" status-icon>
        <el-form-item :label="$t('api_group')" prop="Name">
            <el-input v-model="apiForm.Name" :placeholder="formatMessage($t('input_place_holder'), $t('api_group'))">
            </el-input>
        </el-form-item>
        <el-form-item label="Tags" prop="Tags">
            <el-input ref="tagsRef" v-model="apiForm.Tags"
                :placeholder="formatMessage($t('input_place_holder'), $t('Tags'))"></el-input>
        </el-form-item>
        <el-form-item :label="$t('api_path')" prop="Path">
            <el-input v-model="apiForm.Path" :placeholder="formatMessage($t('input_place_holder'), $t('api_path'))" :readonly="isPathReadonly">
                <template #prepend>
                    <el-select v-model="apiForm.ReqMethod" style="width: 115px" :placeholder="$t('choose_place_holder')"
                        @change="reqMethodChange">
                        <el-option value="GET" label="GET"></el-option>
                        <el-option value="POST" label="POST"></el-option>
                        <el-option value="PUT" label="PUT"></el-option>
                        <el-option value="DELETE" label="DELETE"></el-option>
                    </el-select>
                </template>
            </el-input>
        </el-form-item>
        <el-form-item :label="$t('params')" prop="QueryParams" v-if="isShowQuery">
            <el-input v-model="apiForm.QueryParams"
                :placeholder="formatMessage($t('input_place_holder'), $t('params'))"></el-input>
        </el-form-item>
        <el-form-item label="Content-Type" prop="ContentType" v-if="isShowContentType">
            <el-select v-model="apiForm.ContentType" :placeholder="$t('choose_place_holder')" @change="contentTypeChange">
                <el-option v-for="item in contentTypeDatas" :key="item.value" :value="item.value" :label="item.label"
                    :disabled="item.disabled" />
            </el-select>
        </el-form-item>
        <el-form-item :label="$t('req_body')" prop="Body" v-if="isShowBody">
            <codemirror v-model="apiForm.Body" :extensions="extensions" :indent-with-tab="true"
                :style="{ height: '200px', width: '100%' }" :tab-size="2"></codemirror>
        </el-form-item>

        <div v-show="apiForm.ContentType == reqContentType.multipart" style="margin-bottom: 20px;">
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
                        <div v-if="apiForm.ContentType==reqContentType.multipart" style="cursor: pointer;" @click="addParam"><el-icon>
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
        <div v-show="apiForm.ContentType==reqContentType.minio" style="margin-bottom: 20px;">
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
                    <vxe-input v-if="row.ParamType == formDataParamType.Text" v-model="row.ParamValue" @change="objectChange"></vxe-input>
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
            <el-button type="primary" @click="submitForm(apiFormRef)">
                {{ $t('save') }}
            </el-button>
            <el-button @click="resetForm(apiFormRef)">{{ $t('reset') }}</el-button>
        </el-form-item>
    </el-form>
</template>
<script setup>
import { reactive, ref, computed,inject } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '../../apis';
import { emitNames, resCode,  formatMessage, reqMethod, reqContentType, isJson,formDataParamType,multipartHeader } from '@/common'
import { ElMessage, ElMessageBox } from 'element-plus';
import { Codemirror } from 'vue-codemirror'
import { json } from '@codemirror/lang-json'
import { provideNames } from '../../common';

//获取翻译方法
const { t } = useI18n();
const tagsRef = ref();
const paramGridRef = ref();
const paramMinioGridRef=ref();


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
 * 表单自定义验证方法事件
 */
const validateReqMethodPath = (rule, value, callback) => {
    if (!apiForm.value.ReqMethod || !apiForm.value.Path) {
        callback(new Error(t('please_choose_req_method')));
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

//获取form表单的ref对象
const apiFormRef = ref()
//表单大小
const formSize = ref('default')

//项目表单验证规则
const apiRules = reactive({
    Name: [
        { required: true, message: formatMessage(t('input_required'), t('api_group')), trigger: 'blur' },
    ],
    Tags: [
        { required: true, message: formatMessage(t('input_required'), t('Tags')), trigger: 'blur' },
    ],
    Path: [
        { required: true, message: formatMessage(t('input_required'), t('api_path')), trigger: 'blur' },
        { validator: validateReqMethodPath, trigger: 'blur' }
    ],
    // QueryParams:[
    //     { required: true, message: formatMessage(t('input_required'),t('params')), trigger: 'blur' },
    // ],
    ContentType: [
        { required: true, message: formatMessage(t('input_required'), t('Content-Type')), trigger: 'blur' },
    ],
    Body: [
        { required: true, message: formatMessage(t('input_required'), t('req_body')), trigger: 'blur' },
        { validator: validateBody, trigger: 'blur' }
    ]
});
//codemirror对应的extension
const extensions = [json()];

//是否显示参数
const isShowQuery = ref(true);

//是否显示contentType
const isShowContentType = ref(true);

//是否显示body
const isShowBody = ref(true);

//是否路径只读
const isPathReadonly=ref(false);

//minio默认路径前缀
const defaultMinioPath='MINIO上传_';

//Content-Type选项数据
const contentTypeDatas = reactive([
    {
        label: 'JSON',
        value: reqContentType.json,
        disabled: false,
    },
    {
        label: t('file'),
        value: reqContentType.multipart,
        disabled: false,
    },
    {
        label: t('minio_file'),
        value: reqContentType.minio,
        disabled: true,
    }
])
//参数类型
const paramTypeDatas = reactive([
    {
        label: t('text'),
        value: 'Text',
    },
    {
        label: t('file'),
        value: 'File',
    },
]);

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

//文件vxe-grid选项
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
        { field: 'ParamType', width: 110, title: t('param_type')},
        { field: 'ParamValue', title: t('param_value'), editRender: {}, slots: { default: 'param_value_default', edit: 'param_value_edit' } },
        {
            title:t('operation'),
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

//注入接口详情
const apiForm=inject(provideNames.apiDetailInfo);



/**
 * 定义方法区域
 */

//提交表单
const submitForm = async (formEl) => {
    if (!formEl) return
    //表单验证
    await formEl.validate(async (valid, fields) => {
        if (!valid) return;
        //如果是文件则要对表单参数进行验证
        if (apiForm.value.ContentType == reqContentType.multipart) {
            const paramGrid = paramGridRef.value;
            if (paramGrid) {
                const errMap = await paramGrid.validate(true)
                if (errMap) {
                    return;
                }
            }
        }
        else if (apiForm.value.ContentType == reqContentType.minio) {
            const paramMinioGrid = paramMinioGridRef.value;
            if (paramMinioGrid) {
                const errMap = await paramMinioGrid.validate(true)
                if (errMap) {
                    return;
                }
            }
        }
        const formData = new FormData(); // 创建FormData对象
        for(let key in apiForm.value)
        {
            if(apiForm.value[key])
            {
                formData.append(key,apiForm.value[key]);
            }
        }
         //文件则需要新增表单参数
         if (apiForm.value.ContentType == reqContentType.multipart) {
            gridOptions.data.forEach((d, index) => {
                for (let key in d) {
                    formData.append(`FormDataParams[${index}].${key}`, d[key]);
                }
            })
        }
        else  if (apiForm.value.ContentType == reqContentType.minio) {
            gridMinioOptions.data.forEach((d, index) => {
                for (let key in d) {
                    formData.append(`FormDataParams[${index}].${key}`, d[key]);
                }
            })
        }
        let submitFunc = apiForm.value.Id ? api.apiManager.updateApi : api.apiManager.manualAddApi;

        //成功提示语
        const successMsg = apiForm.value.Id ? t('update_suceess') : t('insert_success');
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
            resetFromModel();
            //触发成功事件
            emits(emitNames.saveSuccess);
        })
    })
}
//重置表单对象
const resetFromModel = () => {
    apiForm.value.Id = undefined;
    apiForm.value.Link = undefined;
    apiForm.value.File = undefined
    apiForm.value.Tags = undefined;
    apiForm.value.ReqMethod = undefined;
    apiForm.value.Path = undefined;
    apiForm.value.QueryParams = undefined;
    apiForm.value.ContentType = undefined;
    apiForm.value.Body = undefined;
    apiForm.value.Response = undefined;
    apiForm.value.FormData = undefined;
    // apiForm.value.AddMode = undefined;
    gridOptions.data = [];
    gridMinioOptions.data=[];
    isShowBody.value = true;
    isShowContentType.value = true;
    isShowQuery.value = true;
}
//重置表单
const resetForm = (formEl) => {
    if (!formEl) return
    formEl.resetFields()
}
//请求方式改变
const reqMethodChange = () => {
    const met = apiForm.value.ReqMethod.toUpperCase();
    const contentType = apiForm.value.ContentType;
    if (met == reqMethod.get) {
        isShowQuery.value = true;
        isShowBody.value = false;
        isShowContentType.value = false;
        isPathReadonly.value=false;
        if (!apiForm.value.Id) {
            apiForm.value.ContentType = undefined;
        }
        return;
    }
    if (met == reqMethod.post) {
        isShowQuery.value = false;
        isShowBody.value = true;
        isShowContentType.value = true;
        isPathReadonly.value=false;
        //文件禁用
        contentTypeDatas[1].disabled = false;
        //minio文件启用
        contentTypeDatas[2].disabled = true;
        if (!apiForm.value.Id) {
            apiForm.value.ContentType = undefined;
        }
        //如果content-type为文件则不显示body
        if (contentType == reqContentType.multipart) {
            isShowBody.value = false;
        }
        return;
    }
    if (met == reqMethod.put) {
        isShowQuery.value = false;
        isShowBody.value = true;
        isShowContentType.value = true;
        if (!apiForm.value.Id) {
            apiForm.value.ContentType = undefined;
        }
        if (contentType == reqContentType.minio) {
            isShowBody.value = false;
            isPathReadonly.value=true;
        }
        else
        {
            isPathReadonly.value=false;
        }
        //文件禁用
        contentTypeDatas[1].disabled = true;
        //minio文件启用
        contentTypeDatas[2].disabled = false;
        return;
    }
    if (met == reqMethod.delete) {
        isShowQuery.value = false;
        isShowBody.value = true;
        isShowContentType.value = true;
        isPathReadonly.value=false;
        if (!apiForm.value.Id) {
            apiForm.value.ContentType = undefined;
        }
        //文件禁用
        contentTypeDatas[1].disabled = true;
        //minio文件禁用
        contentTypeDatas[2].disabled = true;
        return;
    }

}
//Content-Type改变事件
const contentTypeChange = () => {
    if (apiForm.value.ContentType != reqContentType.json) {
        isShowBody.value = false;
        //minio默认新增两个参数
        if(apiForm.value.ContentType==reqContentType.minio)
        {
            isPathReadonly.value=true;
            apiForm.value.Path=defaultMinioPath;
            if(gridMinioOptions.data.length>0)
            {
                apiForm.value.Path=defaultMinioPath+gridMinioOptions.data[0].ParamValue;
                return;
            }
            gridMinioOptions.data.push({
                ParamName:'Object',
                ParamType:'Text'
            }),
            gridMinioOptions.data.push({
                ParamName:'UpFile',
                ParamType:'File'
            })
           
            return;
        }
        return;
    }
    isPathReadonly.value=false;
    isShowBody.value = true
}
//新增参数
const addParam = () => {
    const defaultParam={
        ParamName: undefined,
        ParamType: 'Text'
    }
    gridOptions.data.unshift(defaultParam);
    paramGridRef.value.setEditRow(defaultParam);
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
//清除编辑状态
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

//设置表单参数
const setFormData=()=>{
    if(apiForm.value.FormData)
    {
        if(apiForm.value.ContentType==reqContentType.multipart)
        {
            gridOptions.data=JSON.parse(apiForm.value.FormData);
            return;
        }
        gridMinioOptions.data=JSON.parse(apiForm.value.FormData);
        
    }
}

//对象改变事件
const objectChange=(val)=>{
    apiForm.value.Path=defaultMinioPath+val.value;
}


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
        resetFromModel();
    },
    reqMethodChange,
    setFormData
})

</script>
<style scoped>
.operateHeader {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-around;
}

.operateItem {
    display: flex;
    justify-content: space-around;
}

s .input-with-select .el-input-group__prepend {
    background-color: var(--el-fill-color-blank);
}

.required {
    color: red;
    margin-right: 4px;
}
</style>