<script setup>
import { ref, defineExpose, inject, provide, h, onMounted } from "vue";
import { initData } from "../utils/initData.js";
import fmbToolTips from "../component/FMBToolTips.vue";
import FilterArea from "../component/FilterArea.vue";
import statusColor from "../component/statusColor.vue";
import { Stage, Layer, Region, ActiveRegion, Lane } from "../container";
import { ElColorPicker, ElMessage, ElMessageBox } from "element-plus";
import Device from "../device";
import { newId } from "../utils";
import { cloneDeep } from "lodash-es";

const emits = defineEmits([
  "handleDeviceClickRight",
  "recordCurrentState",
  "onResetTimeTravel",
  "isDropingDevice",
]);

const hightLightBolckStyle = ref({
  width: 0,
  height: 0,
  top: undefined,
  left: undefined,
});
//翻译方法
const t = inject("t");
//翻译方法
const showFilterArea = inject("showFilterArea");
//舞台数据
const stageData = inject("stageData");

const mode = inject("useMode");

const preview = inject("preview");

const eqpInfoList = inject("eqpInfoList");

const recordDeviceLocationList = inject("recordDeviceLocationList");

const isMouseOut = ref(false);

const isShowEqpInfo = ref(false);

const showEqp = ref(true);

//鼠标所在的设备的info
const hoverEqpInfo = ref({});

provide("hoverEqpInfo", hoverEqpInfo);

//画布
const stage = ref(null);

//吸附位置左上角坐标
const coordinate = ref({});

//是否正在拖动
const isDragging = ref(false);

//多选的元素集合
const selectingDevices = ref([]);

//锁定的元素集合
const lockingDevices = ref([]);

//临时区域
const tempRegion = ref({});

//选中区域集合
const regionCollection = ref([]);
//防抖
const _debounce = ref(false);
//选中弄集合
const laneCollection = ref([]);

const toolTipPosition = ref({
  tipX: 0,
  tipY: 0,
});
//正在拖动的元素
const draggingDevice = ref();

//被拖拽之前的位置记录
const draggingEqpuiment = ref();

//是否需要触发鼠标移动事件
const isTriggerMouseMoveEvent = ref(false);

//是否正在画区域
const isDrawingRegion = ref(false);

//是否开启区域划分功能
const isRegionDivision = ref(false);

//设置正在拖动的元素
const setDraggingDeviceInfo = (val) => {
  draggingDevice.value = val;
};

//从元素栏拖拽元素到画布上
const handleDragOver = (evt) => {
  if (mode.value == "run") return;
  if (draggingDevice.value != null) {
    stage.value.updateDrawHelper(draggingDevice, evt);
  } else {
    resetDrawHelper();
  }
};

//从元素栏拖拽元素放置到画布上
const handleDrop = (evt) => {
  if (mode.value == "run") return;
  if (preview.value) {
    resetDrawHelper();
    cancelDeviceSelected();
    // "已开启预览功能，暂不允许放置元素"
    ElMessage.warning(t("tb_3dfmb_alert1"));
    return;
  }
  // if (isRegionDivision.value) {
  //   resetDrawHelper();
  //   ElMessage.warning("已开启区域划分功能，暂不允许放置元素");
  //   return;
  // }
  //清空除拖拽元素外的其他选中状态
  cancelDeviceSelected();
  const item = evt.dataTransfer.getData("dragitem");

  if (!item == "") {
    const dragitem = JSON.parse(evt.dataTransfer.getData("dragitem"));
    //获取辅助格坐标
    stage.value.getRectCenterCoordinate();
    let isPutSuccess = true;
    //拖拽数据同步，方便其他方法获取数据

    if (dragitem.elementType === "equipment") {
      draggingDevice.value = {
        elementType: dragitem.elementType,
        laneId: "",
        regionId: "",
        eqpType: dragitem.modelType,
        modelId: dragitem.dtype,
        dtype: dragitem.dtype,
        eqpId: "",
        id: newId(),
        x: coordinate.value.x,
        y: coordinate.value.y,
        selected: true,
        width: dragitem.width,
        height: dragitem.height,
        imageUrl: dragitem.imageUrl,
        locked: false,
      };
      isPutSuccess = handleDropEqpDevice();
    } else if (dragitem.elementType === "infrastructure") {
      if (dragitem.dtype == "text") {
        draggingDevice.value = {
          elementType: "infrastructure",
          dtype: "text",
          id: newId(),
          x: coordinate.value.x,
          y: coordinate.value.y,
          selected: false,
          width: 50,
          height: 50,
          locked: false,
          fontColor: "#000",
          fontSize: 18,
          isBold: false,
          text: "文本",
        };
      } else {
        draggingDevice.value = {
          elementType: dragitem.elementType,
          laneId: "",
          regionId: "",
          dtype: dragitem.dtype,
          eqpId: "",
          id: newId(),
          x: coordinate.value.x,
          y: coordinate.value.y,
          selected: true,
          width: dragitem.width,
          height: dragitem.height,
          imageUrl: dragitem.imageUrl,
          locked: false,
          regionColor: "#bcbcbc",
          laneColor: "#bcbcbc",
        };
      }

      handleDropInfDevice();
    }
    if (isPutSuccess) {
      selectingDevices.value.push(draggingDevice.value);
      changeEquipmentInfo();
      //记录操作
      recordCurrentStateSnapshot();
    }
  }

  resetDrawHelper();
  //清除正在拖拽的元素
  draggingDevice.value = null;
};

//取消所有选中状态
const cancelDeviceSelected = (res = true) => {
  stageData.value.layers.forEach((layer) => {
    layer.children.forEach((device) => {
      device.selected = false;
    });
  });
  // stageData.value.regions.forEach((region) => {
  //   region.selected = false;
  // });
  // stageData.value.lanes.forEach((lane) => {
  //   lane.selected = false;
  // });

  //清除正在拖拽的元素
  if (res) {
    draggingDevice.value = null;
  }

  selectingDevices.value = [];
  // regionCollection.value = [];
  // laneCollection.value = [];
};

