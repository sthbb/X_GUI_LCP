<script setup>
import { defineProps, defineEmits } from "vue";
import { cloneDeep, pickBy, isEmpty, isBoolean, isNumber } from "lodash-es";
import { Delete, Close, Plus, Check, Edit } from "@element-plus/icons-vue";
import XFormulaEditor from "../../XFormulaEditor.vue";
import XI18NInput from "./XI18NInput.vue";

import { ref, watch } from "vue";
import { ElMessage, ElMessageBox } from "element-plus";
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const isEdit = ref(false);
const eidtItemInfo = ref({});
const changeRules = ref(cloneDeep(props.modelValue ?? []));
const editRules = ref(cloneDeep(props.modelValue ?? []));
const dialogVisible = ref(false);
const showDialog = () => {
  dialogVisible.value = true;
};
const deleteItem = (item) => {
  editRules.value = editRules.value.filter((v) => {
    return !(
      v.trigger == item.trigger &&
      (v.message ?? "") == (item.message ?? "") &&
      (v.disabled ?? "") == (item.disabled ?? "") &&
      (v.max ?? "") == (item.max ?? "") &&
      (v.min ?? "") == (item.min ?? "") &&
      (v.len ?? "") == (item.len ?? "") &&
      (v.type ?? "") == (item.type ?? "") &&
      (v.pattern ?? "") == (item.pattern ?? "")
    );
  });
  changeRules.value = changeRules.value.filter((v) => {
    return !(
      v.trigger == item.trigger &&
      (v.message ?? "") == (item.message ?? "") &&
      (v.disabled ?? "") == (item.disabled ?? "") &&
      (v.max ?? "") == (item.max ?? "") &&
      (v.min ?? "") == (item.min ?? "") &&
      (v.len ?? "") == (item.len ?? "") &&
      (v.type ?? "") == (item.type ?? "") &&
      (v.pattern ?? "") == (item.pattern ?? "")
    );
  });
  if (editRules.value.length == 0) {
    isNew.value = false;
  }
};
const editItem = (item) => {
  eidtItemInfo.value = cloneDeep(item);
  item["isEdit"] = true;
  isEdit.value = true;
  isNew.value = true;
};
const cancelEdit = (item, index) => {
  if (isNew.value) {
    editRules.value.splice(index, 1);
    isNew.value = false;
  } else {
    editRules.value[index] = {
      type: eidtItemInfo.value.type,
      required: eidtItemInfo.value.required,
      disabled: eidtItemInfo.value.disabled,
      message: eidtItemInfo.value.message,
      trigger: eidtItemInfo.value.trigger,
      max: eidtItemInfo.value.max,
      min: eidtItemInfo.value.min,
      len: eidtItemInfo.value.len,
      pattern: eidtItemInfo.value.pattern,
      isEdit: false,
    };
  }
  isEdit.value = false;
};
const isNew = ref(false);

