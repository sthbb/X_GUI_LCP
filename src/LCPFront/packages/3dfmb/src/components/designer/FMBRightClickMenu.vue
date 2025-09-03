<script setup>
import { Select } from "@element-plus/icons-vue";
import {
  ref,
  defineExpose,
  defineEmits,
  inject,
  nextTick,
  onMounted,
  onUnmounted,
  computed,
  watch,
  provide,
} from "vue";
import { ElMessage } from "element-plus";
import { cloneDeep } from "lodash-es";
import { useContextMenuState } from "../.././hooks/contextMenuHook.js";
import copyHoleDialog from ".././component/copyHoleDialog.vue";
import editTextDialog from ".././component/editTextDialog.vue";

//是否显示或者隐藏
const _state = useContextMenuState();
//舞台数据
const stageData = inject("stageData");

const t = inject("t");

const recordDeviceLocationList = inject("recordDeviceLocationList");

//保留一个状态
const isShowCtxMenu = computed({
  set: (val) => {
    _state.value = val;
  },
  get: () => {
    return _state.value;
  },
});
const copyHoleDialogVisable = ref(false);
const editTextDialogVisable = ref(false);
provide("copyHoleDialogVisable", copyHoleDialogVisable);
provide("editTextDialogVisable", editTextDialogVisable);

const changeDevice = ref({});
const regionId = ref("");
const eqpId = ref("");
const oldEqpId = ref("");
const oldRegionId = ref("");
const laneId = ref("");
const oldlaneId = ref("");
const position = ref("");
const angleOptions = [
  {
    value: "left",
    label: "东",
  },
  {
    value: "right",
    label: "西",
  },
  {
    value: "down",
    label: "南",
  },
  {
    value: "top",
    label: "北",
  },
];
const floorInfo = ref({});
const textInfo = ref({});

const windowW = ref(document.documentElement.clientWidth);
const windowH = ref(document.documentElement.clientHeight);

const regionColor = ref();
const laneColor = ref();

//菜单样式
const ctxMenuStyle = ref({
  position: "fixed",
  top: undefined,
  left: undefined,
  zIndex: 1000,
});

//改变菜单位置
const changeMenuPosition = (evt, device) => {
  if (device.value.length >= 1) {
    isShowCtxMenu.value = true;
    copyHoleDialogVisable.value = false;
    editTextDialogVisable.value = false;
    computedPosition(evt);
    changeDevice.value = device.value[0];
    oldRegionId.value = device.value[0].regionId ?? null;
    oldlaneId.value = device.value[0].laneId ?? null;
    oldEqpId.value = cloneDeep(device.value[0].eqpId) ?? null;
    eqpId.value = cloneDeep(device.value[0].eqpId) ?? null;
    regionId.value = device.value[0].regionId ?? null;
    laneId.value = device.value[0].laneId ?? null;
    regionColor.value = device.value[0].regionColor ?? "";
    laneColor.value = device.value[0].laneColor ?? "";
    position.value = device.value[0].position ?? "";
    floorInfo.value = {};
    textInfo.value = {};
    //更新显示状态
    _state.value = true;
  } else {
    hideMenu();
  }
};

const hideMenu = () => {
  isShowCtxMenu.value = false;
  changeDevice.value = {};
  //更新显示状态
  _state.value = false;
};

const regionTypeChange = () => {
  stageData.value.layers[0].children.forEach((v) => {
    if (v.id === changeDevice.value.id) {
      v.regionId = regionId.value;
      v.laneId = "";
      laneId.value = "";
    }
  });
  stageData.value.layers[2].children.forEach((v) => {
    if (v.x == changeDevice.value.x && v.y == changeDevice.value.y) {
      v.regionId = regionId.value;
      v.laneId = "";
    }
  });
};