//设置某元素选中状态
const confrimDeviceSelected = (id) => {
  stageData.value.layers.forEach((layer) => {
    layer.children.forEach((v) => {
      if (v.id === id) {
        v.selected = true;
      }
    });
  });
};

//左键点击选中
const handleDeviceClickLeft = (evt, device) => {
  evt.stopPropagation();
  if (mode.value == "run") return;
  if (preview.value) {
    return;
  }
  //阻止ctrl click事件
  if (!evt.ctrlKey) {
    //取消所有设备的选中状态
    cancelDeviceSelected();
    //选中当前设备
    device.selected = !device.selected;
    selectingDevices.value.push(device);
    clearRiClickMeune();
  }
};

//右键点击选中
const handleDeviceClickRight = (evt, device) => {
  evt.stopPropagation();
  evt.preventDefault();
  if (preview.value) {
    return;
  }
  if (mode.value == "run") return;
  //阻止ctrl click事件
  if (!evt.ctrlKey) {
    //取消所有设备的选中状态
    cancelDeviceSelected();
    //选中当前设备
    device.selected = true;
    console.log(device, "device");
    selectingDevices.value.unshift(cloneDeep(device));
    console.log(selectingDevices, "selectingDevices");

    emits("handleDeviceClickRight", evt, selectingDevices);
  }
};

//点击画布空白处，清空所有选中
const handleStageClickLeft = (evt) => {
  //取消所有选中
  cancelDeviceSelected();
  //隐藏右击菜单
  clearRiClickMeune();
};

//舞台内元素开始拖动
const handleDeviceMouseDown = (evt, device) => {
  evt.stopPropagation();
  if (mode.value == "run") return;
  if (preview.value) {
    resetDrawHelper();
    return;
  }
  //记录拖拽的元素(被锁定的不记录)
  if (device.locked === false && device.selected === true) {
    draggingDevice.value = device;
    draggingEqpuiment.value = cloneDeep(device);
    console.log(draggingDevice, "draggingDevice");
  }
};

//舞台内元素结束拖动
const handleDeviceMouseUp = (evt, device) => {
  evt.stopPropagation();
  if (mode.value == "run") return;
  if (!evt.ctrlKey && isDragging.value == true) {
    if (draggingDevice.value != null) {
      stage.value.getRectCenterCoordinate();
      //吸附到辅助格内
      draggingDevice.value.x = coordinate.value.x;
      draggingDevice.value.y = coordinate.value.y;
      if (draggingDevice.value.dtype.search("floor") != -1) {
        let res = checkingDuplicateElements(draggingDevice.value);
        // let putRegion = 0;
        // if (putRegion == 4) {
        //   draggingDevice.value.x = draggingEqpuiment.value.x;
        //   draggingDevice.value.y = draggingEqpuiment.value.y;
        //   console.log(putRegion, "该区域型号限制不通过");
        // }
        if (res) {
          draggingDevice.value.x = draggingEqpuiment.value.x;
          draggingDevice.value.y = draggingEqpuiment.value.y;
          //"该位置已有地板，放置失败"
          ElMessage.warning(t("tb_3dfmb_alert2"));
        } else {
          // getDraggingFloorPoints();
          changeEquipmentInfoByFloor();
          recordCurrentStateSnapshot();
        }
      } else if (draggingDevice.value.dtype === "wall") {
        // getDraggingWallPoints();
        recordCurrentStateSnapshot();
      } else if (
        draggingDevice.value.dtype.search("monitor") != -1 ||
        draggingDevice.value.dtype === "fireHydrant"
      ) {
        getDraggingMonitorPoints();
        recordCurrentStateSnapshot();
      } else if (draggingDevice.value.elementType == "equipment") {
        // let putRegion = judgeIsPutRegion();
        let res = checkingDuplicateElements(draggingDevice.value);
        // let putRegion = 0;
        // if (putRegion == 4) {
        //   draggingDevice.value.x = draggingEqpuiment.value.x;
        //   draggingDevice.value.y = draggingEqpuiment.value.y;
        //   console.log(putRegion, "该区域型号限制不通过");
        // }
        if (res) {
          draggingDevice.value.x = draggingEqpuiment.value.x;
          draggingDevice.value.y = draggingEqpuiment.value.y;
          // "该位置已有设备，放置失败"
          ElMessage.warning(t("tb_3dfmb_alert3"));
        } else {
          changeEquipmentInfo();
          recordDeviceLocation();
          recordCurrentStateSnapshot();
        }
      }
    }
  }
  //清除正在拖拽的元素
  draggingDevice.value = null;
  //清除存储的辅助格的坐标
  coordinate.value = {};
  //清除存储的旧数据
  draggingEqpuiment.value = {};
  //取消拖动
  isDragging.value = false;
  //清除辅助线
  resetDrawHelper();
};
//设备==》区域
const changeEquipmentInfo = () => {
  var area = stageData.value.layers[0].children.find(
    (v) => v.x == draggingDevice.value.x && v.y == draggingDevice.value.y
  );
  if (area) {
    stageData.value.layers[2].children.forEach((equipment) => {
      if (equipment.id == draggingDevice.value.id) {
        equipment.regionId = area.regionId;
        equipment.laneId = area.laneId;
      }
    });
  } else {
    stageData.value.layers[2].children.forEach((equipment) => {
      if (equipment.id == draggingDevice.value.id) {
        equipment.regionId = "";
        equipment.laneId = "";
      }
    });
  }
};
//区域==》设备
const changeEquipmentInfoByFloor = () => {
  var equipment = stageData.value.layers[2].children.find(
    (v) => v.x == draggingDevice.value.x && v.y == draggingDevice.value.y
  );
  var floor = stageData.value.layers[0].children.find(
    (v) => v.x == draggingDevice.value.x && v.y == draggingDevice.value.y
  );
  if (equipment) {
    stageData.value.layers[2].children.forEach((eqp) => {
      if (eqp.id == equipment.id) {
        eqp.regionId = floor.regionId;
        eqp.laneId = floor.laneId;
      }
    });
  } else {
    stageData.value.layers[2].children.forEach((eqp) => {
      if (eqp.id == draggingDevice.value.id) {
        eqp.regionId = "";
        eqp.laneId = "";
      }
    });
  }
};

