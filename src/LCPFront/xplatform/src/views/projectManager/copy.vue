<template>
    <el-form ref="copyFormRef" :model="projectInfo" :rules="copyRules" label-width="120px" :size="formSize" status-icon>
        <el-form-item :label="$t('copy_name')" prop="Name">
            <el-input v-model="projectInfo.Name" :placeholder="formatMessage($t('input_place_holder'), $t('project_name'))" />
        </el-form-item>
        <el-form-item>
            <el-button type="primary" @click="submitForm(copyFormRef)">
                {{ $t('save') }}
            </el-button>
            <el-button @click="resetForm(copyFormRef)">{{ $t('reset') }}</el-button>
        </el-form-item>
    </el-form>
</template>
<script setup>
import { reactive, ref, watch, onMounted, inject } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '../../apis';
import { emitNames, resCode, formatMessage, apiAddMode } from '@/common'
import { ElMessage } from 'element-plus';
import { provideNames } from '../../common';

//获取翻译方法
const { t } = useI18n();


/**
 * 变量定义区域
 */

//获取form表单的ref对象
const copyFormRef = ref()
//表单大小
const formSize = ref('default');
//项目编号
const projectInfo = inject(provideNames.projectInfo);



//项目表单验证规则
const copyRules = reactive({
    Name: [
        { required: true, message: formatMessage(t('input_required'), t('copy_name')), trigger: 'blur' },
    ],
})




/**
 * 定义方法区域
 */

//提交表单
const submitForm = async (formEl) => {
    if (!formEl) return
    //表单验证
    await formEl.validate((valid, fields) => {
        if (!valid) return;
        var copyForm={
            projectId:projectInfo.value.Id,
            copyName:projectInfo.value.Name
        }
        api.projectManager.copyProject(copyForm).then(res => {
            const resData = res.data;
            //后台返回异常
            if (resData.Code != resCode.normal) {
                ElMessage.error(resData.Msg);
                return;
            }
            ElMessage.success(t('create_project_copy_success'));
            resetForm(copyFormRef.value);
            //触发成功事件
            emits(emitNames.saveSuccess);
        })
    })
}

//重置表单
const resetForm = (formEl) => {
    if (!formEl) return
    formEl.resetFields();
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
        resetForm(copyFormRef.value);
    }
})

</script>