const eqpIdChange = () => {
  let result = false;
  if (eqpId.value != "") {
    for (let i = 0; i < stageData.value.layers[2].children.length; i++) {
      let tempEqp = stageData.value.layers[2].children[i];
      if (
        tempEqp.eqpId == eqpId.value &&
        tempEqp.eqpId != "" &&
        tempEqp.id != changeDevice.id
      ) {
        result = true;
        eqpId.value = oldEqpId.value;
        //设备编号重复
        ElMessage.warning(t("tb_eqpId_duplicated"));
        break;
      }
    }
  }
  if (!result) {
    oldEqpId.value = eqpId.value;
    changeSelectedEqpId(changeDevice.value.id, eqpId.value);
    recordDeviceLocation(eqpId.value);
    hideMenu();
  }
};

//修改设备编号
const changeSelectedEqpId = async (id, newEqpId) => {
  stageData.value.layers[2].children.forEach((v) => {
    if (v.id === id) {
      v.eqpId = newEqpId;
    }
  });
};

const recordDeviceLocation = (newEqpId) => {
  const equipment = stageData.value.layers[2].children.find(
    (v) => v.eqpId == newEqpId
  );
  if (recordDeviceLocationList.value.find((v) => v.eqpId == equipment.eqpId)) {
    recordDeviceLocationList.value.forEach((v) => {
      if (equipment.eqpId == v.eqpId) {
        v.eqpId = newEqpId;
        v.fromLane = equipment.laneId;
        v.fromRegion = equipment.laneId;
        v.toLane = equipment.laneId;
        v.toRegion = equipment.regionId;
      }
    });
  } else {
    let needRecord = {
      id: changeDevice.value.id,
      eqpId: newEqpId,
      x: equipment.x,
      y: equipment.y,
      fromRegion: equipment.regionId,
      fromLane: equipment.laneId,
      toRegion: equipment.regionId,
      toLane: equipment.laneId,
    };
    recordDeviceLocationList.value.push(needRecord);
  }
};

const laneNameChange = () => {
  stageData.value.layers[0].children.forEach((v) => {
    if (v.id === changeDevice.value.id) {
      v.laneId = laneId.value;
    }
  });
  stageData.value.layers[2].children.forEach((v) => {
    if (v.x == changeDevice.value.x && v.y == changeDevice.value.y) {
      v.laneId = laneId.value;
    }
  });
  hideMenu();
};

const laneColorchange = () => {
  console.log(laneColor.value, "laneColor.value");
  stageData.value.layers[0].children.forEach((v) => {
    if (v.id === changeDevice.value.id) {
      v.laneColor = laneColor.value ?? "";
    }
  });
};

const wallOrWindowChange = () => {
  stageData.value.layers[1].children.forEach((v) => {
    if (v.id === changeDevice.value.id) {
      v.position = position.value ?? "left";
    }
  });
};

defineExpose({
  changeMenuPosition,
  hideMenu,
});

