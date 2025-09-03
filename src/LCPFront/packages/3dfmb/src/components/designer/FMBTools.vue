<script setup>
import { defineEmits, ref, inject, watch } from "vue";
import { ElMessage, ElMessageBox } from "element-plus";

const stageData = inject("stageData");
const preview = inject("preview");
const t = inject("t");
const showEqp = ref(true);
const regionOpend = ref(false);
const scaleValue = ref((stageData.value.scale ?? 1) * 100);
const canvasWidthValue = ref(stageData.value.width);
const canvasHeightValue = ref(stageData.value.height);

const changePreviewEvent = () => {
  preview.value = !preview.value;
};

const IsRegionDivisionEvent = () => {
  regionOpend.value = !regionOpend.value;
  emits("IsRegionDivisionEvent", regionOpend.value);
};

const isHidingEquipment = () => {
  emits("isHidingEquipment");
  showEqp.value = !showEqp.value;
};
//防抖函数
function _debounce(func, wait, immediate = false) {
  let timeout = null;
  let flag = false; // 标志func函数是否立即执行过

  function dbFn(...args) {
    let context = this;
    clearTimeout(timeout);
    if (immediate && !flag) {
      func.apply(context, args);
      flag = true; // 执行过func后要将它设为true状态
    } else {
      timeout = setTimeout(function () {
        func.apply(context, args);
        flag = false;
      }, wait);
    }
  }

  dbFn.cancel = function () {
    clearTimeout(timeout);
    timeout = null;
    flag = false;
  };

  return dbFn;
}

