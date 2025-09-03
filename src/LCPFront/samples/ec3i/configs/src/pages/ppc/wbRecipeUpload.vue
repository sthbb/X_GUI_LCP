<script setup>
import { defineProps, reactive, ref, watch, onMounted } from "vue";
import CNotification from "@/widgets/__notification/index.js";
import { Utils } from "@lcp/xrenderer";
import CusTable from "./component/CusTable.vue";
import {
  recipeListData as initRecipeListData,
  recipeUploadRules,
  toast,
  confirm,
} from "./utils/initData.js";
import { numAdd, numSubtract } from "./utils/utils.js";
import { Registers } from "@lcp/xwidgets";
const { request } = Utils;
const { FormItemRegister } = Registers;
const props = defineProps({});
const { t } = FormItemRegister.registFormItem({}, props);
const getRules = () => {
  for (let [key, value] of Object.entries(recipeUploadRules)) {
    recipeUploadRules[key] = [{ ...value[0], message: t(value[0].message) }];
  }
  return recipeUploadRules;
};
const recipeListData = ref(initRecipeListData);
const rules = reactive(getRules());
const ruleFormRef = ref(null);
let tableList = ref([]);
const form = reactive({
  eqpType: "",
  modelId: "",
  areaId: "",
  prodType: "P",
  eqpId: "",
  forWb: false,
  recipeId: "",
  isUpload: false,
  subOrSup: "sub",
  remark: "",
  fileList: [],
});
const getEqpType = async () => {
  const { data } = await request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpStation",
    reqData: {},
  });
  eqpTypes.value = data || [];
};
const getEqpModel = async () => {
  const { data = {} } = await request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpModel",
    reqData: { eqpType: form.eqpType },
  });
  modelIds.value = data.records || [];
};
const getAreas = async () => {
  const { data } = await request({
    method: "get",
    url: "/api/Ppc/GetEqpAllAreaList",
    reqData: {},
  });
  areas.value = data.records || [];
};
const getProdTypes = async () => {
  const { data } = await request({
    method: "get",
    url: "/api/EqpManagement/GetProdTypeList",
    reqData: {},
  });
  prodTypes.value = data.list || [];
};
const getEpqIds = async () => {
  const { data = [] } = await request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpInfo",
    reqData: { eqpType: form.eqpType, eqpModel: form.modelId },
  });
  epqIds.value = data.records || [];
};
let eqpTypes = ref([]);
let areas = ref([]);
let prodTypes = ref([]);
let modelIds = ref([]);
let epqIds = ref([]);
onMounted(() => {
  getAreas();
  getEqpType();
  getProdTypes();
});
//表单校验
const formValid = async () => {
  return await ruleFormRef.value.validate((valid) => valid);
};
//文件大小检验
const beforeUpload = (file) => {
  const maxSize = 2 * 1024 * 1024; //2M之内
  if (file.size > maxSize) {
    toast(t("wb_tip"));
    form.fileList = [];
  }
};
// 文件超出限制
const handelExceed = () => {
  toast(t("wb_tip_file"));
  return false;
};
// 获取配方状态
const getRecipeState = async () => {
  return await request({
    method: "post",
    url: "/api/Recipe/GetRecipeDraftList",
    reqData: {
      EQP_ID: "ALL",
      MODEL_ID: form.modelId,
      PROD_TYPE: form.prodType,
      RECIPE_ID: form.recipeId,
    },
  });
};
//母程序上传时候的3次提示
const supApproveTip = async () => {
  let isOk = false;
  isOk = await tipConfirm("alert_recipe_upload_011"); // 母程序已审核通过，继续上传，可能会影响其它机台正常改机，确定上传吗
  isOk = isOk && (await tipConfirm("alert_recipe_upload_012")); // 再次警告：继续上传，可能会影响其它机台正常改机，确定上传吗
  isOk = isOk && (await tipConfirm("alert_recipe_upload_013")); // 最终警告：确定上传吗
  return isOk;
};
//校验字母程序
const validateSubOrSup = async () => {
  let checkObj = { isOk: false, msg: t("alert_recipe_upload_020") };
  const { data: res } = await getRecipeState();
  if (!res.IsOk) {
    return;
  }
  const hasRecipeApprove = res.list.length > 0; // 判断是否有母程序为审核状态
  const isSub = form.subOrSup === "sub";
  if (hasRecipeApprove) {
    // 有审批逻辑
    const recipeState = res.list[0].RECIPE_STATE;
    // 是子程序时, 若母程序未审核通过，则不可上传子程序
    // 是母程序时, 若程序正在审核中, 不可重复上传母程序
    // if (
    //   (isSub && recipeState !== "Y") ||
    //   (!isSub && recipeState !== "N" && recipeState !== "Y")
    // ) {
    //   isSub
    //     ? toast(t("alert_recipe_upload_009"))
    //     : toast(t("alert_recipe_upload_010"));
    //   return;
    // }
    if (recipeState != "Y" && isSub) {
      //"最新版本的母程序审核未通过,不可上传子程序!\r\n如需上传,需将此程序审核通过,母程序状态：" + recipeDraft.RECIPE_STATE+",版本："+recipeDraft.RECIPE_VER
      checkObj.msg = t("alert_recipe_upload_009");
      return checkObj;
    }

    if (recipeState != "N" && recipeState != "Y" && isSub) {
      //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
      checkObj.msg = t("alert_recipe_upload_010");
      return checkObj;
    }
    if (isSub) {
      checkObj.isOk = isSub && (await tipConfirm("alert_recipe_upload_017")); // 子程序上传
    } else {
      checkObj.isOk = !isSub && (await supApproveTip()); // 母程序上传需要再三警告
    }
  } else {
    // 无审批逻辑
    // 母程序未上传过,不可上传子程序 上传过了就确认上传程序操作
    checkObj.isOk = isSub
      ? toast(t("alert_recipe_upload_008"))
      : await tipConfirm("alert_recipe_upload_017");
  }
  return checkObj;
};
//提示确认框
const tipConfirm = async (tip) => {
  const res = await confirm(
    t(tip),
    t("notice"),
    t("login_button_confirm"),
    t("btn_cancel")
  );
  return res === "confirm";
};
//锁参数范围上传接口
const lockWbParam = async (uploadData, tableData) => {
  return await request({
    method: "post",
    url: "/api/Ppc/LockWbParam",
    reqData: { uploadData, tableData },
  });
};
// 上传接口
const postWbUpload = async () => {
  const res = await request({
    method: "post",
    url: "/api/Ppc/WbUpload",
    reqData: {
      MODEL_ID: form.modelId,
      EQP_ID: form.eqpId,
      AREA_ID: form.areaId,
      RECIPE_ID: form.recipeId,
      PROD_TYPE: form.prodType,
      REMARK: form.remark,
      UPLOAD_MOTHER_RECIPE: form.subOrSup === "sup" ? "true" : "false",
    },
  });
  if (!res.data.IsOk) {
    CNotification.openWarning(res.data.Msg);
    return;
  }
  CNotification.openSuccess(res.data.Msg);
};
const wbOfflineUpload = async () => {
  const res = await request({
    method: "post",
    url: "/api/Ppc/WbOfflineUpload",
    reqData: {
      recipeId: form.recipeId,
      modelId: form.modelId,
      // areaId:form.areaId,
      eqpId: form.subOrSup === "sup" ? "ALL" : form.eqpId,
      prodType: form.prodType,
      file: form.fileList[0].raw,
      // remark:form.remark
    },
    file: true,
  });
  if (!res.data.IsOk) {
    CNotification.openWarning(res.data.Msg);
    return;
  }
  CNotification.openSuccess(res.data.Msg);
};
//获取配方参数接口
const getWbRecipeDataList = async () => {
  return await request({
    method: "post",
    url: "/api/Ppc/GetWbRecipeData",
    reqData: {
      file: form.isUpload ? form.fileList[0].raw : "",
      isUploadFile: form.isUpload ? "Y" : "N",
      modelId: form.modelId,
      eqpId: form.subOrSup === "sup" ? "ALL" : form.eqpId,
      recipeId: form.recipeId,
      prodType: form.prodType,
    },
    file: true,
  });
};
// 获取配方类型
const getRecipeModelEnumList = async () => {
  return await request({
    method: "get",
    url: "/api/Ppc/GetRecipeModelEnumList",
    reqData: { modelId: form.modelId },
  });
};
// 获取配方所有参数
const getAllRecipeParamList = async () => {
  return await request({
    method: "get",
    url: "/api/Ppc/GetRecipeParamList",
    reqData: {},
  });
};
//重组表格数据
const getTableList = (pageData = {}) => {
  recipeListData.value = { ...recipeListData.value, pag: pageData };
  let page = recipeListData.value.page;
  page.total = tableList.value.length;
  recipeListData.value.data = tableList.value.slice(
    (page.pageCurrent - 1) * page.pageSize,
    page.pageCurrent * page.pageSize
  );
};
//获取配方参数
const getWbRecipeData = async () => {
  if (form.isUpload && form.fileList.length === 0) {
    toast(t("msg_recipe_data_invalid"));
    return;
  }
  const { data: res } = await getWbRecipeDataList();
  const _Dicts = res?.Dict?.PARAMETER || [];
  if (_Dicts.length === 0) {
    toast(t("Not_Find_Data"));
    return;
  }
  const { data: modelRes } = await getRecipeModelEnumList();
  if (!modelRes.IsOk) {
    toast(t(modelRes.Msg));
    return;
  }
  const { data: result } = await getAllRecipeParamList();
  let list = [];
  _Dicts.forEach((dict) => {
    const findItem = result.List.find(
      (resultItem) => resultItem.PARA_NAME == dict.PARAMETER_NAME
    );
    if (findItem) {
      const paramMode = findItem["PARA_MODE"] || "";
      let min = dict.MIN || 0;
      let max = dict.max || (0).toString().trim().toLowerCase();
      switch (paramMode) {
        case "range_fixed":
          min = numSubtract(dict.VALUE, modelRes.List[0].label ?? "");
          max = numAdd(dict.VALUE, modelRes.List[0].label ?? "");
          break;
        case "range_percent":
          min = numSubtract(dict.VALUE, modeRes.Dict[0].label || "");
          max = numAdd(dict.VALUE, modeRes.Dict[0].label ?? "");
          break;
      }
      list.push({
        PARA_ID: findItem.PARA_ID,
        PARA_ATTR: findItem.PARA_ATTR,
        PRIORITY: findItem.PRIORITY,
        PARA_GROUP: dict.PARAMETER_GROUP_ID,
        PARA_NAME: dict.PARAMETER_NAME,
        PARA_MODE: findItem.PARA_MODE,
        TARGET: dict.VALUE,
        UPPER_LIMIT: max,
        LOWER_LIMIT: min,
        PARA_UNITS: dict.UNITS,
        PARA_TYPE: dict.PARAMETER_TYPE,
      });
    }
  });
  tableList.value = list;
  getTableList();
};
//配方上传
const wbUpload = async () => {
  const isEnableUploadObj = await validateSubOrSup();
  if (!isEnableUploadObj.isOk) {
    CNotification.openWarning(isEnableUploadObj.msg);
    return;
  }
  form.isUpload &&
    (form.fileList.length === 0
      ? toast(t("msg_recipe_data_invalid"))
      : wbOfflineUpload());
  !form.isUpload && postWbUpload();
};
//锁参数范围上传
const lockParamAndUpload = async () => {
  if (!(await formValid())) {
    return;
  }
  if (recipeListData.value.data.length == 0) {
    // 程序参数列表不能那个为空！
    toast(t("msg_recipe_param_empty"));
    return;
  }
  const newParams = {
    MODEL_ID: form.modelId,
    EQP_ID: form.subOrSup === "sup" ? "ALL" : form.eqpId,
    AREA_ID: form.areaId,
    RECIPE_ID: form.recipeId,
    PROD_TYPE: form.prodType,
    REMARK: form.remark,
  };
  const { data: res } = await lockWbParam(newParams, recipeListData.value.data);
  res.IsOk ? wbUpload() : toast(res.Msg);
};
//提交
const onsubmit = async () => {
  if (!(await formValid())) {
    return;
  }
  form.forWb ? getWbRecipeData() : wbUpload();
};
</script>
<template>
  <div class="wb-recipe-upload">
    <div class="recipe-upload">
      <el-tag class="m-b-16">{{ t("tag_wb_recipe_upload") }}</el-tag>
      <el-form
        :model="form"
        label-width="110px"
        :rules="rules"
        ref="ruleFormRef"
      >
        <el-form-item :label="t('tb_eqp_type_kind')" prop="eqpType">
          <el-select
            v-model="form.eqpType"
            :placeholder="t('tg_placeholder')"
            @change="getEqpModel"
          >
            <el-option
              :label="item.ENUM_VAL"
              :value="item.ENUM_VAL"
              :key="index"
              v-for="(item, index) in eqpTypes"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('tb_addeqp_modelid')" prop="modelId">
          <el-select
            v-model="form.modelId"
            :placeholder="t('tg_placeholder')"
            @change="getEpqIds"
          >
            <el-option
              :label="item.MODEL_ID"
              :value="item.MODEL_ID"
              :key="index"
              v-for="(item, index) in modelIds"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('tb_area_id')" prop="areaId">
          <el-select v-model="form.areaId" :placeholder="t('tg_placeholder')">
            <el-option
              :label="item.label"
              :value="item.value"
              :key="index"
              v-for="(item, index) in areas"
            />
          </el-select>
        </el-form-item>
        <el-form-item
          :label="t('frm_item_recipe_upload_recipeType')"
          prop="prodType"
        >
          <el-select v-model="form.prodType" :placeholder="t('tg_placeholder')">
            <el-option
              :label="item.ENUM_VAL"
              :value="item.ENUM_VAL"
              :key="index"
              v-for="(item, index) in prodTypes"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('tb_eqp_id')" prop="eqpId">
          <el-select v-model="form.eqpId" :placeholder="t('tg_placeholder')">
            <el-option
              :label="item.EQP_ID"
              :value="item.EQP_ID"
              :key="index"
              v-for="(item, index) in epqIds"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('ppc_for_wb')" prop="forWb">
          <el-checkbox v-model="form.forWb">{{
            t("tb_lock_param_range")
          }}</el-checkbox>
        </el-form-item>
        <el-form-item
          :label="t('frm_item_recipe_upload_macRecipe')"
          prop="recipeId"
        >
          <div style="display: flex; gap: 16px">
            <el-input v-model="form.recipeId" />
            <el-checkbox v-model="form.isUpload">{{
              t("ppc_file_upload")
            }}</el-checkbox>
          </div>
          <el-upload
            class="m-t-16"
            drag
            action="#"
            v-model:file-list="form.fileList"
            :auto-upload="false"
            :on-change="beforeUpload"
            :on-exceed="handelExceed"
            :limit="1"
            v-if="form.isUpload"
          >
            <el-icon class="el-icon--upload">
              <upload-filled />
            </el-icon>
            <div class="el-upload__text">
              {{ t("btn_upload") }}
            </div>
          </el-upload>
        </el-form-item>
        <el-form-item
          :label="t('frm_item_recipe_upload_subOrSup')"
          prop="subOrSup"
        >
          <el-radio-group v-model="form.subOrSup">
            <el-radio label="sub">{{ t("tb_menu_subroutine") }}</el-radio>
            <el-radio label="sup">{{ t("tb_menu_parentprogram") }}</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item :label="t('ppc_upload_reason')" prop="remark">
          <el-input v-model="form.remark" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="onsubmit">{{
            t(form.forWb ? "btn_get_recipe" : "btn_upload")
          }}</el-button>
        </el-form-item>
      </el-form>
    </div>
    <div>
      <div class="lock-params-upload">
        <el-tag class="m-b-16">{{ t("tag_wb_recipe_param") }}</el-tag>
        <el-button type="primary" @click="lockParamAndUpload">{{
          t("btn_wb_upload")
        }}</el-button>
      </div>
      <CusTable
        :sourceData="recipeListData"
        @pageChange="
          (data) => {
            getTableList(data);
          }
        "
      />
    </div>
  </div>
</template>
<style scoped lang="scss">
.wb-recipe-upload {
  display: grid;
  grid-template-columns: 320px 1fr;
  grid-column-gap: 20px;
  .lock-params-upload {
    display: flex;
    justify-content: space-between;
  }
}
</style>
