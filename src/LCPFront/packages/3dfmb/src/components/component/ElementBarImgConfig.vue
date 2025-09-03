<script setup>
import { inject, ref, watch } from "vue";
import { cloneDeep, uniqBy } from "lodash-es";
import { Plus } from "@element-plus/icons-vue";
import { ElMessage, ElMessageBox } from "element-plus";
import imgUpload from "./imgUpload.vue";
const deviceList = inject("deviceList");
const allEqpTypeAndModelList = inject("allEqpTypeAndModelList");
const t = inject("t");
const isEdit = ref(false);
const isChecked = ref(true);
const isParentNew = ref(false);
const editDeviceList = ref([]);
const saveElementBarData = inject("saveElementBarData");
const deleteElementBarItem = inject("deleteElementBarItem");
const title = ref("btn_recipe_setting_view");
const imgUploadRef = ref();
const elementsTreeRef = ref();
const selectedIdList = ref([]);
const treeDefaultProps = ref({
  children: "children",
  label: "name",
});
const rulesRef = {
  name: [
    {
      required: true,
      message: t("a_selectEmpty"),
      trigger: "change",
    },
  ],
  label: [
    {
      required: true,
      message: t("a_selectEmpty"),
      trigger: "change",
    },
  ],
};
const submitFormRef = ref(null);
const submitData = ref({
  elementType: "",
  dtype: "",
  name: "",
  id: "",
  label: "",
  imageUrl: "",
  width: 50,
  height: 50,
  parentId: "",
});
const contextMenuType = ref("p"); // p父节点 c子节点
// 点击菜单
const menuClickHandle = (node, data) => {
  isChecked.value = true;
  title.value = "btn_recipe_setting_view";
  contextMenuType.value = node.level == 1 ? "p" : "c";
  submitData.value.name = data.name;
  submitData.value.label = data.label;
  submitData.value.width = data.width;
  submitData.value.height = data.height;
  submitData.value.imageUrl = data.imageUrl ?? "";
  submitData.value.parentId = node.level == 1 ? data.id : node.parent.data.id;
  submitData.value.elementType =
    node.level == 1 ? data.elementType : node.parent.data.elementType;
};

// 点击编辑
const handleEdit = (node, data) => {
  title.value = node.level === 1 ? "tb_edit_parent" : "tb_edit_children";
  isChecked.value = false;
  isEdit.value = true;
  contextMenuType.value = node.level === 1 ? "p" : "c";
  submitData.value.name = data.name;
  submitData.value.label = data.label;
  submitData.value.width = data.width;
  submitData.value.height = data.height;
  submitData.value.imageUrl = data.imageUrl ?? "";
  submitData.value.parentId = node.level == 1 ? data.id : node.parent.data.id;
  submitData.value.elementType =
    node.level == 1 ? data.elementType : node.parent.data.elementType;
  filterData(node.level, node.level == 1 ? node.parent.data.id : data.id);
};
// 新增节点
const handleAdd = (node, type, data) => {
  isChecked.value = false;

  isEdit.value = false;
  contextMenuType.value = type;
  if (type == "p") {
    filterData(1, null);
    title.value = "tb_add_parent";
    isParentNew.value = true;
    submitData.value = {
      elementType: "equipment",
      dtype: "",
      name: "",
      id: "",
      label: "",
      imageUrl: "",
      width: 50,
      height: 50,
      parentId: "",
    };
  } else {
    filterData(2, data.id);
    isParentNew.value = false;
    title.value = "tb_add_children";
    submitData.value = {
      elementType: data.elementType,
      dtype: "",
      name: "",
      id: "",
      label: "",
      imageUrl: "",
      width: 50,
      height: 50,
      parentId: data.id ?? "",
    };
  }
};
// 删除节点
const handleDelete = async (node, data) => {
  var confirmInfo = "common_delete";
  if (node.level == 1) {
    confirmInfo = "tb_delete_parent";
  }
  await ElMessageBox.confirm(t(confirmInfo), "", {
    confirmButtonText: t("login_button_confirm"),
    cancelButtonText: t("a_cancel"),
  })
    .then(() => {
      deleteElementBarItem(
        data.id,
        node.level == 1 ? data.id : node.parent.data.id
      );
    })
    .catch(() => {});
};

const onSubmit = async () => {
  await submitFormRef.value.validate((valid, fields) => {
    if (valid) {
      console.log("submit!");
      var params = {
        elementType: submitData.value.elementType,
        dtype: submitData.value.name,
        name: submitData.value.name,
        id: submitData.value.name,
        label: submitData.value.label,
        width: submitData.value.width ?? 0,
        height: submitData.value.height ?? 0,
        parentId: submitData.value.parentId,
        imageUrl: submitData.imageUrl,
        imgInfo: null,
      };
      if (contextMenuType.value == "p") {
        params.parentId = submitData.value.name;
      } else {
        var imgInfo = imgUploadRef.value.getImgFile();
        if (imgInfo) {
          params.imgInfo = imgInfo;
        } else if (submitData.value.imageUrl != "") {
          params.imgInfo = null;
        } else {
          ElMessage.warning(t("tb_img_upload"));
          return;
        }
      }
      saveElementBarData(params);
    } else {
      console.log("error submit!", fields);
    }
  });
};
const filterData = (level, data) => {
  if (level == 1) {
    selectedIdList.value =
      uniqBy(allEqpTypeAndModelList.value, "EQP_TYPE").map((item) => ({
        label: item.EQP_TYPE,
        value: item.EQP_TYPE,
      })) ?? [];
  } else if (level == 2) {
    selectedIdList.value =
      cloneDeep(
        allEqpTypeAndModelList.value.filter((v) => v.EQP_TYPE == data)
      ).map((item) => ({
        label: item.MODEL_ID,
        value: item.MODEL_ID,
      })) ?? [];
  } else {
    selectedIdList.value = [];
  }
};
watch(
  deviceList,
  (newVal) => {
    editDeviceList.value = cloneDeep(
      newVal.filter((v) => v.id != "infrastructure")
    );
  },
  {
    deep: true,
    immediate: true,
  }
);
</script>