//更新元素位置
const handleStageMouseMove = (evt) => {
  if (mode.value == "run") return;
  if (draggingDevice.value != null) {
    isDragging.value = true;
    //将移动元素的原点转移到元素中心（默认在元素左上角）
    draggingDevice.value.x = evt.offsetX - draggingDevice.value.width / 2;
    draggingDevice.value.y = evt.offsetY - draggingDevice.value.height / 2;
    if (draggingDevice.value.dtype.search("floor") != -1) {
    } else if (draggingDevice.value.dtype === "wall") {
      calculateAngle();
    }
    if (!_debounce.value) {
      _debounce.value = true;
      console.log("更新画布");
      stage.value.updateDrawHelper(draggingDevice, evt);
      window.setTimeout(() => {
        _debounce.value = false;
      }, 300);
    }
  }
  //  else if (isRegionDivision.value && isDrawingRegion.value) {
  //   if (!!tempRegion.value.mouseX) {
  //     isTriggerMouseMoveEvent.value = true;
  //     tempRegion.value.activeWidth = Math.abs(
  //       tempRegion.value.mouseX - evt.offsetX
  //     );
  //     tempRegion.value.activeHeight = Math.abs(
  //       tempRegion.value.mouseY - evt.offsetY
  //     );
  //     tempRegion.value.startX = Math.min(tempRegion.value.mouseX, evt.offsetX);
  //     tempRegion.value.startY = Math.min(tempRegion.value.mouseY, evt.offsetY);
  //   } else {
  //     tempRegion.value = {};
  //   }
  // }
  else {
    resetDrawHelper();
  }
};

//鼠标在元素上
const handleDeviceMouseover = async (evt, device) => {
  if (!preview.value) {
    return;
  }
  evt.stopPropagation();
  evt.stopImmediatePropagation();
  if (device.elementType != "equipment") return;
  toolTipPosition.value = {
    tipX: (device.x + (device.width * 2) / 3) * stageData.value.scale,
    tipY: (device.y + (device.height * 2) / 3) * stageData.value.scale,
  };

  hightLightBolckStyle.value.top = device.y * stageData.value.scale + "px";
  hightLightBolckStyle.value.left = device.x * stageData.value.scale + "px";
  hightLightBolckStyle.value.width =
    device.width * stageData.value.scale + "px";
  hightLightBolckStyle.value.height =
    device.height * stageData.value.scale + "px";

  if (device.eqpId == "") return;

  hoverEqpInfo.value =
    eqpInfoList.value.find((item) => item.EQP_ID == device.eqpId) ?? {};

  isMouseOut.value = false;

  isShowEqpInfo.value = true;
};

//鼠标从元素上移出
const handleDeviceMouseout = (evt, device) => {
  isMouseOut.value = true;
  hightLightBolckStyle.value.top = 0;
  hightLightBolckStyle.value.left = 0;
  hightLightBolckStyle.value.width = 0;
  hightLightBolckStyle.value.height = 0;
  hoverEqpInfo.value = {};
  isShowEqpInfo.value = false;
};

//清空画图辅助线
const resetDrawHelper = async () => {
  await stage.value.resetDrawHelper();
};

// //处理区域划分（鼠标落下）
// const handleStageMouseDown = (evt) => {
//   if (preview.value || evt.button == 2) {
//     return;
//   }
//   if (isRegionDivision.value) {
//     isDrawingRegion.value = true;
//     tempRegion.value = {
//       dtype: "region",
//       regionId: "",
//       id: newId(),
//       x: evt.offsetX - 25 > 0 ? evt.offsetX - 25 : 0,
//       y: evt.offsetY - 25 > 0 ? evt.offsetY - 25 : 0,
//       startX: evt.offsetX,
//       startY: evt.offsetY,
//       mouseX: evt.offsetX,
//       mouseY: evt.offsetY,
//       endX: 0,
//       endY: 0,
//       width: 50,
//       height: 50,
//       activeWidth: 0,
//       activeHeight: 0,
//       regionColor: "#469938",
//     };
//   }
// };

// //处理区域划分（鼠标弹起）
// const handStageMouseUp = (evt) => {
//   if (isTriggerMouseMoveEvent.value === true && tempRegion.value != {}) {
//     const startX =
//       Math.floor(Math.min(tempRegion.value.mouseX, evt.offsetX) / 50) * 50;
//     const startY =
//       Math.floor(Math.min(tempRegion.value.mouseY, evt.offsetY) / 50) * 50;
//     const endX =
//       Math.ceil(Math.max(tempRegion.value.mouseX, evt.offsetX) / 50) * 50;
//     const endY =
//       Math.ceil(Math.max(tempRegion.value.mouseY, evt.offsetY) / 50) * 50;
//     const tempRegionWidth = Math.abs(endX - startX);
//     const tempRegionheight = Math.abs(startY - endY);
//     if (tempRegionWidth > 50 || tempRegionheight > 50) {
//       //修正起点
//       tempRegion.value.x = startX;
//       tempRegion.value.y = startY;
//       tempRegion.value.endX = endX;
//       tempRegion.value.endY = endY;
//       //计算所选区域宽高
//       tempRegion.value["width"] = endX - startX;
//       tempRegion.value["height"] = endY - startY;

//       //判断所选区域是否合法
//       let result = false;

