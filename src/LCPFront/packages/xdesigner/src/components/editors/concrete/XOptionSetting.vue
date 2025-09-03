<script setup>
import { defineProps, defineEmits } from "vue";
import { cloneDeep } from "lodash-es";
import { Delete, Close, Plus, Check, Edit } from "@element-plus/icons-vue";
import XI18NInput from "./XI18NInput.vue";
import { ElMessage } from "element-plus";

import { ref, watch } from "vue";
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const isNew = ref(false);
const isEdit = ref(false);
const eidtItemInfo = ref({});
const changeOptions = ref(cloneDeep(props.modelValue ?? []));
const editOptions = ref(cloneDeep(props.modelValue ?? []));

const editItem = (item) => {
  if (!isEdit.value) {
    eidtItemInfo.value = cloneDeep(item);
    item["isEdit"] = true;
    isEdit.value = true;
  } else {
    ElMessage.warning("当前有选项正在编辑，无法修改当前项");
  }
};
const cancelEdit = (item, index) => {
  if (isNew.value) {
    editOptions.value.splice(index, 1);
    isNew.value = false;
  } else {
    editOptions.value[index] = {
      label: eidtItemInfo.value.label,
      value: eidtItemInfo.value.value,
      isEdit: false,
    };
    isEdit.value = false;
  }
};
const deleteItem = (item) => {
  editOptions.value = editOptions.value.filter(
    (v) => !(v.label == item.label && v.value == item.value)
  );
  changeOptions.value = changeOptions.value.filter(
    (v) => !(v.label == item.label && v.value == item.value)
  );
  if (editOptions.value.length == 0) {
    isNew.value = false;
  }
};
const addItem = () => {
  if (!isNew.value) {
    editOptions.value.push({
      label: "",
      value: "",
      isEdit: true,
    });
    isNew.value = true;
  }
};
const pushItem = (item, index) => {
  if (!item.label) {
    ElMessage.warning("label不能为空");
    return;
  }
  if (!item.value) {
    ElMessage.warning("value不能为空");
    return;
  }
  //判断相同项
  const tempData1 = changeOptions.value.filter(
    (v) => v.label == item.label || v.value == item.value
  );
  const needPush = { label: item.label, value: item.value };
  if (changeOptions.value.length > index) {
    changeOptions.value[index] = needPush;
    isNew.value = false;
    isEdit.value = false;
  } else {
    if (tempData1.length == 0) {
      isNew.value = false;
      isEdit.value = false;
      changeOptions.value.push(needPush);
    } else {
      ElMessage.warning("与已有项重复");
    }
  }
};
watch(
  changeOptions,
  (newval) => {
    if (newval.length > 0) {
      emits("update:modelValue", newval);
    } else {
      emits("deleteProp");
    }
  },
  {
    deep: true,
  }
);
watch(
  () => props.modelValue,
  (newval) => {
    editOptions.value = cloneDeep(newval) ?? [];
  },
  {
    deep: true,
  }
);
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item :label="props.propInfo.propLabel">
    <el-button
      :icon="Plus"
      :disabled="isEdit || isNew"
      circle
      class="buttonCircle"
      @click="addItem"
    />

    <el-col
      :span="24"
      v-for="(item, index) of editOptions"
      :key="index"
      justify="space-around"
      class="itemsClass"
    >
      <el-row :span="9" class="itemClass">
        <div class="divClass"><span>*</span>label</div>
        <XI18NInput
          style="width: 180px"
          :disabled="!item.isEdit"
          :modelValue="item.label"
          @update:modelValue="
            (v) => {
              item.label = v;
            }
          "
        >
          <template #append>
            <el-button
              :icon="Delete"
              @click="
                (v) => {
                  item.label = '';
                }
              "
            />
          </template>
        </XI18NInput>
        <!-- <el-input v-model="item.label" class="inputStyle"> </el-input> -->
      </el-row>
      <el-row :span="9" class="itemClass">
        <div class="divClass"><span>*</span>value</div>
        <el-input
          :disabled="!item.isEdit"
          v-model="item.value"
          class="inputStyle"
        >
        </el-input>
      </el-row>
      <el-row :span="6" class="deleteClass" v-if="item.isEdit">
        <el-button
          else
          link
          :icon="Check"
          circle
          class="buttonCircle"
          style="margin-left: 5px"
          @click="pushItem(item, index)"
        />
        <el-button
          else
          link
          :icon="Close"
          circle
          class="buttonCircle"
          style="margin-left: 5px"
          @click="cancelEdit(item, index)"
        />
      </el-row>
      <el-row :span="6" class="deleteClass" v-else>
        <el-button
          link
          :icon="Edit"
          circle
          class="buttonCircle"
          @click="editItem(item)"
        />
        <el-button
          link
          :icon="Delete"
          circle
          class="buttonCircle"
          @click="deleteItem(item)"
        />
      </el-row>
    </el-col>
  </el-form-item>
</template>
<style lang="scss" scoped>
.inputStyle {
  width: 180px !important;
  height: 22px !important;
}
.deleteClass {
  display: flex;
  float: right;
  align-items: center;
  :deep(.el-button + .el-button) {
    margin-left: 0px;
  }
}
.itemsClass {
  width: 98%;
  border: 1px var(--el-border-color) solid;
  border-color: var(--el-border-color) !important;
  // box-shadow: 0 0 2px #aaa;
  border-radius: 5px;
  padding: 5px;
  padding-right: 0;
  margin: 5px;
  margin-left: 0px;
  background-color: #f7f7f9;
}
.itemClass {
  .divClass {
    width: 40px;
    color: var(--theme-form-color);
    margin-right: 3px;
    span {
      color: var(--el-color-danger);
      margin-right: 4px;
    }
  }
  display: flex;
  flex-direction: row;
  margin-bottom: 5px;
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
</style>
