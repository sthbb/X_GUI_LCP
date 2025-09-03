<script setup>
import { FMBDesigner } from "./components/designer";
import { FMBRenderer } from "./components/renderer";
import {
  initData,
  defEqpInfoShowList,
  eqpAnalogData,
  tempStatusColor,
  defDeviceList,
} from "./components/utils/initData.js";
import {
  toRef,
  ref,
  reactive,
  provide,
  onMounted,
  onUnmounted,
  onActivated,
  onDeactivated,
  watch,
} from "vue";
import { cloneDeep } from "lodash-es";

import { Hooks } from "@lcp/xrenderer";

import { creatContextMenuState } from "./hooks/contextMenuHook.js";
import { scrollIntoSpecifiedArea } from "./hooks/scrollIntoSpecifiedArea.js";

const { I18n, SignalR } = Hooks;

const emits = defineEmits(["saveEditedData", "saveElementBarData"]);

//创建一个右键菜单的显示状态
creatContextMenuState();

const { t } = I18n.useTranslate();
// const t = (v) => {
//   return v;
// };
const signalRChannel = SignalR.useSignalR();

const props = defineProps({
  mode: {
    type: String,
    default: "design",
  },
  stageData: {
    type: Object,
    default: () => {
      return cloneDeep(initData);
    },
  },
  showEqpInfoList: {
    type: Array,
    default: reactive(defEqpInfoShowList),
  },
  statusColor: { type: Array, default: tempStatusColor },
  eqpInfoList: {
    type: Array,
    default: reactive(eqpAnalogData),
  },
  useSignalR: { type: Boolean, default: true },
  signalRName: {
    type: String,
    default: "ThreeDFMBMonitor",
  },
  signalRMethodName: {
    type: String,
    default: "ThreeFmbData",
  },
  deviceList: {
    type: Array,
    required: true,
    default: [],
  },
  allEqpTypeAndModelList: {
    type: Array,
    required: true,
    default: [],
  },
  showFilterArea: {
    type: Boolean,
    required: false,
    default: true,
  },
});

const stageData = ref(
  cloneDeep(Object.keys(props.stageData)).length > 0
    ? props.stageData
    : cloneDeep(initData)
);

const showEqpInfoList = ref(
  cloneDeep(
    props.showEqpInfoList.length > 0
      ? props.showEqpInfoList
      : defEqpInfoShowList
  )
);

const statusColor = ref(
  cloneDeep(props.statusColor.length > 0 ? props.statusColor : tempStatusColor)
);

const eqpInfoList = ref(cloneDeep(props.eqpInfoList));

const allEqpTypeAndModelList = ref(cloneDeep(props.allEqpTypeAndModelList));

const preview = ref(false);

const refMode = ref(props.mode);

const showFilterArea = ref(props.showFilterArea);

const recordDeviceLocationList = ref([]);

let a = cloneDeep(props.deviceList);
a.unshift(defDeviceList[0]);
const deviceList = ref(cloneDeep(a));
// const deviceList = ref(cloneDeep(defDeviceList));
provide("t", t);

provide("stageData", stageData);

provide("useMode", refMode);

provide("preview", preview);

provide("showEqpInfoList", showEqpInfoList);

provide("eqpInfoList", eqpInfoList);

provide("statusColor", statusColor);

provide("recordDeviceLocationList", recordDeviceLocationList);

provide("deviceList", deviceList);

provide("allEqpTypeAndModelList", allEqpTypeAndModelList);

provide("showFilterArea", showFilterArea);

const refSignalRName = toRef(props, "signalRName");

const refSignalRMethodName = toRef(props, "signalRMethodName");

//状态订阅句柄
const stateSubscriber = ref();
//数据订阅句柄
const dataSubscriber = ref();

//释放链路
const releaseLink = () => {
  //停止订阅
  stateSubscriber.value?.();
  //停止监听
  signalRChannel.stopServiceMonitorListener(
    refSignalRName.value,
    refSignalRMethodName.value
  );
};

//订阅数据
const subcribeData = () => {
  //解除数据订阅
  dataSubscriber.value?.();
  //重新订阅
  dataSubscriber.value = signalRChannel.on(
    refSignalRName.value,
    async (_data) => {
      const backData = JSON.parse(_data);
      eqpInfoList.value = backData.Message.length > 0 ? backData.Message : [];
    }
  );
};

//取消订阅数据
const unsubcribeData = () => {
  //解除数据订阅
  dataSubscriber.value?.();
};

//开始监听
const startListener = () => {
  //创建一个信道链接
  createLink();
  //订阅数据
  subcribeData();
};

