<script setup>
import { defineProps, ref, computed, watch } from "vue";
import { ElMessageBox } from "element-plus";
import { Hooks } from "@lcp/xrenderer";
import {
  waferTypeList,
  ewiStateList,
  angleList,
  editRules as initRules,
} from "./utils/initData.js";
import { toast, confirm } from "../ppc/utils/initData.js";

const { I18n } = Hooks;
const props = defineProps({
  modelData: {
    type: Object,
    default: () => {},
  },
});
const getDataBase64Pre = (data) => {
  const urls = ["RealMapPic", "RealRefpPic", "MapPic", "MapRefpPic"];
  urls.forEach((v) => {
    data[v]
      ? (data[v] = "data:image/png;base64," + data[v].replace(/[\r\n]/g, ""))
      : "";
  });
  return data;
};
const { t } = I18n.useTranslate();
const ruleFormRef = ref(null);
let formData = ref(getDataBase64Pre(props.modelData));
const modelType = props.modelData.modelType;
const emit = defineEmits(["createEwi", "approveEwi"]);
const getRules = () => {
  for (const [key, value] of Object.entries(initRules)) {
    value[0].message = t(value[0].message);
  }
  return initRules;
};
const rules = ref(getRules());
const getButtonText = computed(() => {
  return !formData.value.EWI_STATE
    ? t("tb_btncreate")
    : formData.value.EWI_STATE === "Y"
    ? t("btn_recipe_setting_lock")
    : t("btn_approve");
});
// 获取图片
const getImgUrl = (data) => {
  return typeof data === "string" && data.startsWith("data:image/png;base64,")
    ? data
    : URL.createObjectURL(data);
};
//上传图片
const fileChange = (file, key) => {
  const type = file.name.split(".")[1] !== "png";
  if (type) {
    toast(t("tb_pic_png_only"));
    return;
  }
  formData.value[key] = file.raw;
};
//审核流程
const approve = async () => {
  const params = { ...formData.value };
  delete params.RealMapPic;
  delete params.RealRefpPic;
  delete params.MapPic;
  delete params.MapRefpPic;
  const isLock = formData.value.EWI_STATE === "Y";
  if (isLock && !formData.value.remark) {
    toast(t("tb_enter_lock_reason"));
    return;
  }
  const res = await confirm(
    isLock ? t("tb_enter_lock_reason") : t("tb_confirm_approve"),
    t("notice"),
    t("login_button_confirm"),
    t("btn_cancel")
  );
  res === "confirm" && emit("approveEwi", { ...params, IsLock: isLock });
};
//创建流程
const create = async () => {
  if (
    (!formData.value.REFP1_X && formData.value.REFP1_Y) ||
    (formData.value.REFP1_X && !formData.value.REFP1_Y)
  ) {
    toast(t("tb_reaf1_error"));
    return;
  }
  if (
    (!formData.value.REFP2_X && formData.value.REFP2_Y) ||
    (formData.value.REFP2_X && !formData.value.REFP2_Y)
  ) {
    toast(t("tb_reaf2_error"));
    return;
  }
  if (
    (!formData.value.REFP3_X && formData.value.REFP3_Y) ||
    (formData.value.REFP3_X && !formData.value.REFP3_Y)
  ) {
    toast(t("tb_reaf3_error"));
    return;
  }
  if (
    (!formData.value.REFP4_X && formData.value.REFP4_Y) ||
    (formData.value.REFP4_X && !formData.value.REFP4_Y)
  ) {
    toast(t("tb_reaf4_error"));
    return;
  }
  ElMessageBox.confirm(t("tb_newdata_locking"), "warning", {
    confirmButtonText: t("login_button_confirm"),
    cancelButtonText: t("btn_cancel"),
    type: "warning",
    draggable: true,
  }).then((res) => {
    res === "confirm" &&
      emit("createEwi", {
        ...formData.value,
        pbRealMapPic: formData.value.RealMapPic,
        pbRealRefpPic: formData.value.RealRefpPic,
        pbMapPic: formData.value.MapPic,
        pbMapRefpPic: formData.value.MapRefpPic,
      });
  });
  // const res = await confirm(
  //   t("tb_newdata_locking"),
  //   t("notice"),
  //   t("login_button_confirm"),
  //   t("btn_cancel")
  // );
};
const onsubmit = async (ruleFormRef) => {
  const isValid = await ruleFormRef.validate((valid) => valid);
  if (!isValid) {
    return;
  }
  formData.value.EWI_STATE ? approve() : create();
};
</script>
<template>
  <el-form
    :model="formData"
    :rules="rules"
    label-width="130px"
    label-position="right"
    class="eMap-edit"
    ref="ruleFormRef"
  >
    <el-form-item :label="t('tb_eqplv_facid')" prop="FAC_ID">
      <el-input v-model="formData.FAC_ID" disabled />
    </el-form-item>
    <el-form-item :label="t('tb_eqp_type_kind')" prop="EQP_TYPE">
      <el-input v-model="formData.EQP_TYPE" disabled />
    </el-form-item>
    <el-form-item :label="t('colorset_cust')" prop="VENDER_ID">
      <el-input v-model="formData.VENDER_ID" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_wafermap_type')" prop="WAFER_TYPE">
      <el-select v-model="formData.WAFER_TYPE" :disabled="formData.disabled">
        <el-option
          v-for="(item, index) in waferTypeList"
          :key="index"
          :value="item"
          :label="item"
        ></el-option>
      </el-select>
    </el-form-item>
    <el-form-item :label="t('tb_die_type')" prop="DIE_TYPE">
      <el-input v-model="formData.DIE_TYPE" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_file_angle')" prop="FILE_ROT">
      <el-select v-model="formData.FILE_ROT" :disabled="formData.disabled">
        <el-option
          v-for="(item, index) in angleList"
          :key="index"
          :value="item.value"
          :label="item.label"
        ></el-option>
      </el-select>
    </el-form-item>
    <el-form-item :label="t('tb_fnloc')" prop="FNLOC">
      <el-select v-model="formData.FNLOC" :disabled="formData.disabled">
        <el-option
          v-for="(item, index) in angleList"
          :key="index"
          :value="item.value"
          :label="item.label"
        ></el-option>
      </el-select>
    </el-form-item>
    <el-form-item :label="t('tb_wafer_rows')" prop="ROWCT">
      <el-input
        v-model="formData.ROWCT"
        type="number"
        min="1"
        :disabled="formData.disabled"
      />
    </el-form-item>
    <el-form-item :label="t('tb_wafer_colct')" prop="COLCT">
      <el-input
        v-model="formData.COLCT"
        type="number"
        min="1"
        :disabled="formData.disabled"
      />
    </el-form-item>
    <el-form-item :label="t('tb_refp1_x')" prop="REFP1_X">
      <el-input v-model="formData.REFP1_X" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp1_y')" prop="REFP1_Y">
      <el-input v-model="formData.REFP1_Y" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp2_x')" prop="REFP2_X">
      <el-input v-model="formData.REFP2_X" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp2_y')" prop="REFP2_Y">
      <el-input v-model="formData.REFP2_Y" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp3_x')" prop="REFP3_X">
      <el-input v-model="formData.REFP3_X" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp3_y')" prop="REFP3_Y">
      <el-input v-model="formData.REFP3_Y" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp4_x')" prop="REFP4_X">
      <el-input v-model="formData.REFP4_X" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp4_y')" prop="REFP4_Y">
      <el-input v-model="formData.REFP4_Y" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_refp_info')" prop="REFP_INFO">
      <el-input v-model="formData.REFP_INFO" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_producer')" prop="CREATE_USER">
      <el-input v-model="formData.CREATE_USER" disabled />
    </el-form-item>
    <el-form-item :label="t('tb_production_time')" prop="CREATE_TIME">
      <el-input v-model="formData.CREATE_TIME" disabled />
    </el-form-item>
    <el-form-item
      :label="t('frm_item_recipe_approve_recipeFirstUser')"
      prop="CHECK_USER"
    >
      <el-input v-model="formData.CHECK_USER" disabled />
    </el-form-item>
    <el-form-item
      :label="t('frm_item_recipe_approve_recipeFirstTime')"
      prop="CHECK_TIME"
    >
      <el-input v-model="formData.CHECK_TIME" disabled />
    </el-form-item>
    <el-form-item
      :label="t('frm_item_recipe_approve_recipeSecondUser')"
      prop="CONFIRM_USER"
    >
      <el-input v-model="formData.CONFIRM_USER" disabled />
    </el-form-item>
    <el-form-item
      :label="t('frm_item_recipe_approve_recipeSecondTime')"
      prop="CONFIRM_TIME"
    >
      <el-input v-model="formData.CONFIRM_TIME" disabled />
    </el-form-item>
    <el-form-item :label="t('frm_item_approveState')" prop="EWI_STATE">
      <el-select
        v-model="formData.EWI_STATE"
        :placeholder="t('tg_placeholder')"
        disabled
      >
        <el-option
          v-for="(item, index) in ewiStateList"
          :key="index"
          :value="item.value"
          :label="item.label"
        ></el-option>
      </el-select>
    </el-form-item>
    <el-form-item :label="t('tb_form_no')" prop="FILE_NO">
      <el-input v-model="formData.FILE_NO" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item :label="t('tb_form_version')" prop="FILE_VER">
      <el-input v-model="formData.FILE_VER" :disabled="formData.disabled" />
    </el-form-item>
    <el-form-item label="" prop="RealMapPic" class="upload-box">
      <div><span class="error">*</span>{{ t("tb_whole_wafer_pic") }}</div>
      <el-upload
        class="avatar-uploader"
        action=""
        v-model="formData.RealMapPic"
        :disabled="modelType == 3 ? true : false"
        :auto-upload="false"
        :show-file-list="false"
        :on-change="(file) => fileChange(file, 'RealMapPic')"
        accept="png"
      >
        <img v-if="formData.RealMapPic" :src="getImgUrl(formData.RealMapPic)" />
        <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
      </el-upload>
    </el-form-item>
    <el-form-item label="" prop="RealRefpPic" class="upload-box">
      <div><span class="error">*</span>{{ t("tb_location_map") }}</div>
      <el-upload
        class="avatar-uploader"
        action=""
        :disabled="modelType == 3 ? true : false"
        v-model="formData.RealRefpPic"
        :auto-upload="false"
        :show-file-list="false"
        :on-change="(file) => fileChange(file, 'RealRefpPic')"
        accept="png"
      >
        <img
          v-if="formData.RealRefpPic"
          :src="getImgUrl(formData.RealRefpPic)"
        />
        <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
      </el-upload>
    </el-form-item>
    <el-form-item label="" prop="MapPic" class="upload-box">
      <div><span class="error">*</span>{{ t("tb_full_map") }}</div>
      <el-upload
        class="avatar-uploader"
        action=""
        :disabled="modelType == 3 ? true : false"
        v-model="formData.MapPic"
        :auto-upload="false"
        :show-file-list="false"
        :on-change="(file) => fileChange(file, 'MapPic')"
        accept="png"
      >
        <img v-if="formData.MapPic" :src="getImgUrl(formData.MapPic)" />
        <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
      </el-upload>
    </el-form-item>
    <el-form-item label="" prop="MapRefpPic" class="upload-box">
      <div><span class="error">*</span>{{ t("tb_point_waferMap") }}</div>
      <el-upload
        class="avatar-uploader"
        action=""
        :disabled="modelType == 3 ? true : false"
        v-model="formData.MapRefpPic"
        :auto-upload="false"
        :show-file-list="false"
        :on-change="(file) => fileChange(file, 'MapRefpPic')"
        accept="png"
      >
        <img v-if="formData.MapRefpPic" :src="getImgUrl(formData.MapRefpPic)" />
        <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
      </el-upload>
    </el-form-item>
    <div class="reason-box">
      <el-form-item
        :label="t('tb_Audit_Reasons')"
        prop="remark"
        v-if="!formData.remarkDisabled"
      >
        <el-input v-model="formData.remark" />
      </el-form-item>
      <el-form-item
        v-if="!formData.remarkDisabled && formData.EWI_STATE !== 'N'"
      >
        <el-button status="primary" @click="onsubmit(ruleFormRef)">{{
          getButtonText
        }}</el-button>
      </el-form-item>
    </div>
  </el-form>
</template>
<style lang="scss" scoped>
.eMap-edit {
  display: flex;
  flex-wrap: wrap;
  column-gap: 20px;
  > div {
    flex: calc((100% - 40px) / 3);
    &.upload-box {
      flex: calc((100% - 60px) / 4);
      :deep .el-form-item__content {
        margin-left: 0 !important;
        color: var(--el-text-color-regular);
        flex-direction: column;
        row-gap: 10px;
        .el-form-item__error {
          transform: translateX(-50%);
          left: 50%;
          width: max-content;
        }
      }
      .avatar-uploader {
        width: 178px;
        height: 178px;
        img {
          width: 100%;
          height: 100%;
          object-fit: cover;
        }
        :deep .el-upload {
          width: 100%;
          height: 100%;
        }
      }
      .error {
        color: var(--el-color-danger);
        margin-right: 4px;
      }
    }
    &.reason-box {
      display: flex;
      justify-content: center;
      > div {
        &:first-child {
          width: 500px;
        }
        &:last-child {
          :deep .el-form-item__content {
            margin-left: 20px !important;
          }
        }
      }
    }
  }
}
</style>