//解决右击菜单位置靠右或靠左时被遮盖的问题
const computedPosition = (evt) => {
  nextTick(() => {
    const ctxMenuRef = document.getElementById("ctxMenuRef");

    const menuWidth = ctxMenuRef.clientWidth;
    const menuHeight = ctxMenuRef.clientHeight;

    if (windowW.value - evt.clientX > menuWidth) {
      ctxMenuStyle.value.left = `${evt.clientX}px`;
    } else {
      let differenceWidth =
        windowW.value - evt.clientX > menuWidth
          ? windowW.value - evt.clientX
          : menuWidth;
      let top = evt.clientX - differenceWidth;
      ctxMenuStyle.value.left = `${top}px`;
    }
    if (windowH.value - evt.clientY > menuHeight) {
      ctxMenuStyle.value.top = `${evt.clientY}px`;
    } else {
      let differenceHeight =
        windowH.value - evt.clientY > menuHeight
          ? windowH.value - evt.clientY
          : menuHeight;
      let left = evt.clientY - differenceHeight;
      ctxMenuStyle.value.top = `${left}px`;
    }
  });
};
const copyHoleDevices = () => {
  let needFloorNumber =
    (changeDevice.value.width / 50) * (changeDevice.value.height / 50);
  let floorList = [];
  stageData.value.layers[0].children.forEach((item) => {
    if (
      item.x >= changeDevice.value.x &&
      item.x < changeDevice.value.x + changeDevice.value.width &&
      item.y >= changeDevice.value.y &&
      item.y < changeDevice.value.y + changeDevice.value.height
    ) {
      floorList.push(item);
    }
  });
  if (floorList.length == 0) {
    //"该设备未放置在任何区域上"
    ElMessage.warning(t("tb_put_region"));
    return;
  } else if (needFloorNumber != floorList.length) {
    //该设备所需地板数量与实际地板数量不一致，无法复制
    ElMessage.warning(t("tb_fmb_alert3"));
    return;
  } else {
    floorInfo.value =
      stageData.value.layers[0].children.find(
        (item) =>
          item.x == changeDevice.value.x && item.y == changeDevice.value.y
      ) ?? {};
    if (Object.keys(floorInfo.value).length > 0) {
      copyHoleDialogVisable.value = true;
    }
  }
};
const openTextEditDialog = () => {
  editTextDialogVisable.value = true;
  textInfo.value = stageData.value.layers[4].children.find(
    (item) => item.id == changeDevice.value.id
  );
};
const emits = defineEmits([
  "lockingSelectedDevices",
  "cancleLockedDevices",
  "deleteSelectedDevices",
  "deviceCopy",
  "wallColorchange",
  "regionLayingFloors",
  "changeRegionModelType",
  "changeSelectedEqp",
]);

onMounted(() => {
  document.addEventListener("resize", () => {
    windowW.value = document.documentElement.clientWidth;
    windowH.value = document.documentElement.clientHeight;
  });
  const stageContainer = document.getElementById("stageContainer");

  stageContainer.addEventListener("scroll", () => {
    hideMenu();
  });
});

onUnmounted(() => {
  document.removeEventListener("resize", () => {});
  const stageContainer = document.getElementById("stageContainer");
  stageContainer.removeEventListener("scroll", () => {
    hideMenu();
  });
});
</script>

