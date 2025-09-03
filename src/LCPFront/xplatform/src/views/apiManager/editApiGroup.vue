<template>
    <el-form ref="apiFormRef" :model="apiForm" :rules="apiRules" label-width="120px" :size="formSize" status-icon>
        <el-form-item :label="$t('api_group')" prop="Name">
            <el-input v-model="apiForm.Name" :placeholder="formatMessage($t('input_place_holder'), $t('api_group'))">
            </el-input>
        </el-form-item>
        <el-form-item :label="$t('server_proxy')" prop="ServerProxy">
            <el-input v-model="apiForm.ServerProxy"
                :placeholder="formatMessage($t('input_place_holder'), $t('server_proxy'))">
            </el-input>
        </el-form-item>
        <el-form-item v-if="apiForm.AddMode == 0" :label="$t('link')" prop="OpenApiLink">
            <el-input v-model="apiForm.OpenApiLink" :placeholder="formatMessage($t('input_place_holder'), $t('link'))">
            </el-input>
        </el-form-item>
        <el-form-item v-if="apiForm.AddMode == 1" :label="$t('file')" prop="File">
            <el-upload drag action="#" :auto-upload="false" accept=".json" :on-change="handleFileChange"
                :before-remove="removeFile">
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
        <el-form-item v-if="apiForm.Id" :label="t('manual_add_api')" prop="manualApiProcessWay">
            <el-radio-group v-model="manualApiProcessWay">
                <el-radio-button :label="haveTranslation"></el-radio-button>
                <el-radio-button :label="delTranslation"></el-radio-button>
            </el-radio-group>
        </el-form-item>
        <el-form-item>
            <el-button type="primary" @click="submitForm(apiFormRef)">
                {{ $t('save') }}
            </el-button>
            <el-button @click="resetForm(apiFormRef)">{{ $t('reset') }}</el-button>
        </el-form-item>
    </el-form>
</template>
<script setup>
import { reactive, ref, inject } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '../../apis';
import { emitNames, resCode, formatMessage, reqContentType } from '@/common'
import { ElMessage } from 'element-plus';
import { provideNames } from '../../common';

//获取翻译方法
const { t } = useI18n();



/**
* 变量定义区域
*/
//注入接口组信息
const apiForm = inject(provideNames.apiGroupInfo);
//获取form表单的ref对象
const apiFormRef = ref()
//表单大小
const formSize = ref('default')

//保留翻译
const haveTranslation=t('continue_to_have');

//删除翻译
const delTranslation=t('del');

//手动新增接口处理方式
const manualApiProcessWay=ref(haveTranslation);

//项目表单验证规则
const apiRules = reactive({
    Name: [
        { required: true, message: formatMessage(t('input_required'), t('api_group')), trigger: 'blur' },
    ],
    OpenApiLink: [
        { required: true, message: formatMessage(t('input_required'), t('link')), trigger: 'blur' },
    ],
    File: [
        { required: true, message: formatMessage(t('input_required'), t('file')), trigger: 'blur' },
    ],
});


/**
 * 定义方法区域
 */

//提交表单
const submitForm = async (formEl) => {
    if (!formEl) return
    //表单验证
    await formEl.validate(async (valid, fields) => {
        if (!valid) return;
        const formData = new FormData(); // 创建FormData对象
        formData.append("Id", apiForm.value.Id);
        formData.append("Name", apiForm.value.Name);
        formData.append("OpenApiFile", apiForm.value.File);
        formData.append("OpenApiLink", apiForm.value.OpenApiLink);
        formData.append("ProjectId", apiForm.value.ProjectId);
        formData.append("ServerProxy", apiForm.value.ServerProxy);
        formData.append("IsDelManualApi",manualApiProcessWay.value!=haveTranslation);
        let submitFunc = api.apiManager.createApiGroup;
        //如果编号存在则是编辑
        if (apiForm.value.Id) {
            submitFunc = api.apiManager.updateApiGroup;
        }
        //成功提示语
        const successMsg = apiForm.value.Id ? t('update_suceess') : t('insert_success');
        submitFunc(formData, {
            headers: {
                'Content-Type': reqContentType.multipart,
            },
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
//文件改变
const handleFileChange = (file) => {
    //判断文件大小是否超过2M
    if (file.size > 2097152) {
        ElMessage.warning("file_size_2m_limit");
        return;
    }
    apiForm.value.File = file.raw;
}
//删除文件
const removeFile = () => {
    apiForm.value.File = undefined;
}
//重置表单对象
const resetFromModel = () => {
    resetForm(apiFormRef.value);
    apiForm.value.Id = undefined;
    manualApiProcessWay.value=haveTranslation;
}
//重置表单
const resetForm = (formEl) => {
    if (!formEl) return
    formEl.resetFields()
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
    }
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