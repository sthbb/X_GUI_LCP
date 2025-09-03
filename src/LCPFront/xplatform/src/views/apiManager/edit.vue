<template>
    <el-form ref="apiFormRef" :model="apiForm" :rules="apiRules" label-width="120px" :size="formSize" status-icon>
        <el-form-item :label="$t('add_mode')" v-if="!apiForm.Id" prop="AddMode">
            <el-radio-group v-model="addMode">
                <el-radio-button :label="$t('open_api_3.0_link')"></el-radio-button>
                <el-radio-button :label="$t('open_api_3.0_file')"></el-radio-button>
                <el-radio-button :label="$t('manual_add')"></el-radio-button>
            </el-radio-group>
        </el-form-item>
        <el-form-item v-if="addMode == $t('open_api_3.0_link')" :label="$t('link')" prop="Link">
            <el-input v-model="apiForm.Link" :placeholder="formatMessage($t('input_place_holder'),$t('link'))">
            </el-input>
        </el-form-item>
        <el-form-item v-if="addMode == $t('open_api_3.0_file')" :label="$t('file')" prop="File">
            <el-upload drag action="#" :auto-upload="false"  accept=".json" :on-change="handleFileChange" :before-remove="removeFile">
                <el-icon class="el-icon--upload"><upload-filled /></el-icon>
                <div class="el-upload__text">
                    Drop file here or <em>click to upload</em>
                </div>
                <template #tip>
                    <div class="el-upload__tip">
                        json files with a size less than 2MB
                    </div>
                </template>
            </el-upload>
        </el-form-item>
        <div v-if="addMode == $t('manual_add')">
            <el-form-item label="Tags" prop="Tags">
                <el-input ref="tagsRef" v-model="apiForm.Tags" :placeholder="formatMessage($t('input_place_holder'),$t('Tags'))"></el-input>
            </el-form-item>
            <el-form-item :label="$t('api_path')"  prop="Path">
                <el-input v-model="apiForm.Path" :placeholder="formatMessage($t('input_place_holder'),$t('api_path'))">
                    <template #prepend>
                        <el-select v-model="apiForm.ReqMethod" style="width: 115px" :placeholder="$t('choose_place_holder')" @change="reqMethodChange">
                            <el-option value="GET" label="GET"></el-option>
                            <el-option value="POST" label="POST"></el-option>
                            <el-option value="PUT" label="PUT"></el-option>
                            <el-option value="DELETE" label="DELETE"></el-option>
                        </el-select>
                    </template>
                </el-input>
            </el-form-item>
            <el-form-item :label="$t('params')" prop="QueryParams" v-if="isShowQuery">
                <el-input v-model="apiForm.QueryParams" :placeholder="formatMessage($t('input_place_holder'),$t('params'))"></el-input>
            </el-form-item>
            <el-form-item label="Content-Type" prop="ContentType" v-if="isShowContentType">
                <el-select v-model="apiForm.ContentType" :placeholder="$t('choose_place_holder')" @change="contentTypeChange">
                    <el-option v-for="item in contentTypeDatas" :key="item.value" :value="item.value" :label="item.label" :disabled="item.disabled"/>
                </el-select>
            </el-form-item>
            <el-form-item :label="$t('req_body')" prop="Body"  v-if="isShowBody">
                <codemirror 
                v-model="apiForm.Body"
             
                :extensions="extensions"
                :indent-with-tab="true"
                :style="{ height: '200px',width:'100%'}"
                :tab-size="2"
                ></codemirror>
            </el-form-item>
            <el-form-item :label="$t('reponse')" prop="Response" v-show="false">
                <codemirror 
                v-model="apiForm.Response"
             
                :extensions="extensions"
                :indent-with-tab="true"
                :style="{ height: '200px',width:'100%'}"
                :tab-size="2"
                ></codemirror>
            </el-form-item>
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
import { reactive, ref, watch, onMounted } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '../../apis';
import { emitNames, resCode,apiAddMode,formatMessage,reqMethod,reqContentType } from '@/common'
import { ElMessage } from 'element-plus';
import { Codemirror } from 'vue-codemirror'
import { json } from '@codemirror/lang-json'

//获取翻译方法
const { t } = useI18n();
const tagsRef=ref();

/**
 * 属性定义区域
 */
