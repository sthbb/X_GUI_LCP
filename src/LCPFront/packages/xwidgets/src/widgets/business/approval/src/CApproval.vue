<script setup>
import { toRef, ref, defineProps, defineEmits } from "vue";
import { Hooks } from "@lcp/xrenderer";
const { I18n } = Hooks;

const props = defineProps({
  settings: Array,
  showState: Boolean,
  type: String,
  approvalUsers: Array,
});

//翻译方法
const { t } = I18n.useTranslate();

const refSettings = toRef(props, "settings");

const emits = defineEmits(["update:modelValue"]);

const refShowState = toRef(props, "showState");

//审核类型  仅查看 | 可编辑
const refType = toRef(props, "type");

//弹框类型 add |edit
const modelType = ref("add");

const dialogVisible = ref(false);

const refForm = ref(null);

const refApprovalUsers = toRef(props, "approvalUsers");

//表单数据
const formData = ref({
  APPROVE_LEVEL: 0,
  APPROVE_USERS: [],
  APPROVE_STATE: "",
});

const addRule = () => {
  dialogVisible.value = true;
  modelType.value = "add";
  formData.value = {
    ...formData.value,
    APPROVE_LEVEL: formData.value.APPROVE_LEVEL + 1,
    APPROVE_USERS: [],
  };
};

//获取审批人员
const getUsers = (val) => {
  return refApprovalUsers.value
    .filter((v) => {
      return val.APPROVE_USERS.some((item) => item == v.USER_ID);
    })
    .map((v) => v.USER_NAME)
    .join(",");
};

//获取审批状态
const getState = (index, data) => {
  const stateMap = new Map([
    [0, data.IS_APPROVE ? t("approved") : t("pending_approval")],
    [1, data.IS_APPROVE ? t("approved") : t("pending_approval")],
    [2, data.IS_APPROVE ? t("done") : t("pending_approval")],
  ]);
  return stateMap.get(index);
};

const toEditRule = (val) => {
  dialogVisible.value = true;
  modelType.value = "edit";
  formData.value = { ...val };
};

const delRule = (index) => {
  let newSettings = refSettings.value;
  newSettings = newSettings.slice(0, index);
  emits("update:modelValue", newSettings);
  formData.value = { ...formData.value, APPROVE_LEVEL: index };
};
//关闭对话框
const closeDialog = () => {
  dialogVisible.value = false;
  formData.value = {
    ...formData.value,
    APPROVE_LEVEL: formData.value.APPROVE_LEVEL - 1,
  };
};

//提交表单
const submitForm = () => {
  if (formData.value.APPROVE_USERS.length == 0) {
    return false;
  }
  let newSettings = refSettings.value;
  dialogVisible.value = false;
  if (modelType.value == "edit") {
    newSettings[formData.value.APPROVE_LEVEL - 1].APPROVE_USERS =
      formData.value.APPROVE_USERS;
  } else {
    formData.value.APPROVE_STATE =
      refSettings.value.length == 0
        ? "O1"
        : refSettings.value.length == 1
        ? "O2"
        : "Y";
    newSettings = [...newSettings, formData.value];
  }
  emits("update:modelValue", newSettings);
};
</script>

<template>
  <div>
    <div class="c-approval-container">
      <div class="rules-box">
        <template v-if="refSettings.length == 0">
          <div class="no-rules common-style">
            <el-icon @click="addRule">
              <Plus />
            </el-icon>
          </div>
        </template>
        <template v-else-if="refSettings.length > 0 && refSettings.length < 4">
          <div v-for="(setting, index) in refSettings" :key="index">
            <div class="rules-content common-style">
              <div class="rule-approval">
                <div class="approval-level">
                  {{ `${setting.APPROVE_LEVEL}${t("current_approval_level")}` }}
                </div>
                <div class="approval-name" v-if="refShowState">
                  {{
                    setting.IS_APPROVE == true
                      ? setting.FINAL_APPROVE_USER
                      : getUsers(setting)
                  }}
                </div>
                <div class="approval-name" v-else>{{ getUsers(setting) }}</div>
                <div class="approval-state" v-if="refShowState">
                  {{ getState(index, setting) }}
                </div>
              </div>
              <div class="add-rule common-icon" v-if="refType == 'edit'">
                <div v-if="index == refSettings.length - 1 && index < 2">
                  <el-icon @click="addRule">
                    <Plus />
                  </el-icon>
                </div>
                <el-icon @click="toEditRule(setting)">
                  <Edit />
                </el-icon>
              </div>
              <div
                class="del-rule common-icon"
                @click="delRule(index)"
                v-if="refType == 'edit'"
              >
                <el-icon>
                  <Remove />
                </el-icon>
              </div>
            </div>
            <div v-if="index !== refSettings.length - 1">
              <svg height="80" width="160">
                <polygon
                  points="70,0 90,0 90,40 110,40 80,80 50,40 70,40 70,0"
                  fill="#409eff"
                />
              </svg>
            </div>
          </div>
        </template>
      </div>
    </div>
    <el-dialog
      :title="modelType === 'add' ? t('approval_node') : t('edit_approval')"
      v-model="dialogVisible"
      :before-close="closeDialog"
    >
      <el-form v-model="formData" ref="refForm">
        <el-form-item :label="t('approval_level')" prop="APPROVE_LEVEL">
          {{ formData.APPROVE_LEVEL }}</el-form-item
        >

        <el-form-item
          :label="t('approval_name')"
          prop="APPROVE_USERS"
          :rules="[
            {
              required: true,
              message: t('please_choose_approver'),
              trigger: 'blur',
            },
          ]"
        >
          <el-select
            filterable
            clearable
            multiple
            v-model="formData.APPROVE_USERS"
            :placeholder="t('please_choose_approver')"
          >
            <el-option
              v-for="item in refApprovalUsers"
              :key="item.USER_ID"
              :label="item.USER_NAME"
              :value="item.USER_ID"
            />
          </el-select>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="closeDialog">{{ t("cancel") }}</el-button>
        <el-button type="primary" @click="submitForm">{{
          t("confirm")
        }}</el-button>
      </span>
    </el-dialog>
  </div>
</template>