//       let inside = false;
//       let laneResult = false;
//       //判断是否有重合区域
//       for (let i = 0; i < stageData.value.regions.length; i++) {
//         const region = stageData.value.regions[i];
//         result = rectanglesIntersect(region, tempRegion.value);
//         if (result) {
//           inside = isRectangleInside(tempRegion.value, region);
//           if (inside) {
//             tempRegion.value.dtype = "lane";
//             tempRegion.value.parentRegionId = region.id;
//             tempRegion.value.parentRegion = region.regionId;
//             for (let j = 0; j < stageData.value.lanes.length; j++) {
//               laneResult = rectanglesIntersect(
//                 stageData.value.lanes[j],
//                 tempRegion.value
//               );
//               if (laneResult) {
//                 ElMessage.error("该弄与已有弄有重合，创建失败");
//                 break;
//               }
//             }
//             if (!laneResult) {
//               stageData.value.lanes.push(tempRegion.value);
//               recordCurrentStateSnapshot();
//               break;
//             }
//           } else {
//             ElMessage.error("该弄不合法，创建失败");
//           }
//         }
//       }
//       if (!result) {
//         stageData.value.regions.push(tempRegion.value);
//         recordCurrentStateSnapshot();
//       }
//     }
//   }
//   //不管是否创建成功，tempRegion必须置空
//   tempRegion.value = {};
//   isDrawingRegion.value = false;
//   isTriggerMouseMoveEvent.value = false;
// };

// const isRectangleInside = (rectangleA, rectangleB) => {
//   // 获取矩形A和矩形B的坐标信息
//   const { x: Ax, y: Ay, endX: AendX, endY: AendY } = rectangleA;
//   const { x: Bx, y: By, endX: BendX, endY: BendY } = rectangleB;
//   // 检查矩形A的四个角点是否在矩形B内部(无重合的边)
//   let isInside = Ax >= Bx && AendX <= BendX && Ay >= By && AendY <= BendY;

//   // 判断矩形A是否与矩形B重叠
//   let isAllEdgesOverlap =
//     Ax == Bx && AendX == BendX && Ay == By && AendY == BendY;

//   isInside = isAllEdgesOverlap ? false : isInside;
//   // 返回判断结果
//   return isInside;
// };

//判断矩形是否重叠 true为重叠
const rectanglesIntersect = (region, regiontemp) => {
  // 获取矩形1的边界
  const rectangle1 = region;

  // 获取矩形2的边界
  const rectangle2 = regiontemp;

  // 比较两个矩形的左边界位置
  if (rectangle1.endX <= rectangle2.x || rectangle2.endX <= rectangle1.x) {
    return false;
  }

  // 比较两个矩形的右边界位置
  if (rectangle1.x >= rectangle2.endX || rectangle2.x >= rectangle1.endX) {
    return false;
  }

  // 比较两个矩形的上边界位置
  if (rectangle1.endY <= rectangle2.y || rectangle2.endY <= rectangle1.y) {
    return false;
  }

  // 比较两个矩形的下边界位置
  if (rectangle1.y >= rectangle2.endY || rectangle2.y >= rectangle1.endY) {
    return false;
  }

  // 如果以上四个条件都不满足，则说明两个矩形有重叠部分
  return true;
};

//ctrl click 多选
const handleDeviceClickCtrl = (evt, device) => {
  if (mode.value == "run") return;
  device.selected = true;
  selectingDevices.value.push(device);
};

//清空画布
const clearStages = async () => {
  if (
    // stageData.value.regions.length == 0 &&
    stageData.value.layers[0].children.length == 0 &&
    stageData.value.layers[1].children.length == 0 &&
    stageData.value.layers[2].children.length == 0 &&
    stageData.value.layers[3].children.length == 0 &&
    stageData.value.layers[4].children.length == 0
  ) {
    // 画布为空
    ElMessage.warning(t("tb_3dfmb_alert4"));
    return;
  }
  //此操作无法撤回，请问是否清空画布
  await ElMessageBox.confirm(t("tb_3dfmb_alert5"), "", {
    confirmButtonText: t("login_button_confirm"),
    cancelButtonText: t("a_cancel"),
  })
    .then(() => {
      stageData.value.layers[0].children = [];
      stageData.value.layers[1].children = [];
      stageData.value.layers[2].children = [];
      stageData.value.layers[3].children = [];
      stageData.value.layers[4].children = [];
      resetTimeTravel();
    })
    .catch(() => {});
};

//锁定选中元素
const lockingSelectedDevices = () => {
  for (let i = 0; i < selectingDevices.value.length; i++) {
    stageData.value.layers.forEach((layer) => {
      layer.children.forEach((element) => {
        if (element.id === selectingDevices.value[i].id) {
          element.locked = true;
        }
      });
    });
    selectingDevices.value[i].locked = true;
    lockingDevices.value.push(selectingDevices.value[i]);
  }
  // for (let i = 0; i < regionCollection.value.length; i++) {
  //   regionCollection.value[i].locked = true;
  //   lockingDevices.value.push(regionCollection.value[i]);
  // }
  // for (let i = 0; i < laneCollection.value.length; i++) {
  //   laneCollection.value[i].locked = true;
  //   lockingDevices.value.push(laneCollection.value[i]);
  // }
};

//解锁选中元素
const cancleLockedDevices = () => {
  for (let i = 0; i < selectingDevices.value.length; i++) {
    stageData.value.layers.forEach((layer) => {
      layer.children.forEach((element) => {
        if (element.id === selectingDevices.value[i].id) {
          element.locked = false;
        }
      });
    });
    selectingDevices.value[i].locked = false;
    lockingDevices.value = lockingDevices.value.filter(
      (item) => item !== selectingDevices.value[i]
    );
  }
  // for (let j = 0; j < regionCollection.value.length; j++) {
  //   regionCollection.value[j].locked = false;
  //   lockingDevices.value = lockingDevices.value.filter(
  //     (item) => item !== regionCollection.value[j]
  //   );
  // }
  // for (let j = 0; j < laneCollection.value.length; j++) {
  //   laneCollection.value[j].locked = false;
  //   lockingDevices.value = lockingDevices.value.filter(
  //     (item) => item !== laneCollection.value[j]
  //   );
  // }
  console.log(stageData.value, "stageData");
};