const addItem = () => {
  if (!isNew.value) {
    editRules.value.push({
      type: null,
      required: false,
      disabled: null,
      message: "",
      trigger: "",
      max: null,
      min: null,
      len: null,
      pattern: null,
      isEdit: true,
    });
    isNew.value = true;
    isEdit.value = true;
  }
};
const pushItem = (item, index) => {
  if (!item.message) {
    ElMessage.warning("message不能为空");
    return;
  }
  if (item.required && item.trigger.length === 0) {
    ElMessage.warning("trigger不能为空");
    return;
  }
  let obj = {
    type: item.type,
    required: item.required,
    disabled: item.disabled,
    message: item.message,
    trigger: item.trigger,
    max: item.max,
    min: item.min,
    len: item.len,
    pattern: item.pattern,
  };
  const needPush = filteredObj(cloneDeep(obj));
  const tempData1 = changeRules.value.filter(
    (v) =>
      v.trigger == item.trigger &&
      (v.message ?? "") == (item.message ?? "") &&
      (v.disabled ?? "") == (item.disabled ?? "")
  );
  if (changeRules.value.length > index) {
    changeRules.value[index] = needPush;
    editRules.value[index].isEdit = false;
    isNew.value = false;
    isEdit.value = false;
  } else {
    if (tempData1.length == 0) {
      editRules.value[index].isEdit = false;
      isNew.value = false;
      isEdit.value = false;
      changeRules.value.push(needPush);
    } else {
      ElMessage.warning("与已有项重复");
    }
  }
};
// 使用 pickBy 过滤掉值为空的键值对
const filteredObj = (obj) => {
  return pickBy(obj, (value) => !isEmpty(value) || isBoolean(value) || isNumber(value));
};
const saveData = async () => {
  if (isEdit.value || isNew.value) {
    await ElMessageBox.confirm(
      "当前有规则正在编辑，正在编辑的数据将不会保存，确认继续保存？",
      ""
    )
      .then(() => {
        if (changeRules.value.length > 0) {
          changeRules.value;
          emits("update:modelValue", changeRules.value);
        } else {
          emits("deleteProp");
        }
        cancelData();
      })
      .catch(() => { });
    return;
  }
  if (changeRules.value.length > 0) {
    for (let i = 0; i < changeRules.value.length; i++) {
      if (!!!changeRules.value[i].disabled) {
        const { disabled, ...rest } = cloneDeep(changeRules.value[i]);
        changeRules.value[i] = rest;
      }
    }
    emits("update:modelValue", changeRules.value);
  } else {
    emits("deleteProp");
  }
  cancelData();
};
const cancelData = () => {
  dialogVisible.value = false;
  isEdit.value = false;
  isNew.value = false;
  // editRules.value = [];
};
watch(
  () => props.modelValue,
  (newval) => {
    mergeData(newval ?? []);
  },
  {
    deep: true,
  }
);
const mergeData = (data) => {
  editRules.value =
    data?.map((item) => ({
      type: item.type ?? "",
      required: item.required,
      disabled: item.disabled ?? "",
      message: item.message ?? "",
      trigger: item.trigger,
      max: item.max ?? null,
      min: item.min ?? null,
      len: item.len ?? null,
      isEdit: false,
    })) ?? [];
};
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item :label="props.propInfo.propLabel" label-width="120px">
    <el-icon style="cursor: pointer" @click="showDialog">
      <Setting />
    </el-icon>
    <el-dialog v-model="dialogVisible" :title="props.propInfo.propLabel" :destroy-on-close="true" class="dialogClass"
      draggable :show-close="false">
      <el-button :disabled="isNew" style="margin-left: 5px" @click="addItem">新增校验规则</el-button>
      <el-col :span="24" v-for="(item, index) of editRules" :key="index" justify="space-around" class="itemsClass">
        <el-row>
          <!-- required -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">required</div>
            <el-switch v-model="item.required" :disabled="!item.isEdit" />
            <!-- <el-input v-model="item.required" class="inputStyle"> </el-input> -->
          </el-col>
          <!-- message -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">message</div>
            <XI18NInput style="width: 200px" :disabled="!item.isEdit" :modelValue="item.message" @update:modelValue="(v) => {
    item.message = v;
  }
    ">
              <template #append>
                <el-button :icon="Delete" @click="(v) => {
    item.message = '';
  }
    " />
              </template>
            </XI18NInput>
          </el-col>
          <!-- trigger -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">trigger</div>
            <el-select :disabled="!item.isEdit" v-model="item.trigger" multiple class="inputStyle">
              <el-option label="change" value="change" />
              <el-option label="blur" value="blur" />
            </el-select>
          </el-col>
          <!-- type -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">type</div>
            <el-input v-model="item.type" :disabled="!item.isEdit" class="inputStyle">
            </el-input>
          </el-col>
          <!-- min -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">min</div>
            <el-input type="number" style="width: 200px" :disabled="!item.isEdit" v-model.number="item.min" />
          </el-col>
          <!-- max -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">max</div>
            <el-input type="number" style="width: 200px" :disabled="!item.isEdit" v-model.number="item.max" />
          </el-col>
          <!-- len -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">len</div>
            <el-input type="number" style="width: 200px" :disabled="!item.isEdit" v-model.number="item.len" />
          </el-col>
          <!-- disabled -->
          <el-col :span="12" class="itemClass">
            <div class="divClass">disabled</div>
            <!-- <XFormulaEditor
              style="width: 200px"
              :disabled="!item.isEdit"
              :modelValue="item.disabled"
              @update:modelValue="
                (val) => {
                  item.disabled = val;
                }
              "
            /> -->
            <el-switch v-model="item.disabled" :disabled="!item.isEdit" />
          </el-col>
        </el-row>
        <el-row>
          <!-- pattern -->
          <el-col :span="18" class="itemClass">
            <div class="divClass">pattern</div>
            <el-input v-model="item.pattern" :disabled="!item.isEdit" class="inputStyle">
            </el-input>
          </el-col>
          <!-- 按钮 -->
          <el-col :span="6" class="deleteClass" v-if="item.isEdit">
            <el-button link :icon="Check" type="success" circle class="buttonCircle" style="margin-left: 5px"
              @click="pushItem(item, index)" />
            <el-button link type="warning" :icon="Close" circle class="buttonCircle" style="margin-left: 5px"
              @click="cancelEdit(item, index)" />
          </el-col>
          <el-col :span="6" class="deleteClass" v-else>
            <el-button link :icon="Edit" circle type="primary" class="buttonCircle" @click="editItem(item)" />
            <el-button link type="danger" :icon="Delete" circle class="buttonCircle" @click="deleteItem(item)" />
          </el-col>
        </el-row>
      </el-col>
      <el-row style="
          width: 100%;
          display: flex;
          flex-direction: row;
          justify-content: center;
          align-items: center;
        ">
        <el-button @click="saveData">保存</el-button>
        <el-button @click="cancelData">取消</el-button>
      </el-row>
    </el-dialog>
  </el-form-item>
</template>
<style lang="scss" scoped>
.inputStyle {
  width: 220px !important;
  height: 24px !important;
}

.deleteClass {
  display: flex;
  float: right;
  align-items: center;
  // .el-button + .el-button {
  //   margin-left: 0px;
  // }
}

.itemsClass {
  width: 98%;
  border: 1px var(--el-border-color) solid;
  border-color: var(--el-border-color) !important;
  box-shadow: 0 0 1px #aaa;
  border-radius: 5px;
  padding: 5px;
  // padding-right: 0;
  margin: 5px;
  // margin-left: 0px;
  // background-color: #f7f7f9;
}

.itemClass {
  .divClass {
    width: 80px;
    color: var(--theme-form-color);
    margin-right: 3px;
  }

  display: flex;
  flex-direction: row;
  margin-bottom: 5px;
  text-align: center;
}

.buttonCircle {
  font-size: 14px;
  height: 22px !important;
  width: 22px !important;
  padding: 0 !important;
  margin: 0;
  margin-right: 5px;
  margin-left: 0;
  border: 1px var(--el-border-color) solid;
  border-color: var(--el-border-color) !important;
}

:deep(.el-dialog__body) {
  padding-top: 10px !important;
}
</style>
