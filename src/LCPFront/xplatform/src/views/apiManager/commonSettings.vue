<template>
    <el-container>
        <el-header>
            <div
                style="padding-bottom: 5px;color: white; background-color: #3c4154;height: 48px;line-height: 48px;padding-left:10px;display: flex; justify-content: space-between;">
                <div style="margin-right: 10px;">
                    <el-select v-model="settingsFrom.ApiGroupId" @change="getCommonSettings">
                        <el-option v-for="(item, index) in apiGroupDatas" :key="index" :label="item.Label"
                            :value="item.Value"></el-option>
                    </el-select>
                </div>

            </div>
        </el-header>
        <el-main style="background-color: #292d3d;color:white">
            <div style="padding-top: 10px;">
                <el-form ref="settingsFromRef" :model="settingsFrom" :rules="settingsRules" label-width="90px"
                    :size="formSize" status-icon>
                    <el-divider content-position="left">Requests</el-divider>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item :label="$t('user_name')" prop="UserId">
                                <el-input v-model="settingsFrom.UserId"
                                    :placeholder="formatMessage($t('input_place_holder'), $t('user_name'))"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item :label="$t('password')" prop="Password">
                                <el-input v-model="settingsFrom.Password"
                                    :placeholder="formatMessage($t('input_place_holder'), $t('password'))"
                                    type="password"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            &nbsp;
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="AppKey" prop="AppKey">
                                <el-input v-model="settingsFrom.AppKey"
                                    :placeholder="formatMessage($t('input_place_holder'), 'AppKey')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="AppSecret" prop="AppSecret">
                                <el-input v-model="settingsFrom.AppSecret"
                                    :placeholder="formatMessage($t('input_place_holder'), 'AppSecret')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item>
                                <el-button @click="getToken" style="background-color: #3c4153;color:#b9c1d0;border:none;">{{
                                    $t('verification') }}</el-button>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-form-item :label="$t('req_url')" prop="ReqUrl">
                        <el-input ref="reqUrlRef" v-model="settingsFrom.ReqUrl"
                            :placeholder="formatMessage($t('input_place_holder'), $t('req_url'))"></el-input>
                    </el-form-item>
                    <el-form-item :label="$t('req_headers')" prop="ReqHeaders">
                        <!-- <codemirror v-model="settingsFrom.ReqHeaders" :extensions="extensions" :indent-with-tab="true"
                            :style="codemirrorStyle" :tab-size="2"></codemirror> -->
                    </el-form-item>
                    <el-divider content-position="left">MINIO</el-divider>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="EndPoint" prop="MinioEndPoint">
                                <el-input v-model="settingsFrom.MinioEndPoint"
                                    :placeholder="formatMessage($t('input_place_holder'), 'EndPoint')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="Port" prop="MinioPort">
                                <el-input v-model="settingsFrom.MinioPort"
                                    :placeholder="formatMessage($t('input_place_holder'), 'Port')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            &nbsp;
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="AccessKey" prop="MinioAccessKey">
                                <el-input v-model="settingsFrom.MinioAccessKey"
                                    :placeholder="formatMessage($t('input_place_holder'), 'AccessKey')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="SecretKey" prop="MinioSecretKey">
                                <el-input v-model="settingsFrom.MinioSecretKey"
                                    :placeholder="formatMessage($t('input_place_holder'), 'SecretKey')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            &nbsp;
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="Bucket" prop="MinioBucket">
                                <el-input v-model="settingsFrom.MinioBucket"
                                    :placeholder="formatMessage($t('input_place_holder'), 'Bucket')" type="password"
                                    show-password></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            &nbsp;
                        </el-col>
                        <el-col :span="8">
                            &nbsp;
                        </el-col>
                    </el-row>
                </el-form>
            </div>
            <div>
                <el-button type="primary" class="floating-button" circle :icon="Document"
                    @click="submitForm(settingsFromRef)"></el-button>
            </div>
        </el-main>
    </el-container>
</template>
<script setup>
import { reactive, ref, watch, onMounted, computed } from 'vue'
import { useI18n } from 'vue-i18n';
import api from '../../apis';
import { resCode, formatMessage } from '@/common'
import { ElMessage } from 'element-plus';
import {
    Document
} from '@element-plus/icons-vue'
import { Codemirror } from 'vue-codemirror'
// import { http } from "codemirror-lang-http";
import { oneDark } from '@codemirror/theme-one-dark'

//获取翻译方法
const { t } = useI18n();
const reqUrlRef = ref();

/**
 * 生命周期方法
 */
onMounted(() => {
    codemirrorStyle.width = reqUrlRef.value.$el.offsetWidth + 'px';
});


/**
 * 属性定义区域
 */
//接口详情
const props = defineProps({
    projectId: {
        type: String,
    }
})



/**
* 变量定义区域
*/
//settingsFrom对象
const settingsFrom = reactive({
    ProjectId: undefined,
    ApiGroupId: 'ALL',
    AppKey: undefined,
    AppSecret: undefined,
    UserId: undefined,
    Password: undefined,
    ReqUrl: undefined,
    ReqHeaders: `Accept: application/json, text/plain, */*\nAccept-Encoding: gzip, deflate \nAccept-Language: zh-CN,zh;q=0.9,en;q=0.8,en-GB;q=0.7,en-US;q=0.6 \nConnection: keep-alive \nContent-Type: application/json;charset=UTF-8`,
    MinioEndPoint: undefined,
    MinioPort: undefined,
    MinioAccessKey: undefined,
    MinioSecretKey: undefined,
    MinioBucket:undefined,
})
//获取form表单的ref对象
const settingsFromRef = ref()
//表单大小
const formSize = ref('default')