//删除选中元素
const deleteSelectedDevices = (evt) => {
  //筛选可删除的数据
  const deleteDevices = selectingDevices.value.filter(
    (item) => item.locked !== true
  );
  //在元数据中删除元素（除了区域）
  for (let i = 0; i < deleteDevices.length; i++) {
    if (!deleteDevices[i].locked) {
      for (let j = 0; j < stageData.value.layers.length; j++) {
        stageData.value.layers[j].children = stageData.value.layers[
          j
        ].children.filter((item) => item.id !== deleteDevices[i].id);
      }
    }
  }
  // //删除被选中区域
  // for (let i = 0; i < regionCollection.value.length; i++) {
  //   if (!regionCollection.value[i].locked) {
  //     stageData.value.regions = stageData.value.regions.filter(
  //       (item) => item.id !== regionCollection.value[i].id
  //     );
  //   }
  // }
  // //删除被选中区域
  // for (let i = 0; i < laneCollection.value.length; i++) {
  //   if (!laneCollection.value[i].locked) {
  //     stageData.value.lanes = stageData.value.lanes.filter(
  //       (item) => item.id !== laneCollection.value[i].id
  //     );
  //   }
  // }
  //在被选中的元素中删除已删除的数据
  selectingDevices.value = [];
  //在被选中的区域中删除已删除的数据
  // regionCollection.value = [];
  // laneCollection.value = [];
  clearRiClickMeune();
  //记录操作
  recordCurrentStateSnapshot();
};

//向上下左右复制
const deviceCopy = (direction) => {
  if (selectingDevices.value.length === 1) {
    let newDevice = JSON.parse(JSON.stringify(selectingDevices.value[0]));
    newDevice.id = newId();
    if (newDevice.elementType == "equipment") {
      newDevice.eqpId = "";
      newDevice.regionId = "";
      newDevice.laneId = "";
    }
    if (direction === "up") {
      newDevice.x = newDevice.x;
      newDevice.y =
        newDevice.y - (newDevice.height <= 50 ? 50 : newDevice.height);
    } else if (direction === "down") {
      newDevice.x = newDevice.x;
      newDevice.y =
        newDevice.y + (newDevice.height <= 50 ? 50 : newDevice.height);
    } else if (direction === "left") {
      newDevice.x =
        newDevice.x - (newDevice.width <= 50 ? 50 : newDevice.width);
      newDevice.y = newDevice.y;
    } else if (direction === "right") {
      newDevice.x =
        newDevice.x + (newDevice.width <= 50 ? 50 : newDevice.width);
      newDevice.y = newDevice.y;
    }

    draggingDevice.value = newDevice;
    dropDevice();
  }
};

//开启/关闭区域划分功能
const IsRegionDivisionEvent = (regionOpend) => {
  isRegionDivision.value = regionOpend;
};

//获取吸附格子坐标
const getRectCenterCoordinate = (evt) => {
  coordinate.value = evt;
};

// //计算画地板的坐标集合（一块）不支持多块
// const getDraggingFloorPoints = () => {};

// //计算画墙壁的坐标
// const getDraggingWallPoints = () => {
//   calculateAngle();
// };

//计算并放置设备相关信息
const handleDropEqpDevice = async () => {
  let res = checkingDuplicateElements(draggingDevice.value);
  // let putRegion = 0;
  // if (putRegion == 4) {
  //   draggingDevice.value.x = draggingEqpuiment.value.x;
  //   draggingDevice.value.y = draggingEqpuiment.value.y;
  //   console.log(putRegion, "该区域型号限制不通过");
  // }
  if (res) {
    //"该位置已有设备，放置失败"
    ElMessage.warning(t("tb_3dfmb_alert3"));
    return false;
  } else {
    const needPush = cloneDeep(draggingDevice.value);
    stageData.value.layers[2].children.push(needPush);
    return true;
  }
};

// //判断设备是否放置在区域的四种情况
// const judgeIsPutRegion = () => {
//   //1==>不在任何区域内，
//   //2==>在某区域内，且区域型号限制通过
//   //3==>在某区域内，但该区域无型号限制
//   //4==>在某区域内，且该区域型号限制不通过
//   let putRegion = 1;
//   const tempEquipment = {
//     x: draggingDevice.value.x,
//     y: draggingDevice.value.y,
//     endX: draggingDevice.value.x + draggingDevice.value.width,
//     endY: draggingDevice.value.y + draggingDevice.value.height,
//   };
//   for (let a = 0; a < stageData.value.regions.length; a++) {
//     if (rectanglesIntersect(tempEquipment, stageData.value.regions[a])) {
//       if (
//         draggingDevice.value.regionId === stageData.value.regions[a].regionId
//       ) {
//         // 在某区域内，且区域型号限制
//         putRegion = 1;
//         break;
//       } else if (stageData.value.regions[a].regionId == "") {
//         putRegion = 3;
//         break;
//       } else {
//         putRegion = 4;
//         ElMessage.warning(
//           `${
//             "区域限制，请放入" +
//             stageData.value.regions[a].regionId +
//             "类型的设备"
//           }`
//         );
//         break;
//       }
//     }
//   }
//   return putRegion;
// };

//修改地板颜色
const changeSelectedColor = async (id, newVal) => {
  stageData.value.layers[0].children.forEach((v) => {
    if (v.id === id) {
      v.regionColor = newVal ? newVal : "rgb(255,255,255)";
    }
  });
};

//计算摄像头、消防栓相关信息
const getDraggingMonitorPoints = () => {
  draggingDevice.value.x = draggingDevice.value.x;
  draggingDevice.value.y = draggingDevice.value.y;
  // if (draggingDevice.value.position === "left") {
  //   draggingDevice.value.x = draggingDevice.value.x - 10;
  //   draggingDevice.value.y = draggingDevice.value.y - 10;
  // } else if (draggingDevice.value.position === "center") {
  //   let paddingWidth = Math.abs(50 - draggingDevice.value.width) / 2;
  //   let paddingHeight = Math.abs(50 - draggingDevice.value.height) / 2;
  //   draggingDevice.value.x = draggingDevice.value.x;
  //   draggingDevice.value.y = draggingDevice.value.y;
  // } else {
  //   draggingDevice.value.x = draggingDevice.value.x + 20;
  //   draggingDevice.value.y = draggingDevice.value.y + 10;
  // }
};

