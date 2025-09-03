<template>
  <div width="100%" height="100%">
    <div class="cardClass">
      <el-row class="dialogDivClass">
        <span>{{ t("tb_eqpInfo_config") }}</span>
        <el-button @click="addInfoItem" size="small" class="addClass"
          >{{ t("btn_enum_insert") }}
        </el-button></el-row
      >
      <el-row
        :span="24"
        v-for="(item, index) of tempEqpInfoList"
        :key="index"
        justify="space-around"
        class="dialogDivClass"
      >
        <el-col :span="6">
          <span>{{ t("name") }}：</span>
          <el-input v-model="item.name" inputStyle="width: 120px"> </el-input>
        </el-col>
        <el-col :span="6">
          <span>key: </span>
          <el-input v-model="item.label" inputStyle="width: 120px"> </el-input>
        </el-col>
        <el-col :span="4">
          <span>{{ t("tb_sufix") }}：</span>
          <el-input v-model="item.suffix" inputStyle="width: 50px"> </el-input>
        </el-col>
        <el-col :span="4">
          <span>{{ t("tb_menu_is_show") }}：</span>
          <el-switch v-model="item.show" />
        </el-col>
        <el-col :span="2" class="deleteClass">
          <el-button
            link
            :icon="Delete"
            style="font-size: 17px"
            @click="deleteInfoItem(index)"
          />
        </el-col>
      </el-row>
    </div>
    <el-row class="dialogDivClass"> </el-row>
    <div class="cardClass">
      <el-row class="dialogDivClass">
        <span>{{ t("tb_status_config") }}</span>
        <el-button @click="addColorItem" size="small" class="addClass">
          {{ t("btn_enum_insert") }}</el-button
        ></el-row
      >
      <el-row
        :span="24"
        v-for="(item, index) of tempStatusColorList"
        :key="index"
        justify="space-around"
        class="dialogDivClass"
      >
        <el-col :span="6">
          <span>{{ t("name") }}：</span>
          <el-input v-model="item.label" inputStyle="width: 120px"> </el-input>
        </el-col>
        <el-col :span="6">
          <span>{{ t("colorset_color") }}：</span>
          <el-color-picker v-model="item.color" color-format="rgb" />
        </el-col>
        <el-col :span="2" class="deleteClass">
          <el-button
            link
            :icon="Delete"
            style="font-size: 17px"
            @click="deleteColorItem(index)"
          />
        </el-col>
      </el-row>
    </div>
    <el-row class="dialogDivClass" justify="center">
      <el-button @click="save">{{ t("btn_save") }}</el-button>
      <el-button @click="cancle"> {{ t("a_cancel") }}</el-button>
    </el-row>
  </div>
</template>

<script setup>
import { Delete, Plus } from "@element-plus/icons-vue";
import { cloneDeep } from "lodash-es";
import { ref, inject } from "vue";
const showEqpInfoList = inject("showEqpInfoList");
const statusColor = inject("statusColor");
const stageData = inject("stageData");
const t = inject("t");
const emits = defineEmits(["closeDialog"]);
const tempEqpInfoList = ref(cloneDeep(showEqpInfoList.value));
const tempStatusColorList = ref(cloneDeep(statusColor.value));
const deleteInfoItem = (index) => {
  tempEqpInfoList.value.splice(index, 1);
};
const deleteColorItem = (index) => {
  tempStatusColorList.value.splice(index, 1);
};
const save = () => {
  showEqpInfoList.value = cloneDeep(
    tempEqpInfoList.value.filter((item) => item.label != null)
  );
  statusColor.value = cloneDeep(
    tempStatusColorList.value.filter((item) => item.label != null)
  );
  emits("closeDialog");
};
const cancle = () => {
  emits("closeDialog");
};
const addInfoItem = () => {
  tempEqpInfoList.value.push({ name: "", label: "", suffix: "", show: true });
};
const addColorItem = () => {
  tempStatusColorList.value.push({ label: "", color: "" });
};
</script>

<style lang="scss" scoped>
.dialogDivClass {
  margin-bottom: 10px;
  align-items: center;
}
.cardClass {
  border: 1px var(--el-border-color) solid;
  border-color: var(--el-border-color) !important;
  // box-shadow: 0 0 2px #aaa;
  border-radius: 5px;
  padding: 5px;
  padding-right: 0;
  margin: 5px;
  background-color: #f7f7f9;

  .addClass {
    margin: 5px;
    margin-left: 10px;
  }
}
.deleteClass {
  display: flex;
  align-items: center;
}
</style>