<template>
  <el-menu
    id="ctxMenuRef"
    v-if="isShowCtxMenu"
    :style="ctxMenuStyle"
    :collapse-transition="false"
    class="menuStyle"
    @click.stop="() => {}"
  >
    <el-menu-item v-if="changeDevice != {}" index="1">
      <div
        v-if="changeDevice.locked"
        @click="() => emits('cancleLockedDevices')"
      >
        解锁
      </div>
      <div v-else @click="() => emits('lockingSelectedDevices')">锁定</div>
    </el-menu-item>
    <el-menu-item index="3">
      <div @click="() => emits('deviceCopy', 'up')">{{ t("tb_copy_up") }}</div>
    </el-menu-item>
    <el-menu-item index="4">
      <div @click="() => emits('deviceCopy', 'down')">
        {{ t("tb_copy_down") }}
      </div>
    </el-menu-item>
    <el-menu-item index="5">
      <div @click="() => emits('deviceCopy', 'right')">
        {{ t("tb_copy_right") }}
      </div>
    </el-menu-item>
    <el-menu-item index="6">
      <div @click="() => emits('deviceCopy', 'left')">
        {{ t("tb_copy_left") }}
      </div>
    </el-menu-item>
    <el-menu-item index="15" v-if="changeDevice.elementType == 'equipment'">
      <div @click="copyHoleDevices">{{ t("tb_hole_copy") }}</div>
    </el-menu-item>
    <el-menu-item index="8">
      <div @click="() => emits('deleteSelectedDevices')">{{ t("a_del") }}</div>
    </el-menu-item>
    <el-menu-item index="2" v-if="changeDevice.dtype == 'floor'">
      <span
        >{{ t("tb_region_color") }}
        <span style="height: 30px; width: 10px">
          <!--这个是用来占位的-->
        </span>
        <el-color-picker
          v-model="regionColor"
          color-format="rgb"
          size="small"
          @change="emits('wallColorchange', regionColor)"
        >
        </el-color-picker>
      </span>
    </el-menu-item>
    <el-menu-item index="7" v-if="changeDevice.dtype == 'floor'">
      <!-- <el-menu-item index="6" v-if="changeDevice.dtype == 'lane'"> -->
      <span
        >{{ t("tb_lane_color") }}
        <span style="height: 30px; width: 10px">
          <!--这个是用来占位的-->
        </span>
        <el-color-picker
          v-model="laneColor"
          color-format="rgb"
          size="small"
          @change="laneColorchange"
        >
        </el-color-picker>
      </span>
    </el-menu-item>
    <el-menu-item index="11" v-if="changeDevice.dtype == 'floor'"
      ><span>
        {{ t("tb_region_id") }}

        <el-input
          v-model="regionId"
          style="margin-left: 5px; width: 70px"
          size="small"
        >
          <template #append>
            <el-icon @click="regionTypeChange"><Select /></el-icon>
          </template> </el-input
      ></span>
    </el-menu-item>
    <el-menu-item index="12" v-if="changeDevice.dtype == 'floor'"
      ><span>
        {{ t("tb_lane") }}

        <el-input
          v-model="laneId"
          style="margin-left: 5px; width: 83px"
          size="small"
        >
          <template #append>
            <el-icon @click="laneNameChange"><Select /></el-icon>
          </template>
        </el-input>
      </span>
    </el-menu-item>
    <el-menu-item index="13" v-if="changeDevice.elementType == 'equipment'"
      ><span>
        {{ t("tb_strip_trace_eqpId:") }}
        <el-input
          v-model="eqpId"
          style="margin-left: 5px; width: 80px"
          size="small"
        >
          <template #append>
            <el-icon @click="eqpIdChange"
              ><Select
            /></el-icon> </template></el-input
      ></span>
    </el-menu-item>
    <el-menu-item
      index="14"
      v-if="changeDevice.dtype == 'wall' || changeDevice.dtype == 'window'"
      ><span>
        {{ t("tb_position") }}
        <el-select
          v-model="position"
          style="margin-left: 5px; width: 70px"
          @change="wallOrWindowChange"
          size="small"
        >
          <el-option
            v-for="item in angleOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          /> </el-select
      ></span>
    </el-menu-item>
    <el-menu-item index="16" v-if="changeDevice.dtype == 'text'">
      <div @click="openTextEditDialog">{{ t("tb_edit_text") }}</div>
    </el-menu-item>
    <el-dialog
      v-model="copyHoleDialogVisable"
      width="400px"
      :destroy-on-close="true"
      ><copyHoleDialog
        :deviceInfo="changeDevice"
        :floorInfo="floorInfo"
        @regionLayingFloors="
          (item1, item2, item3) => {
            emits('regionLayingFloors', changeDevice, item1, item2, item3);
          }
        "
      />
    </el-dialog>
    <el-dialog
      v-model="editTextDialogVisable"
      width="600px"
      :destroy-on-close="true"
      ><editTextDialog :textInfo="textInfo" />
    </el-dialog>
  </el-menu>
</template>

<style lang="scss" scoped>
span {
  display: flex;
  align-items: center;
  height: 30px;
  width: 100%;
  font-size: 13px;
}
.menuStyle {
  border-radius: 3px;
  --el-menu-item-height: 30px;
  --el-icon-margin-left: 0;
  --el-menu-base-level-padding: 10px;
  --el-menu-item-border: 1px solid beige;
}
.el-menu-item {
  border: 1px solid rgb(230, 230, 230);
  border-radius: 1px;
  padding-right: 4px;
  :deep(.el-input-group__append) {
    padding: 0 1px;
    .el-icon {
      margin-right: 0 !important;
      font-size: 14px;
    }
  }
  div {
    width: 100%;
  }
}
</style>
