<template>
  <el-form ref="apiBindFormRef" :model="apiBindForm" :rules="apiBindFormRules" label-width="80px" status-icon>
    <!-- <el-row>
      <el-col :span="4">
        <el-checkbox
          v-model="apiBindForm.init"
          :label="t('first_load')"
        ></el-checkbox>
      </el-col>
      <el-col :span="4">
        <el-checkbox
          v-model="enableRepformat"
          @change="enableRepformatChange"
          :label="t('format')"
        ></el-checkbox>
      </el-col>
      <el-col :span="4">
        <el-checkbox
          v-model="enableTrackExpression"
          @change="enableTrackExpressionChange"
          :label="t('track_expression')"
        ></el-checkbox>
      </el-col>
    </el-row> -->
    <div class="api-select">
      <el-checkbox v-model="apiBindForm.init" :label="t('first_load')"></el-checkbox>
      <el-checkbox v-model="enableRepformat" @change="enableRepformatChange" :label="t('format')"></el-checkbox>
      <el-checkbox v-model="enableTrackExpression" @change="enableTrackExpressionChange"
        :label="t('track_expression')"></el-checkbox>
    </div>
    <el-tabs type="border-card" v-model="activeTabName">
      <el-tab-pane :label="t('req_info')" :name="reqInfoName">
        <el-form-item :label="t('req_method')">
          <el-tag :type="tagType">{{
            !apiBindForm.method || apiBindForm.method === ""
              ? "—"
              : apiBindForm.method
          }}</el-tag>
        </el-form-item>
        <el-form-item :label="t('req_url')" prop="url">
          <!-- <el-input v-model="apiBindForm.url"></el-input> -->
          <el-select v-model="chooseApi" :placeholder="t('please_choose_api')" filterable clearable @change="changeUrl">
            <el-option v-for="item in apiDatas" :key="item.value" :label="item.label" :value="item.value">
              <span style="float: left">{{ item.method }}</span>
              <span style="margin-left: 20px; float: left">{{ item.url }}</span>
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item :label="t('req_params')" prop="reqData">
          <XCodeMirror v-model="apiBindForm.reqData" :style="{ height: '300px', width: '100%' }"></XCodeMirror>
        </el-form-item>
      </el-tab-pane>
      <el-tab-pane :label="t('rep_format')" v-if="enableRepformat" :name="repFormatName">
        <el-form-item :label="t('format')" prop="repFormat" v-if="enableRepformat">
          <XCodeMirror v-model="apiBindForm.repFormat" :style="{ height: '300px', width: '100%' }"></XCodeMirror>
        </el-form-item>
      </el-tab-pane>
      <el-tab-pane :label="t('track_expression')" v-if="enableTrackExpression" :name="trackExpressionName">
        <el-form-item :label="t('expression')" prop="trackExpression" v-if="enableTrackExpression">
          <XFormulaEditor v-model="apiBindForm.trackExpression"></XFormulaEditor>
        </el-form-item>
      </el-tab-pane>
    </el-tabs>
    <el-row> &nbsp; </el-row>
    <el-form-item v-show="props.isShowButton">
      <el-button type="primary" @click="submitForm(apiBindFormRef)">
        {{ t("f_ok") }}
      </el-button>
      <el-button @click="cancel">{{ t("reset") }}</el-button>
    </el-form-item>
  </el-form>
</template>
<script setup>
import { ref, reactive, onMounted, watch, computed, inject } from "vue";
import { useI18n } from "vue-i18n";
import XCodeMirror from "../../../XCodeMirror.vue";
import XFormulaEditor from "../../../XFormulaEditor.vue";
import { ElMessage } from "element-plus";
import { Hooks, Utils } from "@lcp/xrenderer";

const { WidgetSwaggerApi } = Hooks;
const { request } = Utils;
/**
 * 定义变量区域
 */

//获取翻译方法
const { t } = useI18n();

const saveSuccess = "saveSuccess";