//接口详情
const props = defineProps({
    apiDetail: {
        type: Object,
    }
})


/**
 * 生命周期方法
 */
onMounted(() => {
    if (props.apiDetail) {
        setFormValue(props.apiDetail);
    }
})

/**
 * 表单自定义验证方法事件
 */
 const validateReqMethodPath=(rule, value, callback)=> {
    if (!apiForm.ReqMethod||!apiForm.Path) {
    callback(new Error(t('please_choose_req_method')));
    } else {
    callback();
    }
}

/**
* 变量定义区域
*/
//apiForm对象
const apiForm = reactive({
    ProjectId: undefined,
    Id: undefined,
    Link: undefined,
    File: undefined,
    Tags: undefined,
    ReqMethod: undefined,
    Path: undefined,
    QueryParams: undefined,
    ContentType: undefined,
    Body: undefined,
    Response:undefined,
    AddMode: undefined,
})
//新增方式
const addMode = ref(t('open_api_3.0_link'));
//获取form表单的ref对象
const apiFormRef = ref()
//表单大小
const formSize = ref('default')

//项目表单验证规则
const apiRules = reactive({
    Link: [
        { required: true, message: formatMessage(t('input_required'),t('link')), trigger: 'blur' },
    ],
    File: [
        { required: true, message: formatMessage(t('input_required'),t('file')), trigger: 'blur' },
    ],
    Tags: [
        { required: true, message: formatMessage(t('input_required'),t('Tags')), trigger: 'blur' },
    ],
    Path: [
        { required: true, message: formatMessage(t('input_required'),t('api_path')), trigger: 'blur' },
        {validator:validateReqMethodPath,trigger:'blur'}
    ],
    // QueryParams:[
    //     { required: true, message: formatMessage(t('input_required'),t('params')), trigger: 'blur' },
    // ],
    ContentType: [
        { required: true, message: formatMessage(t('input_required'),t('Content-Type')), trigger: 'blur' },
    ],
    Body: [
        { required: true, message: formatMessage(t('input_required'),t('req_body')), trigger: 'blur' },
    ],
    Response: [
        { required: true, message: formatMessage(t('input_required'),t('reponse')), trigger: 'blur' },
    ]
});
//codemirror对应的extension
const extensions=[json()];

//是否显示参数
const isShowQuery=ref(true);

//是否显示contentType
const isShowContentType=ref(true);

//是否显示body
const isShowBody=ref(true);

//Content-Type选项数据
const contentTypeDatas=reactive([
    {
        label:'JSON',
        value:reqContentType.json,
        disabled:false,
    },
    {
        label:t('file'),
        value:reqContentType.multipart,
        disabled:false,
    },
    {
        label:t('minio_file'),
        value:reqContentType.minio,
        disabled:true,
    }
])


/**
 * 定义方法区域
 */
//设置表单值
const setFormValue = (apiInfo) => {
    //新增模式默认为手动
    apiForm.ProjectId = apiInfo.ProjectId,
    apiForm.Id = apiInfo.Id;
    apiForm.Tags = apiInfo.Tags;
    apiForm.ReqMethod = apiInfo.ReqMethod;
    apiForm.Path = apiInfo.Path;
    apiForm.QueryParams = apiInfo.QueryParams;
    apiForm.ContentType = apiInfo.ContentType;
    apiForm.Body = apiInfo.Body;
    apiForm.Response=apiInfo.Response;
    //修改才默认为手动
    if(apiForm.Id)
    {
        addMode.value = t('manual_add');
    }
    if(apiInfo.ReqMethod)
    {
        reqMethodChange(apiInfo.ReqMethod.toUpperCase(),apiInfo.ContentType);
    }
}
//获取新增模式对应的value
const getAddModeValue=()=>{
    if(addMode.value==t('open_api_3.0_link'))
    {
        return apiAddMode.openApiLink;
    }
    if(addMode.value==t('open_api_3.0_file'))
    {
        return apiAddMode.openApiFile;
    }
    if(addMode.value==t('manual_add'))
    {
        return apiAddMode.manualAdd;
    }
}