//计算并放置基础设施相关信息
const handleDropInfDevice = () => {
  const res = checkingDuplicateElements(draggingDevice.value);
  if (res) {
    //当前位置元素重复，创建失败
    ElMessage.error(t("tb_3dfmb_alert6"));
    draggingDevice.value = null;

    //清除辅助线
    resetDrawHelper();
    return;
  }
  const needPush = cloneDeep(draggingDevice.value);
  if (
    draggingDevice.value.dtype.search("floor") != -1 ||
    draggingDevice.value.dtype === "door"
  ) {
    // getDraggingFloorPoints();

    stageData.value.layers[0].children.push(needPush);
    changeEquipmentInfoByFloor();
  } else if (
    draggingDevice.value.dtype === "wall" ||
    draggingDevice.value.dtype === "window"
  ) {
    // getDraggingWallPoints();
    stageData.value.layers[1].children.push(needPush);
  } else if (draggingDevice.value.dtype === "text") {
    // getDraggingWallPoints();
    stageData.value.layers[4].children.push(needPush);
  } else if (
    draggingDevice.value.dtype.search("monitor") != -1 ||
    draggingDevice.value.dtype === "fireHydrant"
  ) {
    getDraggingMonitorPoints();
    //坐标特殊，再次判断
    const result = checkingDuplicateElements(draggingDevice.value);
    if (result) {
      ElMessage.error(t("tb_3dfmb_alert6"));
      draggingDevice.value = null;

      //清除辅助线
      resetDrawHelper();
      return;
    }
    stageData.value.layers[3].children.push(needPush);
  }
};

//复制元素放置
const dropDevice = async () => {
  const res = checkingDuplicateElements(draggingDevice.value);
  let isPutSuccess = true;
  if (res) {
    ElMessage.error(t("tb_3dfmb_alert6"));
  } else {
    if (draggingDevice.value.elementType === "equipment") {
      isPutSuccess = await handleDropEqpDevice();
    } else if (draggingDevice.value.elementType === "infrastructure") {
      if (
        draggingDevice.value.dtype.search("floor") != -1 ||
        draggingDevice.value.dtype === "door"
      ) {
        stageData.value.layers[0].children.push(draggingDevice.value);
        changeEquipmentInfoByFloor();
      } else if (
        draggingDevice.value.dtype === "wall" ||
        draggingDevice.value.dtype === "window"
      ) {
        stageData.value.layers[1].children.push(draggingDevice.value);
      } else if (
        draggingDevice.value.dtype.search("monitor") != -1 ||
        draggingDevice.value.dtype === "fireHydrant"
      ) {
        stageData.value.layers[3].children.push(draggingDevice.value);
      } else if (draggingDevice.value.dtype === "text") {
        stageData.value.layers[4].children.push(draggingDevice.value);
      }
    }
    //记录操作步骤
    if (isPutSuccess) {
      changeEquipmentInfo();
      recordCurrentStateSnapshot();
      cancelDeviceSelected(false);
      confrimDeviceSelected(draggingDevice.value.id);
      selectingDevices.value.push(draggingDevice.value);
    }
  }
  draggingDevice.value = null;
  //清除辅助线
  resetDrawHelper();
};

//计算角度
const calculateAngle = () => {
  if (draggingDevice.value.position === "top") {
    draggingDevice.value["angle"] = 0;
  } else if (draggingDevice.value.position === "right") {
    draggingDevice.value["angle"] = 90;
  } else if (draggingDevice.value.position === "down") {
    draggingDevice.value["angle"] = 180;
  } else if (draggingDevice.value.position === "left") {
    draggingDevice.value["angle"] = 270;
  }
};

// //选中区域
// const handleRegionClickLeft = (evt, selectedRegion) => {
//   evt.stopImmediatePropagation();
//   cancelDeviceSelected();
//   selectedRegion.selected = true;
//   tempRegion.value = {};
//   draggingDevice.value = null;
//   regionCollection.value.push(selectedRegion);
//   clearRiClickMeune();
//   resetDrawHelper();
// };

// //区域右击
// const handleRegionClickRight = (evt, region) => {
//   evt.stopPropagation();
//   evt.preventDefault();
//   tempRegion.value = {};
//   emits("handleDeviceClickRight", evt, regionCollection);
//   resetDrawHelper();
// };

// //选中弄
// const handlelLaneClickLeft = (evt, selectedLane) => {
//   evt.stopImmediatePropagation();
//   cancelDeviceSelected();
//   selectedLane.selected = true;
//   tempRegion.value = {};
//   draggingDevice.value = null;
//   laneCollection.value.push(selectedLane);
//   clearRiClickMeune();
//   resetDrawHelper();
// };

// //右击弄
// const handleLaneClickRight = (evt, selectedLane) => {
//   evt.stopPropagation();
//   evt.preventDefault();
//   tempRegion.value = {};
//   emits("handleDeviceClickRight", evt, laneCollection);
//   resetDrawHelper();
// };

//地板换色
const floorColorchange = (regionColor) => {
  for (let i = 0; i < selectingDevices.value.length; i++) {
    changeSelectedColor(selectingDevices.value[i].id, regionColor);
  }
  //记录操作
  recordCurrentStateSnapshot();
};