<template>
  <el-container>
    <el-aside class="asideMenu">
      <div width="100%" height="30px">
        <el-button
          :title="t('btn_enum_insert')"
          class="addButton"
          :icon="Plus"
          @click="handleAdd(null, 'p', null)"
        />
      </div>

      <div style="flex: 1">
        <!-- <div> -->
        <el-tree
          ref="elementsTreeRef"
          :data="editDeviceList"
          :props="treeDefaultProps"
          :highlight-current="true"
          node-key="id"
        >
          <template #default="{ node, data }">
            <span
              style="width: 100%; font-size: 14px; margin: 15px"
              @click.left="menuClickHandle(node, data)"
            >
              {{ t(data["label"]) }}
              <span style="float: right">
                <el-icon
                  :size="14"
                  class="iconClass"
                  @click.stop="handleEdit(node, data)"
                >
                  <Edit />
                </el-icon>
                <el-icon
                  v-if="node['level'] == 1"
                  :size="14"
                  class="iconClass"
                  @click.stop="handleAdd(node, 'c', data)"
                >
                  <Plus />
                </el-icon>
                <el-icon
                  :size="14"
                  class="iconClass"
                  @click.stop="handleDelete(node, data)"
                >
                  <Delete /> </el-icon
              ></span>
            </span>
          </template>
        </el-tree>
      </div>
    </el-aside>
    <el-main
      style="margin-left: 5px; box-shadow: 0 0 2px #aaa; border-radius: 3px"
    >
      <div style="font-size: 16px; margin-bottom: 15px; margin-left: 15px">
        {{ t(title) }}
      </div>
      <el-form
        ref="submitFormRef"
        :model="submitData"
        label-width=""
        :rules="rulesRef"
      >
        <el-form-item label="类型">
          <!-- :disabled="!isParentNew" -->
          <el-select disabled v-model="submitData.elementType" clearable>
            <el-option label="设备" value="equipment" />
            <!-- <el-option label="基础设施" value="infrastructure" /> -->
          </el-select>
        </el-form-item>
        <el-form-item v-if="contextMenuType != 'p'" :label="t('tb_parent')">
          <el-input disabled v-model="submitData.parentId" clearable />
        </el-form-item>
        <!-- <el-form-item label="id">
          <el-input :disabled="isEdit" v-model="submitData.id" clearable />
        </el-form-item> -->
        <el-form-item v-if="isChecked" label="id" prop="name">
          <!-- <el-input v-model="submitData.name" clearable /> -->
          <el-select
            v-model="submitData.name"
            :placeholder="t('tg_placeholder')"
            :disabled="true"
            clearable
          >
            <el-option
              v-for="(item, index) in selectedIdList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item v-else-if="!isChecked" label="id" prop="name">
          <!-- <el-input :disabled="isEdit" v-model="submitData.name" clearable /> -->
          <el-select
            v-model="submitData.name"
            :placeholder="t('tg_placeholder')"
            :disabled="isEdit"
            clearable
          >
            <el-option
              v-for="(item, index) in selectedIdList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="label" prop="label">
          <el-input
            :disabled="isChecked"
            v-model="submitData.label"
            clearable
          />
        </el-form-item>
        <el-form-item v-if="contextMenuType == 'c'" :label="t('x_width')">
          <el-input-number
            :disabled="isChecked"
            :min="50"
            :step="50"
            v-model="submitData.width"
            clearable
          />
        </el-form-item>
        <el-form-item v-if="contextMenuType == 'c'" :label="t('x_height')">
          <el-input-number
            :disabled="isChecked"
            :min="50"
            :step="50"
            v-model="submitData.height"
            clearable
          />
        </el-form-item>
        <el-form-item v-if="contextMenuType == 'c'" label="图片">
          <imgUpload
            ref="imgUploadRef"
            :imageUrl="submitData.imageUrl"
            :disable="!isChecked"
            @clearImagurl="
              () => {
                submitData.imageUrl = '';
              }
            "
          ></imgUpload>
        </el-form-item>
        <el-form-item v-if="!isChecked">
          <el-button type="primary" @click="onSubmit">{{
            t("btn_save")
          }}</el-button>
        </el-form-item></el-form
      ></el-main
    ></el-container
  >
</template>
<style lang="scss" scoped>
.addButton {
  width: 25px;
  height: 25px;
  padding: 0;
  font-size: larger;
  margin-left: 195px;
}
.iconClass {
  font-size: 13px;
  margin-left: 5px;
}
.asideMenu {
  overflow-x: hidden;
  padding-top: 10px;
  display: flex;
  flex-direction: column;
  width: 230px;
  box-shadow: 0 0 2px #aaa;
  border-radius: 3px;
}
:deep(.el-tree) {
  max-height: 450px;
  overflow: auto;
}
</style>
