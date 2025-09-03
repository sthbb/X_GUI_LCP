<template>
    <el-form ref="apiTestInstanceFormRef" :model="apiTestInstanceForm" :rules="apiRules" label-width="120px" :size="formSize" status-icon>
        <el-form-item :label="$t('api_path')"  prop="Path">
            <el-input v-model="apiTestInstanceForm.Path" :placeholder="formatMessage($t('input_place_holder'),$t('api_path'))" :disabled="true">
                <template #prepend>
                    <el-select v-model="apiTestInstanceForm.ReqMethod" style="width: 115px" :placeholder="$t('choose_place_holder')" :disabled="true">
                        <el-option value="GET" label="GET"></el-option>
                        <el-option value="POST" label="POST"></el-option>
                        <el-option value="PUT" label="PUT"></el-option>
                        <el-option value="DELETE" label="DELETE"></el-option>
                    </el-select>
                </template>
            </el-input>
        </el-form-item>
        <el-form-item :label="$t('instance_name')" prop="Name" >
            <el-input v-model="apiTestInstanceForm.Name" :placeholder="formatMessage($t('input_place_holder'),$t('instance_name'))"></el-input>
        </el-form-item>
        <el-form-item :label="$t('params')" prop="QueryParams" v-if="isShowQuery">
            <el-input ref="queryParamsRef" v-model="apiTestInstanceForm.QueryParams" :placeholder="formatMessage($t('input_place_holder'),$t('params'))"></el-input>
        </el-form-item>
        <el-form-item label="Content-Type" prop="ContentType" v-if="isShowContentType">
            <el-select v-model="apiTestInstanceForm.ContentType" :placeholder="$t('choose_place_holder')" :disabled="true">
                <el-option value="application/json" label="JSON">JSON</el-option>
                <el-option value="multipart/form-data" :label="$t('file') "></el-option>
            </el-select>
        </el-form-item>
        <el-form-item :label="$t('req_body')" prop="Body" :placeholder="$t('alert_require_02')" v-if="isShowBody">
            <codemirror 
            v-model="apiTestInstanceForm.Body"
            
            :extensions="extensions"
            :indent-with-tab="true"
            :style="{ height: '300px',width:'100%'}"
            :tab-size="2"
            ></codemirror>
        </el-form-item>
        <el-form-item v-if="isShowFile" :label="$t('file')" prop="TestFile">
            <el-upload drag action="#" :auto-upload="false"  accept=".jpg,.png,.zip" :on-change="handleFileChange" :before-remove="removeFile" :file-list="apiTestInstanceForm.FileList">
                <el-icon class="el-icon--upload"><upload-filled /></el-icon>
                <div class="el-upload__text">
                    Drop file here or <em>click to upload</em>
                </div>
                <template #tip>
                    <div class="el-upload__tip">
                        jpg/png/zip files with a size less than 2MB
                    </div>
                </template>
            </el-upload>

        </el-form-item>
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
import { emitNames, resCode,formatMessage,reqMethod,reqContentType,multipartHeader } from '@/common'
import { ElMessage } from 'element-plus';
import { Codemirror } from 'vue-codemirror'
import { json } from '@codemirror/lang-json'

//获取翻译方法
const { t } = useI18n();
const queryParamsRef=ref();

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
 const validateFile=(rule, value, callback)=> {
    if (!apiTestInstanceForm.TestFile&&apiTestInstanceForm.FileList.length==0) {
    callback(new Error(formatMessage(t('input_required'),t('file'))));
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
    TestFile:undefined,
    FileParamName:undefined,
    FileList:[],
})
//获取form表单的ref对象
const apiTestInstanceFormRef = ref()
//表单大小
const formSize = ref('default')

