<template>
  <vxe-form
    ref="refCompForm"
    style="width: 400px"
    title-width="160px"
    title-align="right"
    :data="searchForm"
    :rules="validFormRules"
  >
    <vxe-form-item
      :span="24"
      :title="t('tb_bpm_process')"
      field="BPM_PROC_TL_ID"
    >
      <el-cascader
        style="width: 100%"
        v-model="searchForm.BPM_PROC_TL_ID"
        clearable
        :emitPath="false"
        :show-all-levels="false"
        :options="templateList"
        :placeholder="t('tg_placeholder')"
        @change="handleCascaderChange"
      >
      </el-cascader>
    </vxe-form-item>
    <vxe-form-item :span="24" :title="t('approve_type')" field="APPROVE_TYPE">
      <el-select
        v-model="searchForm.APPROVE_TYPE"
        clearable
        :placeholder="t('tg_placeholder')"
      >
        <el-option value="Recipe" :label="t('recipe')"></el-option>
        <el-option value="EWI" label="EWI"></el-option>
        <el-option value="AlarmRepeat" :label="t('alarm_repeat')"></el-option>
      </el-select>
    </vxe-form-item>
    <vxe-form-item :span="24" :title="t('FactoryId')" field="FAC_ID">
      <el-select v-model="searchForm.FAC_ID" :placeholder="t('tg_placeholder')">
        <el-option
          :label="item"
          :value="item"
          :key="item"
          v-for="item in factoryList"
        />
      </el-select>
    </vxe-form-item>
    <vxe-form-item :span="24" :title="t('tb_eqp_type_kind')" field="EQP_TYPE">
      <el-select
        v-model="searchForm.EQP_TYPE"
        :placeholder="t('tg_placeholder')"
        @change="eqpTypeChange"
      >
        <el-option
          :key="item"
          :label="item"
          :value="item"
          v-for="item in eqpTypeList"
        />
      </el-select>
    </vxe-form-item>
    <vxe-form-item :span="24" :title="t('tb_addeqp_modelid')" field="MODEL_ID">
      <el-select
        v-model="searchForm.MODEL_ID"
        :placeholder="t('tg_placeholder')"
        clearable
      >
        <el-option key="ALL" value="ALL" label="ALL"></el-option>
        <el-option
          v-for="(item, index) in eqpModelList"
          :key="index"
          :value="item.value"
          :label="item.label"
        >
        </el-option>
      </el-select>
    </vxe-form-item>
  </vxe-form>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import CNotification from "@/widgets/__notification/index.js";

const { I18n } = Hooks;
const { request } = Utils;

const { t } = I18n.useTranslate();
const refCompForm = ref(null);
const eqpModelList = ref([]);
const factoryList = ref([]);
const eqpTypeList = ref([]);
const templateList = ref([]);
const searchForm = ref({
  BPM_PROC_TL_ID: "",
  EQP_TYPE: "",
  MODEL_ID: "",
  FAC_ID: "",
  APPROVE_TYPE: "",
});
const validFormRules = {
  BPM_PROC_TL_ID: [{ required: true, message: t("a_selectEmpty") }],
  EQP_TYPE: [{ required: true, message: t("a_selectEmpty") }],
  MODEL_ID: [{ required: true, message: t("a_selectEmpty") }],
  FAC_ID: [{ required: true, message: t("a_selectEmpty") }],
  APPROVE_TYPE: [{ required: true, message: t("a_selectEmpty") }],
};
//defineEmits
const emits = defineEmits(["compCommit"]);

onMounted(() => {
  //初始化下拉框
  initComboBpmProcess();
  getFactory();
  getEqpType();
});

const getFactory = async () => {
  const { data: { list = [] } = {} } =
    (await request({
      method: "get",
      url: "/api/Common/GetFactory",
    })) || {};
  factoryList.value = list;
};
const getEqpType = async (page) => {
  const { data = [] } =
    (await request({
      method: "get",
      url: "/api/EqpManagement/GetAllEqpStation",
    })) || [];
  eqpTypeList.value = data.map((v) => v.ENUM_VAL);
};
//初始化设备型号
const initComboEqpModel = () => {
  request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpModel",
    reqData: {
      eqpType: searchForm.value.EQP_TYPE,
    },
  }).then((res) => {
    // eqpModelList.value = res.map((m) => {
    eqpModelList.value = res.data.records.map((m) => {
      return {
        id: m.MODEL_ID,
        value: m.MODEL_ID,
        label: m.MODEL_ID,
      };
    });
  });
};

const copyTrees = (source, target, how) => {
  for (const s of source) {
    //处理s节点
    const t = how(s);
    target.push(t);
    if (s.children?.length) {
      t.children = [];
      copyTrees(s.children, t.children, how);
    }
  }
};

const initComboBpmProcess = () => {
  request({
    method: "get",
    url: "/api/Bpm/GetProcessKindCombList",
    reqData: { isShowAll: false },
  }).then((res) => {
    //原始森林
    const sourceTrees = JSON.parse(res.data);
    //目标森林
    const targetTrees = [];
    //调用
    copyTrees(sourceTrees, targetTrees, (s) => {
      return {
        label: s.label,
        value: s.id,
      };
    });
    templateList.value = targetTrees;
  });
};
const handleCascaderChange = (value) => {
  if (Array.isArray(value)) {
    // 只获取叶子节点的 value 值
    searchForm.value.BPM_PROC_TL_ID = value[value.length - 1];
  } else {
    searchForm.value.BPM_PROC_TL_ID = value;
  }
};
const eqpTypeChange = () => {
  searchForm.value.MODEL_ID = undefined;
  if (searchForm.value.EQP_TYPE) {
    initComboEqpModel();
  } else {
    eqpModelList.value = [];
  }
};

const compFormSubmit = async () => {
  let validateFlag = false;
  await refCompForm.value
    .validate((errMap) => {
      if (errMap) {
        validateFlag = false;
        CNotification.openFailed(t("msg_verification_failed"));
      } else {
        validateFlag = true;
        console.log("选中BPM模板数据：" + JSON.stringify(searchForm.value));
        emits("compCommit", searchForm.value);
      }
    })
    .catch((errMap) => errMap);
  return validateFlag;
};
defineExpose({ compFormSubmit });
</script>

<style lang="scss" scoped></style>