//整体复制
const regionLayingFloors = (
  equipmentInfo,
  floorInfo,
  currentRegion,
  covered
) => {
  const startX = currentRegion.x;
  const startY = currentRegion.y;
  const endX = currentRegion.endX;
  const endY = currentRegion.endY;
  const originEquipment = cloneDeep(equipmentInfo);
  for (let i = startX; i < endX; i = i + 50) {
    for (let j = startY; j < endY; j = j + 50) {
      const tempFloor = {
        elementType: "infrastructure",
        dtype: "floor",
        id: newId(),
        x: i,
        y: j,
        selected: false,
        width: 50,
        height: 50,
        imageUrl: null,
        locked: false,
        regionColor: floorInfo.regionColor,
        laneColor: floorInfo.laneColor,
        regionId: floorInfo.regionId,
        laneId: floorInfo.laneId,
      };
      //判断地板是否重复
      let result = false;
      for (let a = 0; a < stageData.value.layers[0].children.length; a++) {
        result =
          stageData.value.layers[0].children[a].x == tempFloor.x &&
          stageData.value.layers[0].children[a].y == tempFloor.y;

        if (result) {
          break;
        }
      }
      if (!result) {
        stageData.value.layers[0].children.push(tempFloor);
      } else {
        if (covered) {
          stageData.value.layers[0].children.forEach((floor) => {
            if (floor.x == tempFloor.x && floor.y == tempFloor.y) {
              floor.regionColor = floorInfo.regionColor;
              floor.laneColor = floorInfo.laneColor;
              floor.regionId = floorInfo.regionId;
              floor.laneId = floorInfo.laneId;
            }
          });
        }
      }
    }
  }
  for (let i = startX; i < endX; i = i + originEquipment.width) {
    for (let j = startY; j < endY; j = j + originEquipment.height) {
      const tempEquipment = {
        elementType: originEquipment.elementType,
        laneId: originEquipment.laneId,
        regionId: originEquipment.regionId,
        eqpType: originEquipment.eqpType,
        modelId: originEquipment.modelId,
        dtype: originEquipment.dtype,
        eqpId: "",
        id: newId(),
        x: i,
        y: j,
        selected: false,
        width: originEquipment.width,
        height: originEquipment.height,
        imageUrl: originEquipment.imageUrl,
        locked: false,
      };
      const b = {
        x: tempEquipment.x,
        y: tempEquipment.y,
        endX: tempEquipment.x + tempEquipment.width,
        endY: tempEquipment.y + tempEquipment.height,
      };
      //判断设备是否重复
      let result = false;
      let intersectEquipment = [];
      for (let a = 0; a < stageData.value.layers[2].children.length; a++) {
        const equipment = {
          x: stageData.value.layers[2].children[a].x,
          endX:
            stageData.value.layers[2].children[a].x +
            stageData.value.layers[2].children[a].width,
          y: stageData.value.layers[2].children[a].y,
          endY:
            stageData.value.layers[2].children[a].y +
            stageData.value.layers[2].children[a].height,
        };

        if (rectanglesIntersect(equipment, b)) {
          result = true;
          intersectEquipment.push(
            cloneDeep(stageData.value.layers[2].children[a].id)
          );
        }
      }
      if (!result) {
        stageData.value.layers[2].children.push(tempEquipment);
      } else {
        if (covered) {
          stageData.value.layers[2].children = cloneDeep(
            stageData.value.layers[2].children.filter((item) =>
              intersectEquipment.find((v) => v == item.id) ? false : true
            )
          );
          stageData.value.layers[2].children.push(tempEquipment);
        }
      }
    }
  }
  //记录操作
  recordCurrentStateSnapshot();
};

//验证当前位置元素是否重复
const checkingDuplicateElements = (element) => {
  let result = false;
  if (element.dtype.search("floor") != -1) {
    for (let a = 0; a < stageData.value.layers[0].children.length; a++) {
      if (
        stageData.value.layers[0].children[a].x == element.x &&
        stageData.value.layers[0].children[a].y == element.y &&
        stageData.value.layers[0].children[a].id != element.id
      ) {
        result = true;
      }
    }
  } else if (element.dtype === "wall" || element.dtype == "window") {
    for (let a = 0; a < stageData.value.layers[1].children.length; a++) {
      if (
        stageData.value.layers[1].children[a].x == element.x &&
        stageData.value.layers[1].children[a].y == element.y &&
        stageData.value.layers[1].children[a].position == element.position &&
        stageData.value.layers[0].children[a].id != element.id
      ) {
        result = true;
      }
    }
  } else if (
    element.dtype.search("monitor") != -1 ||
    element.dtype === "fireHydrant"
  ) {
    for (let c = 0; c < stageData.value.layers[3].children.length; c++) {
      if (
        //摄像头分左右 monitorRight monitorLeft
        stageData.value.layers[3].children[c].dtype == element.dtype &&
        stageData.value.layers[3].children[c].x == element.x &&
        stageData.value.layers[3].children[c].y == element.y &&
        stageData.value.layers[0].children[a].id != element.id
      ) {
        result = true;
      }
    }
  } else if (element.elementType == "equipment") {
    const tempEquipment = {
      x: draggingDevice.value.x,
      y: draggingDevice.value.y,
      endX: draggingDevice.value.x + draggingDevice.value.width,
      endY: draggingDevice.value.y + draggingDevice.value.height,
    };
    for (let a = 0; a < stageData.value.layers[2].children.length; a++) {
      if (draggingDevice.value.id == stageData.value.layers[2].children[a].id) {
        continue;
      }
      const equipment = {
        x: stageData.value.layers[2].children[a].x,
        endX:
          stageData.value.layers[2].children[a].x +
          stageData.value.layers[2].children[a].width,
        y: stageData.value.layers[2].children[a].y,
        endY:
          stageData.value.layers[2].children[a].y +
          stageData.value.layers[2].children[a].height,
      };

      result = rectanglesIntersect(equipment, tempEquipment);

      if (result) break;
    }
  } else if (element.dtype == "text") {
    const tempText = {
      x: draggingDevice.value.x,
      y: draggingDevice.value.y,
      endX: draggingDevice.value.x + draggingDevice.value.width,
      endY: draggingDevice.value.y + draggingDevice.value.height,
    };
    for (let a = 0; a < stageData.value.layers[4].children.length; a++) {
      if (draggingDevice.value.id == stageData.value.layers[4].children[a].id) {
        continue;
      }
      const textRegion = {
        x: stageData.value.layers[4].children[a].x,
        endX:
          stageData.value.layers[4].children[a].x +
          stageData.value.layers[4].children[a].width,
        y: stageData.value.layers[4].children[a].y,
        endY:
          stageData.value.layers[4].children[a].y +
          stageData.value.layers[4].children[a].height,
      };

      result = rectanglesIntersect(textRegion, tempText);

      if (result) break;
    }
  }

  return result;
};