//测试实例表单验证规则
const apiRules = reactive({
    Name: [
        { required: true, message: formatMessage(t('input_required'),t('instance_name')), trigger: 'blur' },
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
    TestFile: [
        {validator:validateFile,trigger:'blur'},
    ],
});
//codemirror对应的extension
const extensions=[json()];

//是否显示参数
const isShowQuery=ref(true);

//是否显示contentType
const isShowContentType=ref(true);

//是否显示body
const isShowBody=ref(true);

//是否显示文件
const isShowFile=ref(false);




/**
 * 定义方法区域
 */
//设置表单值
const setFormValue = (apiTestInstanceInfo) => {
    apiTestInstanceForm.Id = apiTestInstanceInfo.Id;
    apiTestInstanceForm.ApiId = apiTestInstanceInfo.ApiId,
    apiTestInstanceForm.Name = apiTestInstanceInfo.Name,
    apiTestInstanceForm.ReqMethod = apiTestInstanceInfo.ReqMethod;
    apiTestInstanceForm.Path = apiTestInstanceInfo.Path;
    apiTestInstanceForm.QueryParams = apiTestInstanceInfo.QueryParams;
    apiTestInstanceForm.ContentType = apiTestInstanceInfo.ContentType;
    apiTestInstanceForm.Body = apiTestInstanceInfo.Body;
    apiTestInstanceForm.FileParamName = apiTestInstanceInfo.FileParamName;
    apiTestInstanceForm.FileList = apiTestInstanceInfo.FileList??[];
    if(apiTestInstanceForm.ReqMethod)
    {
        reqMethodChange(apiTestInstanceForm.ReqMethod.toUpperCase(),apiTestInstanceForm.ContentType);
    }
}

//请求方式改变
const reqMethodChange=(met,contentType)=>{
    if(met==reqMethod.get)
    {
        isShowQuery.value=true;
        isShowBody.value=false;
        isShowContentType.value=false;
        isShowFile.value=false;
        return;
    }
    if(met==reqMethod.post)
    {
        isShowQuery.value=false;
        isShowBody.value=true;
        isShowContentType.value=true;
        isShowFile.value=false;
        //如果content-type为文件则不显示body
        if(contentType==reqContentType.multipart)
        {
            isShowBody.value=false;
            isShowFile.value=true;
        }
        return;
    }
    if(met==reqMethod.put)
    {
        isShowQuery.value=false;
        isShowBody.value=true;
        isShowContentType.value=true;
        if(contentType==reqContentType.minio)
        {
            isShowBody.value=false;
            isShowFile.value=false;
        }
        return;
    }
    if(met==reqMethod.delete)
    {
        isShowQuery.value=false;
        isShowBody.value=true;
        isShowContentType.value=true;
        isShowFile.value=false;
        return;
    }
}

//提交表单
const submitForm = async (formEl) => {
    if (!formEl) return
    //表单验证
    await formEl.validate((valid, fields) => {
        if (!valid) return;
        //提交方法
        const submitFunc = apiTestInstanceForm.Id ? api.apiManager. updateTestInstances: api.apiManager.addTestInstances;
        //成功提示语
        const successMsg = apiTestInstanceForm.Id ? t('update_suceess') : t('insert_success');
        const formData = new FormData(); // 创建FormData对象
        for(let key in apiTestInstanceForm)
        {
            if(apiTestInstanceForm[key])
            {
                formData.append(key,apiTestInstanceForm[key]);
            }
        }
        submitFunc(apiTestInstanceForm,{
                headers: multipartHeader,
            }).then(res => {
            const resData = res.data;
            //后台返回异常
            if (resData.Code != resCode.normal) {
                ElMessage.error(resData.Msg);
                return;
            }
            ElMessage.success(successMsg);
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
}

//文件改变
const handleFileChange=(file)=>{
    //判断文件大小是否超过2M
    if(file.size>2097152)
    {
        ElMessage.warning("file_size_2m_limit");
        return;
    }
    apiTestInstanceForm.TestFile=file.raw;
    apiTestInstanceForm.FileList=[];
    apiTestInstanceForm.FileList.push({
        name:file.name
    })
}
//删除文件
const removeFile=()=>{
    apiTestInstanceForm.TestFile=undefined;
    apiTestInstanceForm.FileList=[];
}

/**
 * 监视区域
 */
watch(() => props.apiTestInstanceDetail,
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
</style>