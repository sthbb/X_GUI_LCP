<script setup>
import { ref, watch, inject, onMounted, toRef } from "vue";
import { cloneDeep } from "lodash-es";
const props = defineProps({
  textInfo: {},
});
const emits = defineEmits(["regionLayingFloors"]);
const t = inject("t");
const stageData = inject("stageData");
const editTextDialogVisable = inject("editTextDialogVisable");
const deviceInfoRef = toRef(props, "deviceInfo");
const submitData = ref({
  text: props.textInfo?.text,
  isBold: props.textInfo?.isBold,
  fontSize: props.textInfo?.fontSize,
  fontColor: props.textInfo?.fontColor,
});
const fontSizeChange = () => {};
const confirmEdit = () => {
  var textPreview = document.getElementById("textPreview").getBBox();

  stageData.value.layers[4].children.forEach((item) => {
    if (item.id == props.textInfo.id) {
      item.text = submitData.value.text;
      item.fontSize = submitData.value.fontSize;
      item.isBold = submitData.value.isBold;
      item.fontColor = submitData.value.fontColor;
      item.width = Math.ceil(textPreview.width / 50) * 50;
      // item.width = textPreview.width;
    }
  });
  editTextDialogVisable.value = false;
};
const cancelEdit = () => {
  editTextDialogVisable.value = false;
};
</script>

<template>
  <el-col :span="24" justify="space-around" style="height: 100%">
    <el-row justify="space-around" style="height: 100%">
      <el-col :span="12" style="height: 100%">
        <el-form :model="submitData" label-width="80px">
          <el-form-item :label="t('tb_text_content')">
            <el-input v-model="submitData.text"></el-input>
          </el-form-item>
          <el-form-item :label="t('tb_font_size')">
            <el-input-number
              :min="8"
              v-model="submitData.fontSize"
              :max="45"
              @change="fontSizeChange"
            ></el-input-number>
          </el-form-item>
          <el-form-item :label="t('text_color')">
            <el-color-picker v-model="submitData.fontColor"></el-color-picker>
          </el-form-item>
          <el-form-item :label="t('tb_isBold')">
            <el-switch v-model="submitData.isBold"></el-switch>
          </el-form-item> </el-form
      ></el-col>
      <el-col :span="12" style="display: flex; flex-direction: column">
        <el-row style="height: 30px"
          ><span style="padding-left: 25px; height: 30px">{{
            t("frm_item_strip_trace_preview")
          }}</span></el-row
        >
        <el-row class="textClass">
          <svg
            width="250"
            height="50"
            xmlns="http://www.w3.org/2000/svg"
            xml:space="preserve"
            version="1.1"
          >
            <rect
              y="0"
              x="0"
              width="250"
              height="50"
              stroke="#bbb"
              fill-opacity="0"
            ></rect>
            <text
              text-anchor="start"
              :style="{
                fontSize: submitData.fontSize,
                fontWeight: submitData.isBold ? 800 : 400,
              }"
              id="textPreview"
              y="25"
              x="0"
              :dy="(submitData.fontSize - 4) / 2"
              stroke-width="0"
              stroke="#000"
              :fill="submitData.fontColor"
            >
              {{ submitData.text }}
            </text>
          </svg></el-row
        >
      </el-col>
    </el-row>
    <el-row justify="center" style="height: 30px">
      <el-button @click="confirmEdit">{{ t("btn_configm") }}</el-button>
      <el-button @click="cancelEdit">{{
        t("tb_btn_cancel")
      }}</el-button></el-row
    >
  </el-col>
</template>
<style lang="scss" scoped>
.el-row {
  margin-bottom: 20px;
}
.el-row:last-child {
  margin-bottom: 0;
}
.el-col {
  border-radius: 4px;
}
.textClass {
  flex: 1;
  display: flex;
  justify-content: center;
  align-items: center;
  border: 1px solid #bbb;
  border-radius: 5px;
}
</style>
