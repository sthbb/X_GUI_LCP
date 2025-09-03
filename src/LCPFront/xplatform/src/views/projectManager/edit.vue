<template>
  <el-form ref="projectFormRef" :model="projectForm" :rules="projectRules" label-width="120px" :size="formSize"
    status-icon>
    <el-form-item :label="$t('project_name')" prop="Name">
      <el-input v-model="projectForm.Name" :placeholder="formatMessage($t('input_place_holder'), $t('project_name'))" />
    </el-form-item>
    <el-form-item :label="$t('project_desc')" prop="Desc">
      <el-input v-model="projectForm.Desc" type="textarea" :rows="5"
        :placeholder="formatMessage($t('input_place_holder'), $t('project_desc'))" />
    </el-form-item>
    <el-form-item :label="$t('server_proxy')" prop="ServerProxy">
      <el-input v-model="projectForm.ServerProxy"
        :placeholder="formatMessage($t('input_place_holder'), $t('server_proxy'))">
      </el-input>
    </el-form-item>
    <el-form-item :label="$t('add_mode')" prop="addMode">
      <el-radio-group v-model="addMode">
        <el-radio-button :label="linkTranslation"></el-radio-button>
        <el-radio-button :label="fileTranslation"></el-radio-button>
      </el-radio-group>
    </el-form-item>
    <el-form-item :label="$t('oss_config')" prop="IsOssConfig">
      <el-switch v-model="projectForm.IsOssConfig" />
    </el-form-item>
    <div v-if="projectForm.IsOssConfig">
      <el-form-item :label="$t('datasource_name')" prop="DatasourceName">
        <el-input v-model="projectForm.DataSourceName"
          :placeholder="formatMessage($t('input_place_holder'), $t('datasource_name'))" />
      </el-form-item>
      <el-form-item :label="$t('datasource_desc')" prop="DatasourceDesc">
        <el-input v-model="projectForm.DataSourceDesc" type="textarea" :rows="5"
          :placeholder="formatMessage($t('input_place_holder'), $t('datasource_desc'))" />
      </el-form-item>
      <el-form-item label="EndPoint" prop="EndPoint">
        <el-input v-model="projectForm.EndPoint" :placeholder="formatMessage($t('input_place_holder'), $t('EndPoint'))" />
      </el-form-item>
      <el-form-item label="Bucket" prop="Bucket">
        <el-input v-model="projectForm.Bucket" :placeholder="formatMessage($t('input_place_holder'), $t('Bucket'))" />
      </el-form-item>
    </div>

    <el-form-item>
      <el-button type="primary" @click="submitForm(projectFormRef)">
        {{ $t('save') }}
      </el-button>
      <el-button @click="resetForm(projectFormRef)">{{ $t('reset') }}</el-button>
    </el-form-item>
  </el-form>
</template>
<script setup>
import { reactive, ref, watch, onMounted } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '../../apis';
import { emitNames, resCode, formatMessage,apiAddMode } from '@/common'
import { ElMessage } from 'element-plus';
import localData from '@/utils/localData'

//获取翻译方法
const { t } = useI18n();

/**
 * 属性定义区域
 */
//项目详情
const props = defineProps({
  projectDetail: {
    type: Object,
  }
})

/**
 * 生命周期方法
 */
onMounted(() => {
  if (props.projectDetail) {
    setFormValue(props.projectDetail)
  }
})



//openapi3.0链接翻译
const linkTranslation= ref(t('open_api_3.0_link'));

//openapi3.0链接文件
const fileTranslation=ref(t('open_api_3.0_file'));

//手动新增翻译
const manualAddTranslation=ref(t('manual_add'));


/**
 * 变量定义区域
 */
const projectForm = reactive({
  Id: undefined,
  Name: undefined,
  Desc: undefined,
  ServerProxy: undefined,
  Link: undefined,
  File: undefined,
  IsOssConfig: false,
  DataSourceName: undefined,
  DataSourceDesc: undefined,
  EndPoint: undefined,
  Bucket: undefined,
  AddMode: linkTranslation.value,
})
//获取form表单的ref对象
const projectFormRef = ref()
//表单大小
const formSize = ref('default')


const addMode = ref(linkTranslation.value);


/**
 * 表单自定义验证方法事件
 */
 const validateAddMode = (rule, value, callback) => {
    if (!addMode.value) {
        callback(new Error(formatMessage(t('input_required'), t('add_mode'))));
    } else {
        callback();
    }
}



//项目表单验证规则
const projectRules = reactive({
  Name: [
    { required: true, message: formatMessage(t('input_required'), t('project_name')), trigger: 'blur' },
  ],
  ServerProxy: [
    { required: true, message: formatMessage(t('input_required'), t('server_proxy')), trigger: 'blur' },
  ],
  addMode: [
    { validator: validateAddMode, trigger: 'blur' }
  ],
})




/**
 * 定义方法区域
 */
//设置表单值
const setFormValue = (projectInfo) => {
  projectForm.Id = projectInfo.Id;
  projectForm.Name = projectInfo.Name;
  projectForm.Desc = projectInfo.Desc;
  projectForm.ServerProxy = projectInfo.ServerProxy;
  projectForm.DataSourceName = projectInfo.DataSourceName;
  projectForm.DataSourceDesc = projectInfo.DataSourceDesc;
  projectForm.EndPoint = projectInfo.EndPoint;
  projectForm.Bucket = projectInfo.Bucket;
  projectForm.AppKey = projectInfo.AppKey;
  projectForm.AppSecret = projectInfo.AppSecret;
  projectForm.AddMode = projectInfo.addMode;
  addMode.value=getAdModeLabel(projectInfo.AddMode);
}

//提交表单
const submitForm = async (formEl) => {
  if (!formEl) return
  //表单验证
  await formEl.validate((valid, fields) => {
    if (!valid) return;
    //提交方法
    const submitFunc = projectForm.Id ? api.projectManager.updateProject : api.projectManager.addPrject;
    projectForm.AddMode = getAddModeValue();
    //成功提示语
    const successMsg = projectForm.Id ? t('update_success') : t('insert_success');
    submitFunc(projectForm).then(res => {
      const resData = res.data;
      //后台返回异常
      if (resData.Code != resCode.normal) {
        ElMessage.error(resData.Msg);
        return;
      }
      //新增则将项目添加到本地缓存
      if(!projectForm.Id)
      {
        localData.projectName.set(projectForm.Name);
      }
      ElMessage.success(successMsg);
      resetForm(projectFormRef.value);
      //触发成功事件
      emits(emitNames.saveSuccess);
    })
  })
}

//重置表单
const resetForm = (formEl) => {
  projectForm.Id = undefined;
  if (!formEl) return
  formEl.resetFields();
  addMode.value=0;
}

//获取新增模式对应的value
const getAddModeValue = () => {
  if (addMode.value == linkTranslation.value) {
    return apiAddMode.openApiLink;
  }
  if (addMode.value == fileTranslation.value) {
    return apiAddMode.openApiFile;
  }
  if (addMode.value == manualAddTranslation.value) {
    return apiAddMode.manualAdd;
  }
}

//获取新增模式对应的label
const getAdModeLabel=(val)=>{
  if (val == apiAddMode.openApiLink) {
    return linkTranslation.value;
  }
  if (val == apiAddMode.openApiFile) {
    return fileTranslation.value;
  }
  if (val == apiAddMode.manualAdd) {
    return manualAddTranslation.value;
  }
}


/**
 * 监视区域
 */
watch(() => props.projectDetail,
  (newVal) => {
    setFormValue(newVal)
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
    resetForm(projectFormRef.value);
  }
})

</script>