//记录操作
const recordCurrentStateSnapshot = () => {
  emits("recordCurrentState");
};

//清空时间旅行操作
const resetTimeTravel = () => {
  emits("onResetTimeTravel");
};

const clearRiClickMeune = () => {
  emits("handleDeviceClickRight", null, ref([]));
};
const isHidingEquipment = () => {
  showEqp.value = !showEqp.value;
};
const recordDeviceLocation = () => {
  let needRecord = {
    id: draggingEqpuiment.value.id,
    eqpId: draggingEqpuiment.value.eqpId,
    x: draggingEqpuiment.value.x,
    y: draggingEqpuiment.value.y,
    fromRegion: draggingEqpuiment.value.regionId,
    fromLane: draggingEqpuiment.value.laneId,
    toRegion: draggingDevice.value.regionId,
    toLane: draggingDevice.value.laneId,
  };
  if (
    needRecord.fromLane == needRecord.toLane &&
    needRecord.toRegion == needRecord.toRegion
  ) {
  } else {
    if (recordDeviceLocationList.value.find((v) => needRecord.id == v.id)) {
      recordDeviceLocationList.value.forEach((v) => {
        if (needRecord.id == v.id) {
          v.eqpId = needRecord.eqpId;
          v.toLane = needRecord.toLane;
          v.toRegion = needRecord.toRegion;
        }
      });
    } else {
      recordDeviceLocationList.value.push(needRecord);
    }
  }

  console.log(
    recordDeviceLocationList,
    "recordDeviceLocationListrecordDeviceLocationList"
  );
};
//暴露给父组件的方法和数据
defineExpose({
  stageData,
  //清空画布
  clearStages,
  //锁定选中元素
  lockingSelectedDevices,
  //解锁选中元素
  cancleLockedDevices,
  //删除选中元素
  deleteSelectedDevices,
  //向上下左右复制
  deviceCopy,
  //开启/关闭区域划分功能
  IsRegionDivisionEvent,
  //改变地板颜色
  floorColorchange,
  //选中区域铺设地板
  regionLayingFloors,
  //设置正在拖拽的元素的值
  setDraggingDeviceInfo,
  //清除辅助线
  resetDrawHelper,
  //隐藏/显示设备
  isHidingEquipment,
});
</script>
<template>
  <div style="height: 100%; width: 100%; overflow: hidden; position: relative">
    <div id="stageContainer" style="height: 100%; width: 100%; overflow: auto">
      <FilterArea v-if="preview && showFilterArea" />
      <statusColor v-if="preview" />
      <fmbToolTips />
      <div
        :style="{
          width: `${stageData.width ? stageData.width + 'px' : '100%'}`,
          height: `${stageData.height ? stageData.height + 'px' : '100%'}`,
          transformOrigin: '0% 0%',
          position: 'relative',
        }"
      >
        <div
          :class="hightLightBolckStyle"
          style="
            position: absolute;
            pointer-events: none;
            z-index: 1000;
            background-color: khaki;
            opacity: 0.5;
          "
          :style="{
            width: `${hightLightBolckStyle.width}`,
            height: `${hightLightBolckStyle.height}`,
            top: `${hightLightBolckStyle.top}`,
            left: `${hightLightBolckStyle.left}`,
          }"
        ></div>
        <Stage
          ref="stage"
          :config="stageData"
          @dragover="handleDragOver"
          @drop="handleDrop"
          @clickLeft="(evt) => handleStageClickLeft(evt)"
          @mousemove="(evt) => handleStageMouseMove(evt)"
          @emitRectCenterCoordinate="(evt) => getRectCenterCoordinate(evt)"
        >
          <!-- <ActiveRegion
          v-if="tempRegion != {} && isRegionDivision === true"
          :config="tempRegion"
        >
        </ActiveRegion> -->
          <!-- <Region
          :key="region.id"
          :config="region"
          :preview="stageData.preview"
          v-for="region of stageData.regions"
          @regionClickLeft="(evt) => handleRegionClickLeft(evt, region)"
          @regionClickRight="(evt) => handleRegionClickRight(evt, region)"
        >
        </Region>
        <Lane
          v-for="lane of stageData.lanes"
          :config="lane"
          :key="lane.id"
          @laneClickLeft="(evt) => handlelLaneClickLeft(evt, lane)"
          @laneClickRight="(evt) => handleLaneClickRight(evt, lane)"
        ></Lane> -->
          <Layer
            :key="layer.id"
            :config="layer"
            v-for="layer of stageData.layers"
          >
            <Device
              :key="child.id"
              :config="child"
              :preview="preview"
              :showEqp="showEqp"
              v-for="child of layer.children"
              @clickLeft="(evt) => handleDeviceClickLeft(evt, child)"
              @clickCtrl="(evt) => handleDeviceClickCtrl(evt, child)"
              @clickRight="(evt) => handleDeviceClickRight(evt, child)"
              @mousedown="(evt) => handleDeviceMouseDown(evt, child)"
              @mouseover="(evt) => handleDeviceMouseover(evt, child)"
              @mouseup="(evt) => handleDeviceMouseUp(evt, child)"
              @mouseout="(evt) => handleDeviceMouseout(evt, child)"
            />
          </Layer>
        </Stage>
      </div>
    </div>
  </div>
</template>

<style lang="scss" scoped></style>