//项目表单验证规则
const settingsRules = reactive({
    UserId: [
        { required: true, message: formatMessage(t('input_required'), t('user_name')), trigger: 'blur' },
    ],
    Password: [
        { required: true, message: formatMessage(t('input_required'), t('password')), trigger: 'blur' },
    ],
    ReqUrl: [
        { required: true, message: formatMessage(t('input_required'), t('req_url')), trigger: 'blur' },
    ],
    ReqHeaders: [
        { required: true, message: formatMessage(t('input_required'), t('req_headers')), trigger: 'blur' },
    ]
});
//codemirror扩展
// const extensions = [http(), oneDark]
//codemirror样式
const codemirrorStyle = reactive({
    height: '200px',
    width: '0px'
})

//接口组数据
const apiGroupDatas = ref([{
    Label: '全部',
    Value: 'ALL',
}]);

/**
 * 定义方法区域
 */
//验证并获取token
const getToken = () => {
    //判断是否选择了项目
    if (!props.projectId) {
        ElMessage.warning(t('please_choose_project'));
        return;
    }
    //先单独验证用户名和密码是否都填了
    const fieldsToValidate = ['UserId', 'Password', 'ReqUrl']; // 指定要验证的字段
    settingsFromRef.value.validateField(fieldsToValidate, (valid) => {
        if (valid) {
            api.apiManager.getToken({
                ...settingsFrom
            }).then(res => {
                //本系统结果返回
                const resData = res.data;
                //后台返回异常
                if (resData.Code != resCode.normal) {
                    ElMessage.error(resData.Msg);
                    return;
                }
                const regexPattern = /Authorization:Bearer .*/g;
                //判断是否已经存在token如果存在则截取替换
                const isMatch = regexPattern.test(settingsFrom.ReqHeaders);
                if (isMatch) {
                    settingsFrom.ReqHeaders.replace(regexPattern, 'Authorization:Bearer ' + resData.Data.Token);
                }
                else {
                    settingsFrom.ReqHeaders = settingsFrom.ReqHeaders + '\nAuthorization:Bearer ' + resData.Data.Token + '\n';
                }
            });
        } else {

        }
    });

}

//设置表单值
const setFormValue = (settingsInfo) => {
    settingsFrom.ProjectId = settingsInfo.ProjectId;
    settingsFrom.UserId = settingsInfo.UserId;
    settingsFrom.AppKey = settingsInfo.AppKey;
    settingsFrom.AppSecret = settingsInfo.AppSecret;
    settingsFrom.Password = settingsInfo.Password;
    settingsFrom.ReqUrl = settingsInfo.ReqUrl;
    settingsFrom.ReqHeaders = settingsInfo.ReqHeaders;
    settingsFrom.MinioEndPoint=settingsInfo.MinioEndPoint;
    settingsFrom.MinioPort=settingsInfo.MinioPort;
    settingsFrom.MinioAccessKey=settingsInfo.MinioAccessKey;
    settingsFrom.MinioSecretKey=settingsInfo.MinioSecretKey;
    settingsFrom.MinioBucket=settingsInfo.MinioBucket;
}

//提交表单
const submitForm = async (formEl) => {
    //判断是否选择了项目
    if (!props.projectId) {
        ElMessage.warning(t('please_choose_project'));
        return;
    }
    if (!formEl) return
    //表单验证
    await formEl.validate((valid, fields) => {
        if (!valid) return;
        api.apiManager.saveCommonSettings(settingsFrom).then(res => {
            const resData = res.data;
            //后台返回异常
            if (resData.Code != resCode.normal) {
                ElMessage.error(resData.Msg);
                return;
            }
            ElMessage.success(t('save_success'));
        })
    })
}

//获取接口组选项
const getApiGroupDatas = () => {
    if (!settingsFrom.ProjectId) {
        return;
    }
    api.apiManager.getApiGroupOptions({ projectId: settingsFrom.ProjectId })
        .then(res => {
            const resData = res.data;
            //后台返回异常
            if (resData.Code != resCode.normal) {
                ElMessage.error(resData.Msg);
                return;
            }
            apiGroupDatas.value = resData.Data;
            //新增全部选项
            apiGroupDatas.value.push({
                Label: '全部',
                Value: 'ALL',
            })
        })
}

const getCommonSettings = () => {
    //获取设置信息
    api.apiManager.getCommonSettings({
        projectId: settingsFrom.ProjectId,
        apiGroupId: settingsFrom.ApiGroupId
    }).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            //重置表单
            settingsFromRef.value.resetFields();
            ElMessage.error(resData.Msg);
            return;
        }
        setFormValue(resData.Data);
    });
}

/**
 * 监视区域
 */
watch(() => props.projectId,
    (newVal) => {
        settingsFrom.ProjectId = newVal;
        getApiGroupDatas();
        getCommonSettings();
    }
)

/**
* 定义暴露对象
* 
*/

defineExpose({
    getApiGroupDatas
})


</script>
<style scoped type="scss">
.el-form {
    padding-right: 20px;
}

.floating-button {
    position: fixed;
    right: 50px;
    bottom: 100px;
    z-index: 988;
}

:deep(.el-divider__text) {
    background-color: rgb(41, 45, 61) !important;
    color: #b1b9c7;
}

.el-divider--horizontal {
    border-top: 1px #b1b9c7 var(--el-border-style)
}

:deep(.el-input__wrapper) {
    background-color: #3c4153;
    box-shadow: none;

}

:deep(.el-form-item__label) {
    color: #b1b9c7;
}

:deep(.el-input__inner) {
    color: #b1b9c7;
}

:deep(.ͼo) {
    background-color: #3c4153;
}

:deep(.ͼo .cm-gutters) {
    background-color: #3c4153;
}

:deep(.ͼo .cm-activeLineGutter) {
    background-color: #3c4153;
}</style>