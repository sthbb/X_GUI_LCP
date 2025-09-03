<script setup>
import { ref, watch, inject, onMounted, toRef } from "vue";
import { cloneDeep } from "lodash-es";
import { ElColorPicker, ElMessage, ElMessageBox } from "element-plus";
const props = defineProps({
  deviceInfo: {},
  floorInfo: {},
});
const emits = defineEmits(["regionLayingFloors"]);
const t = inject("t");
const stageData = inject("stageData");
const copyHoleDialogVisable = inject("copyHoleDialogVisable");
const deviceInfoRef = toRef(props, "deviceInfo");
const submitData = ref({
  copyNumber: 1,
  covered: true,
  direction: "right",
});
const floorInfo = ref(cloneDeep(props.floorInfo));
const angleOptions = [
  {
    value: "top",
    label: "tb_up",
  },
  {
    value: "down",
    label: "tb_down",
  },
  {
    value: "left",
    label: "tb_left",
  },
  {
    value: "right",
    label: "tb_right",
  },
];

const confirmCopy = async () => {
  let targetRegion = { x: 0, y: 0, endX: 0, endY: 0 };
  let x = 0;
  let y = 0;
  if (submitData.value.direction == "right") {
    targetRegion.x = deviceInfoRef.value.x + deviceInfoRef.value.width;
    targetRegion.y = deviceInfoRef.value.y;
    targetRegion.endX =
      deviceInfoRef.value.x +
      deviceInfoRef.value.width * (submitData.value.copyNumber + 1);
    targetRegion.endY = deviceInfoRef.value.y + deviceInfoRef.value.height;
  } else if (submitData.value.direction == "left") {
    x =
      deviceInfoRef.value.x -
      deviceInfoRef.value.width * submitData.value.copyNumber;
    targetRegion.x = x >= 0 ? x : 0;
    targetRegion.y = deviceInfoRef.value.y;
    targetRegion.endX = deviceInfoRef.value.x;
    targetRegion.endY = deviceInfoRef.value.y + deviceInfoRef.value.height;
  } else if (submitData.value.direction == "down") {
    targetRegion.x = deviceInfoRef.value.x;
    targetRegion.y = deviceInfoRef.value.y + deviceInfoRef.value.height;
    targetRegion.endX = deviceInfoRef.value.x + deviceInfoRef.value.width;
    targetRegion.endY =
      deviceInfoRef.value.y +
      deviceInfoRef.value.height * (submitData.value.copyNumber + 1);
  } else if (submitData.value.direction == "top") {
    y =
      deviceInfoRef.value.y -
      deviceInfoRef.value.height * submitData.value.copyNumber;
    targetRegion.x = deviceInfoRef.value.x;
    targetRegion.y = y >= 0 ? y : y + deviceInfoRef.value.height;
    targetRegion.endX = deviceInfoRef.value.x + deviceInfoRef.value.width;
    targetRegion.endY = deviceInfoRef.value.y + deviceInfoRef.value.height;
  }
  if (
    targetRegion.endX > stageData.value.width ||
    targetRegion.endY > stageData.value.height
  ) {
    await ElMessageBox.confirm(
      //画布大小不足，复制设备将被限制在画布内，是否继续
      t("tb_fmb_alert7"),
      "",
      {
        confirmButtonText: t("login_button_confirm"),
        cancelButtonText: t("a_cancel"),
      }
    )
      .then(() => {
        if (submitData.value.direction == "right") {
          let xNumber = Math.floor(
            (stageData.value.width - targetRegion.x) / deviceInfoRef.value.width
          );
          targetRegion.endX =
            targetRegion.x + xNumber * deviceInfoRef.value.width;
        } else if (submitData.value.direction == "top") {
          targetRegion.y = y >= 0 ? y : y + deviceInfoRef.value.height;
          targetRegion.endY =
            targetRegion.y + yNumber * deviceInfoRef.value.height;
        }
        emits(
          "regionLayingFloors",
          floorInfo.value,
          targetRegion,
          submitData.value.covered
        );
      })
      .catch(() => {});
  } else if (y < 0 || x < 0) {
    await ElMessageBox.confirm(
      //画布大小不足，复制设备将被限制在画布内，是否继续
      t("tb_fmb_alert7"),
      "",
      {
        confirmButtonText: t("login_button_confirm"),
        cancelButtonText: t("a_cancel"),
      }
    )
      .then(() => {
        if (submitData.value.direction == "left") {
          targetRegion.x = x + deviceInfoRef.value.width;
        } else if (submitData.value.direction == "top") {
          targetRegion.y = y + deviceInfoRef.value.height;
        }
        emits(
          "regionLayingFloors",
          floorInfo.value,
          targetRegion,
          submitData.value.covered
        );
      })
      .catch(() => {});
  } else {
    emits(
      "regionLayingFloors",
      floorInfo.value,
      targetRegion,
      submitData.value.covered
    );
  }
};
const cancelCopy = () => {
  copyHoleDialogVisable.value = false;
};
</script>

<template>
  <el-form :model="submitData" label-width="110px">
    <el-form-item :label="t('tb_copy_number')">
      <el-input-number
        min="1"
        v-model="submitData.copyNumber"
      ></el-input-number>
    </el-form-item>
    <el-form-item :label="t('tb_copy_direction')">
      <el-select v-model="submitData.direction">
        <el-option
          v-for="item in angleOptions"
          :key="item.value"
          :label="t(item.label)"
          :value="item.value"
        />
      </el-select>
    </el-form-item>
    <el-form-item :label="t('tb_coverd')">
      <el-switch v-model="submitData.covered"></el-switch>
    </el-form-item>
    <el-form-item :label="t('tb_region_info')">
      <div class="infoClass">
        <div class="itemClass">
          <div class="labelClass">{{ t("tb_region") }}</div>
          <el-input v-model="floorInfo.regionId" disabled></el-input>
          <el-color-picker
            v-model="floorInfo.regionColor"
            disabled
          ></el-color-picker>
        </div>

        <div class="itemClass">
          <div class="labelClass">{{ t("tb_lane") }}</div>
          <el-input v-model="floorInfo.laneId" disabled></el-input>
          <el-color-picker
            v-model="floorInfo.laneColor"
            disabled
          ></el-color-picker>
        </div>
        <!-- 
        <div class="itemClass">
          <div>区域颜色</div>
         
        </div>

        <div class="itemClass">
          <div></div>
         
        </div> -->
      </div>
    </el-form-item>
    <el-form-item>
      <el-button @click="confirmCopy">{{ t("btn_configm") }}</el-button>
      <el-button @click="cancelCopy">{{
        t("tb_btn_cancel")
      }}</el-button></el-form-item
    >
  </el-form>
</template>
<style lang="scss" scoped>
:deep(.el-color-picker__mask) {
  background-color: rgba(255, 255, 255, 0) !important;
}

.infoClass {
  display: flex;
  flex-direction: column;
  width: 100%;
  margin: 5px;
  margin-left: 0;
}

.itemClass {
  display: flex;
  flex-direction: row;
  width: 100%;
  margin: 5px;

  .el-input {
    width: 80%;
    margin-right: 10px;
  }
}

.labelClass {
  width: 50px;
  text-align: center;
}
</style>
