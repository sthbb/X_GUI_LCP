<script setup>
import FMBTools from "./FMBTools.vue";
import FMBElementBar from "./FMBElementBar.vue";
import FMBDrawer from "./FMBDrawer.vue";
import FMBRightClickMenu from "./FMBRightClickMenu.vue";
import JsonCodeMirror from "../component/JsonCodeMirror.vue";
import { ref, onMounted, provide, inject } from "vue";
import { useTimeTravel } from "../utils/TimeTravel.js";
import eqpInofpShowDialog from "../component/eqpInofpShowDialog.vue";
const emits = defineEmits("getChangeData");
//舞台数据
const stageData = inject("stageData");
const travelMaxStep = 10;
const refFMBDrawer = ref(null);
const isShowDrawer = ref(false);
const dialogVisible = ref(false);
const timeTravel = ref(null);

onMounted(() => {
  timeTravel.value = useTimeTravel(stageData, travelMaxStep);
});

const refFMBRightClickMenu = ref(null);
//清空画布
const clearStages = () => {
  refFMBDrawer.value.clearStages();
};
const lockingSelectedDevices = () => {
  refFMBDrawer.value.lockingSelectedDevices();
};
const cancleLockedDevices = () => {
  refFMBDrawer.value.cancleLockedDevices();
};
const deleteSelectedDevices = () => {
  refFMBDrawer.value.deleteSelectedDevices();
};
const IsRegionDivisionEvent = (regionOpend) => {
  refFMBDrawer.value.IsRegionDivisionEvent(regionOpend);
};
const changeMenuPosition = (evt, device) => {
  refFMBRightClickMenu.value.changeMenuPosition(evt, device);
};
const deviceCopy = (direction) => {
  refFMBDrawer.value.deviceCopy(direction);
};
const floorColorchange = (color) => {
  refFMBDrawer.value.floorColorchange(color);
};
const regionLayingFloors = (changeDevice, floorInfo, targetRegion, covered) => {
  refFMBDrawer.value.regionLayingFloors(
    changeDevice,
    floorInfo,
    targetRegion,
    covered
  );
  refFMBRightClickMenu.value.hideMenu();
};
const getDraggingDeviceInfo = (val) => {
  refFMBDrawer.value.setDraggingDeviceInfo(val);
};
const resetDrawHelper = () => {
  refFMBDrawer.value.resetDrawHelper();
};
const recordCurrentStateSnapshot = () => {
  timeTravel.value.recordCurrentStateSnapshot();
};
const rollBackOperation = () => {
  timeTravel.value.undoRecord();
};
const redoOperation = () => {
  timeTravel.value.redoRecord();
};
//重置时间旅行对象到初始的"空"状态,实际上是需要包含第一数据帧来作栈底
const resetTimeTravel = () => {
  timeTravel.value.resetTimeTravel();
};
const showJsonDrawer = () => {
  isShowDrawer.value = true;
};
const editEqpInfoToolTip = () => {
  dialogVisible.value = true;
};
const saveEditedData = () => {
  emits("getChangeData");
};
const isHidingEquipment = () => {
  refFMBDrawer.value.isHidingEquipment();
};
</script>
<template>
  <div class="container">
    <el-container class="designer-container">
      <el-aside class="designer-aside">
        <FMBElementBar
          @onGetDraggingDeviceInfo="(val) => getDraggingDeviceInfo(val)"
          @onResetDrawHelper="resetDrawHelper()"
        />
      </el-aside>
      <el-container class="designer-container">
        <el-header class="designer-header">
          <FMBTools
            @rollBackOperation="rollBackOperation"
            @redoOperation="redoOperation"
            @clearStages="clearStages"
            @lockingSelectedDevices="lockingSelectedDevices"
            @cancleLockedDevices="cancleLockedDevices"
            @scaleEvent="(scaleValue) => scaleEvent(scaleValue)"
            @deleteSelectedDevices="deleteSelectedDevices"
            @IsRegionDivisionEvent="
              (regionOpend) => IsRegionDivisionEvent(regionOpend)
            "
            @showJsonDrawer="showJsonDrawer"
            @editEqpInfoToolTip="editEqpInfoToolTip"
            @saveEditedData="saveEditedData"
            @isHidingEquipment="isHidingEquipment"
          />
        </el-header>
        <FMBDrawer
          ref="refFMBDrawer"
          @handleDeviceClickRight="changeMenuPosition"
          @recordCurrentState="recordCurrentStateSnapshot"
          @onResetTimeTravel="resetTimeTravel"
        />
      </el-container>
    </el-container>
    <FMBRightClickMenu
      ref="refFMBRightClickMenu"
      @lockingSelectedDevices="lockingSelectedDevices"
      @cancleLockedDevices="cancleLockedDevices"
      @deviceCopy="(direction) => deviceCopy(direction)"
      @wallColorchange="(color) => floorColorchange(color)"
      @regionLayingFloors="
        (changeDevice, floorInfo, targetRegion, covered) =>
          regionLayingFloors(changeDevice, floorInfo, targetRegion, covered)
      "
      @deleteSelectedDevices="deleteSelectedDevices"
    />
    <el-drawer
      v-model="isShowDrawer"
      direction="rtl"
      :modal="true"
      :destroy-on-close="true"
      :with-header="false"
    >
      <JsonCodeMirror :modelValue="JSON.stringify(refFMBDrawer?.stageData)" />
    </el-drawer>
    <el-dialog v-model="dialogVisible" :destroy-on-close="true" width="800px">
      <eqpInofpShowDialog
        @closeDialog="dialogVisible = false"
      ></eqpInofpShowDialog>
    </el-dialog>
  </div>
</template>

<style lang="scss" scoped>
.container {
  box-sizing: border-box;
  padding: 5px;
  width: 100%;
  height: 100%;
  overflow: hidden;
}
.designer-header {
  background-color: #cecece;
  height: auto;
  min-height: 38px;
  padding: 0;
  margin-top: 0;
}

.designer-aside {
  width: 250px;
  height: 100%;
  border-right: 1px solid #d9d9d9;
}

.designer-main {
  padding: 0;
  display: flexbox;
  width: 100%;
  height: 100%;
}

.designer-container {
  padding-left: 5px;
  width: 100%;
  height: 100%;
  min-width: 860px;
  position: relative;
  overflow-x: auto;
  overflow-y: hidden;
}
</style>