//提交表单
const submitForm = async (formEl) => {
    if (!formEl) return
    //表单验证
    await formEl.validate((valid, fields) => {
        if (!valid) return;
        apiForm.AddMode=getAddModeValue();
        //提交方法
        let submitFunc =api.apiManager.createApiByLink;
        let submitContent=apiForm;
        let axiosConfig=undefined;
        if(apiForm.AddMode==apiAddMode.manualAdd)
        {
            submitFunc=apiForm.Id ? api.apiManager.updateApi : api.apiManager.manualAddApi;
        }
        else if(apiForm.AddMode==apiAddMode.openApiFile)
        {
            const formData = new FormData(); // 创建FormData对象
            formData.append("ApiFile", apiForm.File);
            formData.append("ProjectId",apiForm.ProjectId);
            submitFunc=api.apiManager.createApiByFile;
            submitContent=formData;
            axiosConfig={
                headers: {
                        'Content-Type': reqContentType.multipart,
                },
            }
        }
        //成功提示语
        const successMsg = apiForm.Id ? t('update_suceess') : t('insert_success');
        submitFunc(submitContent,axiosConfig).then(res => {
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
//文件改变
const handleFileChange=(file)=>{
    //判断文件大小是否超过2M
    if(file.size>2097152)
    {
        ElMessage.warning("file_size_2m_limit");
        return;
    }
    apiForm.File=file.raw;
}
//删除文件
const removeFile=()=>{
    apiForm.File=undefined;
}
//重置表单对象
const resetFromModel=()=>{
    apiForm.Id=undefined;
    apiForm.Link=undefined;
    apiForm.File=undefined
    apiForm.Tags=undefined;
    apiForm.ReqMethod =undefined;
    apiForm.Path=undefined;
    apiForm.QueryParams=undefined;
    apiForm.ContentType=undefined;
    apiForm.Body=undefined;
    apiForm.Response=JSON.stringify(JSON.parse('[{"Code":"200","Description":"Success","Contents":[]}]'), null, 2);
    apiForm.AddMode=undefined;
    addMode.value = t('open_api_3.0_link');
    isShowBody.value=true;
    isShowContentType.value=true;
    isShowQuery.value=true;
}
//重置表单
const resetForm = (formEl) => {
    if (!formEl) return
    formEl.resetFields()
}
//请求方式改变
const reqMethodChange=()=>{
    const met=apiForm.ReqMethod.toUpperCase();
    const contentType=apiForm.ContentType;
    if(met==reqMethod.get)
    {
        isShowQuery.value=true;
        isShowBody.value=false;
        isShowContentType.value=false;
        if(!apiForm.Id)
        {
            apiForm.ContentType=undefined;
        }
        return;
    }
    if(met==reqMethod.post)
    {
        isShowQuery.value=false;
        isShowBody.value=true;
        isShowContentType.value=true;
        //文件禁用
        contentTypeDatas[1].disabled=false;
        //minio文件启用
        contentTypeDatas[2].disabled=true;
        if(!apiForm.Id)
        {
            apiForm.ContentType=undefined;
        }
        //如果content-type为文件则不显示body
        if(contentType==reqContentType.multipart)
        {
            isShowBody.value=false;
        }
        return;
    }
    if(met==reqMethod.put)
    {
        isShowQuery.value=false;
        isShowBody.value=true;
        isShowContentType.value=true;
        if(!apiForm.Id)
        {
            apiForm.ContentType=undefined;
        }
        if(contentType==reqContentType.minio)
        {
            isShowBody.value=false;
        }
        //文件禁用
        contentTypeDatas[1].disabled=true;
        //minio文件启用
        contentTypeDatas[2].disabled=false;
        return;
    }
    if(met==reqMethod.delete)
    {
        isShowQuery.value=false;
        isShowBody.value=true;
        isShowContentType.value=true;
        if(!apiForm.Id)
        {
            apiForm.ContentType=undefined;
        }
        //文件禁用
        contentTypeDatas[1].disabled=true;
        //minio文件禁用
        contentTypeDatas[2].disabled=true;
        return;
    }

}
//Content-Type改变事件
const contentTypeChange=()=>{
    if(apiForm.ContentType!=reqContentType.json)
    {
        isShowBody.value=false;
        return;
    }
    isShowBody.value=true
}

/**
 * 监视区域
 */
watch(() => props.apiDetail,
    (newVal) => {
        setFormValue(newVal)
    },
    {
        deep:true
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
        resetFromModel();
    }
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
</style>