//停止监听
const stopListener = () => {
  //取消订阅数据
  unsubcribeData();

  //释放链路
  releaseLink();
};
//连接状态改变时
const createLink = () => {
  signalRChannel.startServiceMonitorListener(
    refSignalRName.value,
    refSignalRMethodName.value
  );
  stateSubscriber.value?.();
  //重新状态订阅
  stateSubscriber.value = signalRChannel.on("signalR_Status", (_state) => {
    //注意仅仅停留在此页面且signalr状态发生改变时才会触发此事件,否则不会触发
    if (_state === "Connected") {
      //重启监听
      signalRChannel.startServiceMonitorListener(
        refSignalRName.value,
        refSignalRMethodName.value
      );
    }
  });
  // signalRChannel.on("signalR_Status", (status) => {
  //   signalRChannel.startServiceMonitorListener(
  //     refSignalRName.value,
  //     refSignalRMethodName.value
  //   );
  // });
  // 将SignalR发来的数据 绑定到设备数据
  // signalRChannel.on(refSignalRMethodName.value, async (obj = null) => {
  //   const backData = JSON.parse(obj);
  //   eqpInfoList.value = backData.Message.length > 0 ? backData.Message : [];
  // });
};

onMounted(() => {
  if (props.useSignalR && props.mode == "run") {
    startListener();
    preview.value = true;
  } else {
    eqpInfoList.value = cloneDeep(props.eqpInfoList);
  }
});
onActivated(() => {
  startListener();
});
onDeactivated(() => {
  stopListener();
});
onUnmounted(() => {
  if (props.mode == "run") {
    preview.value = true;
    // signalRChannel.stopServiceMonitorListener(
    //   refSignalRName.value,
    //   refSignalRMethodName.value
    // );
    stopListener();
  }
});

const getChangeData = () => {
  stageData.value.layers.forEach((layer) => {
    layer.children.forEach((v) => {
      v.selected = false;
      v.locked = false;
    });
  });
  emits("saveEditedData", {
    stageData: stageData.value,
    showEqpInfoList: showEqpInfoList.value,
    statusColor: statusColor.value,
    recordDeviceLocation: recordDeviceLocationList.value.filter(
      (v) => v.eqpId != ""
    ),
  });
};

watch(
  () => props.showFilterArea,
  (newVal) => {
    showFilterArea.value = cloneDeep(newVal);
  },
  {
    deep: true,
  }
);
watch(
  () => props.mode,
  (newVal) => {
    refMode.value = cloneDeep(newVal);
    if (newVal == "design") {
      preview.value = false;
    }
  },
  {
    deep: true,
  }
);
watch(
  () => props.statusColor,
  (newVal) => {
    statusColor.value = cloneDeep(newVal.length > 0 ? newVal : tempStatusColor);
  },
  {
    deep: true,
  }
);
watch(
  () => props.stageData,
  (newVal) => {
    stageData.value = cloneDeep(
      Object.keys(newVal).length > 0 ? newVal : initData
    );
    recordDeviceLocationList.value = [];
  },
  {
    deep: true,
  }
);
watch(
  () => props.showEqpInfoList,
  (newVal) => {
    showEqpInfoList.value = cloneDeep(
      newVal.length > 0 ? newVal : defEqpInfoShowList
    );
  },
  {
    deep: true,
  }
);
watch(
  () => props.eqpInfoList,
  (newVal) => {
    eqpInfoList.value = cloneDeep(newVal);
  },
  {
    deep: true,
  }
);
watch(
  () => props.allEqpTypeAndModelList,
  (newVal) => {
    allEqpTypeAndModelList.value = cloneDeep(newVal);
  },
  {
    deep: true,
  }
);
watch(
  () => props.eqpInfoList,
  (newVal) => {
    eqpInfoList.value = cloneDeep(newVal);
  },
  {
    deep: true,
  }
);
watch(
  () => props.deviceList,
  (newVal) => {
    var tempData = cloneDeep(newVal);
    tempData.unshift(defDeviceList[0]);
    deviceList.value = cloneDeep(tempData);
  },
  {
    deep: true,
  }
);

const saveElementBarData = (data) => {
  emits("saveElementBarData", data);
};
const deleteElementBarItem = (elementId, parentId) => {
  emits("deleteElementBarItem", elementId, parentId);
};

provide("saveElementBarData", saveElementBarData);
provide("deleteElementBarItem", deleteElementBarItem);
provide("scrollIntoSpecifiedArea", scrollIntoSpecifiedArea);
defineExpose({
  scrollIntoSpecifiedArea,
});
</script>

<template>
  <FMBDesigner v-if="props.mode == 'design'" @getChangeData="getChangeData" />
  <FMBRenderer v-else-if="props.mode == 'run'" />
</template>

<style scoped></style>