//定义属性
const props = defineProps({
  modelValue: {
    type: Object,
  },
  apiDatas: {
    type: Array,
    default: () => [],
  },
  isShowButton: {
    type: Boolean,
    default: true,
  },
});

const swaggerApi = WidgetSwaggerApi.useSwaggerApi(); //获得注入的api
console.log(swaggerApi, "swaggerApi");

//获取表单对象ref
const apiBindFormRef = ref();

//表单对象
const apiBindForm = ref({});

//model事件名称
const eventName = "update:modelValue";

//定义事件
const emits = defineEmits([eventName, saveSuccess, "deleteProp"]);

//历史数据
const histData = ref(undefined);

//接口数据
const apiDatas = ref([]);

//选择的接口
const chooseApi = ref(undefined);

//是否格式化响应
const enableRepformat = ref(false);

//是否追踪表达式
const enableTrackExpression = ref(false);

const reqInfoName = "reqInfo";
const repFormatName = "reqFormat";
const trackExpressionName = "trackExpression";

const activeTabName = ref(reqInfoName);

//表单验证规则
const apiBindFormRules = reactive({
  ApiGroupId: [
    {
      required: true,
      message: t("input_required", [t("api_group")]),
      trigger: "blur",
    },
  ],
  ApiId: [
    {
      required: true,
      message: t("input_required", [t("api")]),
      trigger: "blur",
    },
  ],
  url: [
    {
      required: true,
      message: t("input_required", [t("req_url")]),
      trigger: "blur",
    },
  ],
  repFormat: [
    {
      required: true,
      message: t("input_required", [t("format")]),
      trigger: "blur",
    },
  ],
  trackExpression: [
    {
      required: true,
      message: t("input_required", [t("expression")]),
      trigger: "blur",
    },
  ],
});

//请求计算属性
const tagType = computed(() => {
  const method = apiBindForm.value.method;
  if (method === "get") {
    return undefined;
  }
  if (method === "post") {
    return "success";
  }
  if (method === "put") {
    return "warning";
  }
  if (method === "delete") {
    return "danger";
  }
  return "info";
});

/**
 * 定义方法区域
 */
//提交表单
const submitForm = async (formEl) => {
  return await formEl.validate((valid, fields) => {
    if (!valid) {
      if (fields.url) {
        activeTabName.value = reqInfoName;
        return false;
      }
      if (fields.repFormat) {
        activeTabName.value = repFormatName;
        return false;
      }
      if (fields.trackExpression) {
        activeTabName.value = trackExpressionName;
        return false;
      }
      return false;
    }
    apiBindForm.value.atype = "restful";
    const emitModelValue = { ...apiBindForm.value };
    if (emitModelValue.reqData && emitModelValue.reqData !== "") {
      if (!isJson(emitModelValue.reqData)) {
        ElMessage.error("请求参数不能转换为JSON格式");
        return;
      }
      if (emitModelValue.repFormat && !isJson(emitModelValue.repFormat)) {
        ElMessage.error("格式化内容不能转换为JSON格式");
        return;
      }
      emitModelValue.reqData = JSON.parse(emitModelValue.reqData);
      if (emitModelValue.repFormat) {
        emitModelValue.repFormat = JSON.parse(emitModelValue.repFormat);
      }
    }

    emits(eventName, emitModelValue);
    //触发成功事件
    emits(saveSuccess);

    return true;
  });
};
//取消
const cancel = () => {
  //清除表单验证
  apiBindFormRef.value.clearValidate();
  apiBindForm.value = { ...histData.value };
  chooseApi.value = getReqIdentity(histData.value.method, histData.value.url);
};

//设置默认值
const setDefaultValue = () => {
  if (!apiBindForm.value?.method) {
    apiBindForm.value.method = "";
  }
};

