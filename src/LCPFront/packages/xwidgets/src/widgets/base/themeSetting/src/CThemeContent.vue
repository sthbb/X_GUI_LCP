<script setup>
import { computed, reactive, ref } from "vue";
import { initValue } from "./util/index";
import { ElMessage, ElMessageBox } from "element-plus";
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { t } = I18n.useTranslate();
const form = reactive({
  select: 1,
  input: "123",
  date: null,
  time: null,
  checkbox: [t("c_option_1")],
  radio: t("c_option_1"),
  switch: true,
});
let dialogTableVisible = ref(false);
let tableData = ref(initValue.tableData);
const del = async (item) => {
  await ElMessageBox.confirm(t("confirm_del"), t("notice"), {
    confirmButtonText: t("btn_ok"),
    cancelButtonText: t("btn_cancel"),
  });
  tableData.value = tableData.value.filter((v) => {
    return v.id !== item.id;
  });
};
const getColumns = computed(() => {
  return initValue.columns.map((v) => {
    return { ...v, label: t(v.label) };
  });
});
</script>
<template>
  <div :class="['c-theme-content']">
    <div class="c-page-toolbar">
      <el-form :model="form" label-width="80px" :inline="true">
        <el-form-item :label="t('c_selet')">
          <el-select v-model="form.select" style="width: 100%">
            <el-option
              v-for="item in initValue.selectList"
              :label="t(item.label)"
              :value="item.value"
              :key="item.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('c_input')">
          <el-input v-model="form.input" />
        </el-form-item>
        <el-form-item :label="t('c_date_time')">
          <el-col :span="12">
            <el-date-picker
              type="date"
              v-model="form.date"
              :disabled-date="initValue.disabledDate"
              :shortcuts="initValue.shortcuts"
              style="width: 100%"
              :clearable="false"
            />
          </el-col>
          <el-col :span="12">
            <div class="flex-box">
              <div style="width: 16px; text-align: center">-</div>
              <el-time-picker v-model="form.time" :clearable="false" />
            </div>
          </el-col>
        </el-form-item>
        <el-form-item :label="t('c_checkbox')">
          <el-checkbox-group v-model="form.checkbox">
            <el-checkbox
              v-for="item in initValue.checkboxList"
              :key="item.value"
              :label="t(item.label)"
            />
          </el-checkbox-group>
        </el-form-item>
        <el-form-item :label="t('c_radio')">
          <el-radio-group v-model="form.radio">
            <el-radio :label="t('c_option_1')" />
            <el-radio :label="t('c_option_2')" />
          </el-radio-group>
        </el-form-item>
        <el-form-item :label="t('c_switch')">
          <el-switch v-model="form.switch" />
        </el-form-item>
        <el-form-item>
          <el-button
            :type="buttonItem.type"
            v-for="buttonItem in initValue.buttons"
            :key="buttonItem.label"
            :icon="buttonItem.icon"
            :disabled="buttonItem.disabled"
            >{{ t(buttonItem.label) }}</el-button
          >
        </el-form-item>
      </el-form>
    </div>
    <div class="c-page-body">
      <el-table :data="tableData" style="width: 100%" border stripe>
        <el-table-column
          :fixed="column.fixed"
          :prop="column.prop"
          :label="column.label"
          :width="column.width"
          :key="column.prop"
          v-for="column in getColumns"
        >
          <template #default v-if="column.prop === 'Operations'">
            <el-button link @click="dialogTableVisible = true">{{
              t("btn_detail")
            }}</el-button>
            <!-- <el-button link @click="()=>{del(row)}">{{t('a_del')}}</el-button> -->
          </template>
        </el-table-column>
      </el-table>
    </div>
    <el-dialog v-model="dialogTableVisible" :title="t('btn_detail')">
      <el-table :data="tableData" style="width: 100%" border stripe>
        <el-table-column
          :prop="column.prop"
          :label="t(column.label)"
          :width="column.width"
          :key="column.prop"
          v-for="column in initValue.columns"
        />
      </el-table>
    </el-dialog>
  </div>
</template>