const scaleEvent = _debounce(
  () => {
    console.log(scaleValue, "scaleValue");
    stageData.value.scale = scaleValue.value * 0.01;
  },
  500,
  true
);
const canvasHeightChange = _debounce(
  () => {
    console.log(canvasHeightValue, "canvasHeightValue");
    stageData.value.height = canvasHeightValue.value;
  },
  500,
  true
);
const canvasWidthChange = _debounce(
  () => {
    console.log(canvasWidthValue, "canvasWidthValue");
    stageData.value.width = canvasWidthValue.value;
  },
  500,
  true
);
//保存数据
const saveThreeDFMBData = () => {
  let result;
  stageData.value.layers[2].children.forEach((v) => {
    if (v.eqpId == "") {
      result = true;
    }
  });
  if (result) {
    //您放置的设备未进行编号绑定，确认保存当前数据吗？
    ElMessageBox.confirm(t("tb_3dfmb_alert7"), "warning", {
      distinguishCancelAndClose: true,
      confirmButtonText: t("login_button_confirm"),
      cancelButtonText: t("a_cancel"),
    })
      .then(() => {
        emits("saveEditedData");
      })
      .catch(() => {});
  } else {
    emits("saveEditedData");
  }
};
watch(
  () => stageData.value.width,
  (newVal) => {
    canvasWidthValue.value = newVal;
  }
);
watch(
  () => stageData.value.height,
  (newVal) => {
    canvasHeightValue.value = newVal;
  }
);
const emits = defineEmits([
  "clearStages",
  "lockingSelectedDevices",
  "cancleLockedDevices",
  "deleteSelectedDevices",
  "IsRegionDivisionEvent",
  "rollBackOperation",
  "redoOperation",
  "showJsonDrawer",
  "editEqpInfoToolTip",
  "saveEditedData",
  "isHidingEquipment",
]);
</script>
<template>
  <div class="toolBar">
    <div v-show="!preview">
      <i
        class="fa fa-reply toolButtons"
        :title="t('tb_back')"
        @click="() => emits('rollBackOperation')"
      />
      <i
        class="fa fa-share toolButtons"
        :title="t('tb_forward')"
        @click="() => emits('redoOperation')"
      />
      <i
        :title="t('tb_locked')"
        class="fa fa-lock toolButtons"
        @click="() => emits('lockingSelectedDevices')"
      />
      <i
        class="fa fa-unlock-alt toolButtons"
        :title="t('tb_locking')"
        @click="() => emits('cancleLockedDevices')"
      />
      <i
        :title="t('a_del')"
        class="fa fa-trash toolButtons"
        @click="() => emits('deleteSelectedDevices')"
      />
      <!-- <el-icon
        class="toolButtons"
        v-if="!regionOpend"
        @click="IsRegionDivisionEvent"
        ><Crop
      /></el-icon>
      <i
        v-else
        :title="取消区域划分"
        class="fa fa-crop toolButtons"
        @click="IsRegionDivisionEvent"
      /> -->

      <i
        v-if="showEqp"
        :title="t('tb_hidden_eqp')"
        class="fa fa-crop-simple toolButtons"
        @click="isHidingEquipment"
      />
      <i
        v-else
        :title="t('tb_display_eqp')"
        class="fa fa-crop toolButtons"
        @click="isHidingEquipment"
      />
      <i
        :title="t('tb_clearn_canvas')"
        class="fa fa-eraser toolButtons"
        @click="() => emits('clearStages')"
      />
    </div>

    <div class="toolBarRight">
      <i
        v-show="preview"
        class="fa fa-cogs toolButtons"
        :title="t('tb_edit_eqpInfo')"
        @click="() => emits('editEqpInfoToolTip')"
      />
      <span class="spanStyle">{{ t("tb_canvas_scale") }}</span
      ><el-input-number
        v-model="scaleValue"
        @change="scaleEvent"
        size="small"
        class="sliderStyle"
        controls-position="right"
        :max="200"
        :min="10"
        :step="10"
      />
      <span class="spanStyle">{{ t("tb_canvas_size") }}</span
      ><el-input-number
        v-model="canvasWidthValue"
        @change="canvasWidthChange"
        controls-position="right"
        size="small"
        class="inputNumberStyle"
        :min="500"
        :step="50"
      />
      <el-icon> <Close /> </el-icon
      ><el-input-number
        v-model="canvasHeightValue"
        @change="canvasHeightChange"
        controls-position="right"
        size="small"
        class="inputNumberStyle"
        :min="500"
        :step="50"
      />
      <i
        :title="t('tb_check_json')"
        class="fa fa-file-text toolButtons"
        @click="() => emits('showJsonDrawer')"
      />
      <!-- 这个图标小一点，外边距是为了阻止图标切换，其他图标位置移动 -->
      <i
        v-if="!preview"
        :title="t('frm_item_strip_trace_preview')"
        class="fa fa-eye toolButtons"
        style="margin-left: 11px; margin-right: 11px"
        @click="changePreviewEvent"
      />
      <i
        v-else
        :title="t('tb_cancel_preview')"
        class="fa fa-eye-slash toolButtons"
        @click="changePreviewEvent"
      />
      <i
        ::title="t('btn_save')"
        class="fa fa-save toolButtons"
        @click="saveThreeDFMBData"
      />
    </div>
  </div>
</template>
<style scoped>
.toolButtons {
  font-size: 17px;
  margin-left: 10px;
  margin-right: 10px;
  padding: 0;
  color: rgb(85, 85, 85);
}

.toolButtons:hover {
  color: #409eff;
}

.toolBar {
  display: flex;
  height: 100%;
  flex-direction: row;
  justify-content: center;
  align-items: center;
  min-width: 860px;
}

.toolBarRight {
  display: flex;
  flex-direction: row;
  align-items: center;
  margin-left: auto;
}

.sliderStyle {
  width: 60px;
  margin-right: 10px;
  padding: 0;
}

:deep(.el-input-number.is-controls-right .el-input__wrapper) {
  padding-left: 0px;
  padding-right: 18px;
}

:deep(.el-input-number--small .el-input-number__decrease) {
  width: 18px;
  font-size: 12px;
}

:deep(.el-input-number--small .el-input-number__increase) {
  width: 18px;
  font-size: 12px;
}

.inputNumberStyle {
  width: 60px;
  /* --el-slider-button-size: 10px;
  --el-slider-height: 4px;
  --el-slider-button-wrapper-size: 36px;
  --el-slider-button-wrapper-offset: -16px; */
  /* margin-right: 10px; */
  padding: 0;
}

.spanStyle {
  font-size: 14px;
  margin-left: 5px;
  margin-right: 10px;
  padding: 0;
}
</style>