//获取接口数据
const getApiDatas = () => {
  let reqUrl = swaggerApi;
  //注入项目参数
  const projectId = inject("lcp_projectId");
  console.log("-------注入的项目编号", projectId);
  if (projectId) {
    if (reqUrl.indexOf("?") != -1) {
      reqUrl += "&projectId=" + projectId;
    } else {
      reqUrl += "?projectId=" + projectId;
    }
    console.log("-------reqUrl", reqUrl);
  }
  request({
    method: "get",
    url: reqUrl,
  }).then(async (res) => {
    if (!res) {
      ElMessage.error("获取接口失败");
    }
    apiDatas.value = res.map((m) => {
      const optionValue = getReqIdentity(m.ReqMethod, m.Path);
      return {
        label: m.Path,
        value: optionValue,
        method: m.ReqMethod,
        url: m.Path,
        reqData: m.ReqParams,
      };
    });
  });
};

//获取请求标识
const getReqIdentity = (method, url) => {
  if (!method && !url) {
    return "";
  }
  return (method ?? "get") + "@" + url;
};

//改变路径
const changeUrl = (val) => {
  //通过选择的值找到接口信息
  const apiInfo = apiDatas.value.find(
    (w) => getReqIdentity(w.method, w.url) == val
  );
  if (apiInfo) {
    apiBindForm.value.method = apiInfo.method;
    apiBindForm.value.reqData = JSON.stringify(
      JSON.parse(apiInfo.reqData),
      null,
      2
    );
    apiBindForm.value.url = apiInfo.url;
  } else {
    apiBindForm.value.method = null;
    apiBindForm.value.reqData = null
    apiBindForm.value.url = null;
  }
};

//是否是json判断
const isJson = (str) => {
  if (typeof str != "string") {
    // 1、传入值必须是 字符串
    return false;
  }
  try {
    let obj = JSON.parse(str); // 2、仅仅通过 JSON.parse(str)，不能完全检验一个字符串是JSON格式的字符串
    if (typeof obj == "object" && obj)
      //3、还必须是 object 类型
      return true;
    else return false;
  } catch (e) {
    return false;
  }
};

//将json内容转字符串
const transString = (propName) => {
  if (!props.modelValue) {
    return;
  }
  const propData = props.modelValue[propName];
  if (propData) {
    apiBindForm.value[propName] = JSON.stringify(propData, null, 2);
  }
};
//初始化数据
const initData = (data) => {
  apiBindForm.value = { ...data };
  if (apiBindForm.value.repFormat) {
    enableRepformat.value = true;
  }
  if (apiBindForm.value.trackExpression) {
    enableTrackExpression.value = true;
  }
  transString("reqData");
  transString("repFormat");
  setDefaultValue();
  histData.value = { ...apiBindForm.value };
  chooseApi.value = getReqIdentity(histData.value.method, histData.value.url);
};

//手动触发提交
const manualSubmit = async () => {
  return await submitForm(apiBindFormRef.value);
};

//是否响应格式化改变
const enableRepformatChange = (val) => {
  if (val) {
    activeTabName.value = repFormatName;
    apiBindForm.value.repFormat = "{}";
    return;
  }
  activeTabName.value = reqInfoName;
  delete apiBindForm.value.repFormat;
};

//是否追踪表达式
const enableTrackExpressionChange = (val) => {
  if (val) {
    activeTabName.value = trackExpressionName;
    apiBindForm.value.trackExpression = "{}";
    return;
  }
  activeTabName.value = reqInfoName;
  delete apiBindForm.value.trackExpression;
};

/**
 * 生命周期定义区域
 */
onMounted(() => {
  getApiDatas();
  initData(props.modelValue);
});

/**
 * 监视定义区域
 */
watch(
  () => props.modelValue,
  (newValue, oldValue) => {
    initData(newValue);
  },
  {
    deep: true,
  }
);

/**
 * 暴露方法对象
 */
defineExpose({
  cancel,
  manualSubmit,
});
</script>
<style scoped lang="scss">
.api-select {
  flex-wrap: wrap;
  display: flex;
  align-items: center;
  margin-bottom: 16px;
}
</style>
