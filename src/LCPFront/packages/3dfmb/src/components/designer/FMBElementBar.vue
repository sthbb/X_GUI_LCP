<script setup>
import { ref, toRef, inject, watch, computed, provide } from "vue";
import { cloneDeep } from "lodash-es";
import ElementBarConfig from "../component/ElementBarImgConfig.vue";
const t = inject("t");
const emits = defineEmits(["onGetDraggingDeviceInfo", "onResetDrawHelper"]);
const handleDragStart = (evt, device, elementType, name) => {
  device["elementType"] = elementType;
  device["modelType"] = name;

  evt.dataTransfer.setData("dragitem", JSON.stringify(device));
  emits("onGetDraggingDeviceInfo", device);
};
const deviceList = inject("deviceList");

const dialogVisible = ref(false);

const activeDeviceList = ref(cloneDeep(deviceList.value));

//记录展开的节点（默认展开第一节点）
const activeNode = ref([]);

const inputValue = ref(null);

//展开全部节点
const openAllNode = () => {
  for (let i = 0; i < activeDeviceList.value.length; i++) {
    activeNode.value.push(activeDeviceList.value[i].name);
  }
};

//关闭所有节点
const colseAllNode = () => {
  activeNode.value = [];
};

const inputChange = () => {
  if (inputValue.value === "") {
    activeDeviceList.value = cloneDeep(deviceList.value);
  } else {
    for (let i = 0; i < activeDeviceList.value.length; i++) {
      activeDeviceList.value[i].children = activeDeviceList.value[
        i
      ].children.filter(
        (v) =>
          t(v.label).includes(inputValue.value.toLowerCase()) ||
          t(v.label).includes(inputValue.value.toUpperCase())
      );
    }
  }
};

const handleDragEnd = (evt, device) => {
  console.log(evt, "handleDragEnd");
  const draggingImg = document.getElementById(device.name);
  draggingImg.style.width = 55 + "px";
  draggingImg.style.height = 60 + "px";
  emits("onResetDrawHelper");
  emits("onGetDraggingDeviceInfo", null);
};

const openElementBarConfig = () => {
  dialogVisible.value = true;
};
watch(
  deviceList,
  (newVal) => {
    activeDeviceList.value = cloneDeep(newVal);
  },
  {
    deep: true,
    immediate: true,
  }
);
</script>
<template>
  <div
    style="
      height: 100%;
      display: flex;
      flex-direction: column;
      overflow: hidden;
    "
  >
    <div
      style="
        display: flex;
        flex-direction: row;
        justify-content: space-around;
        align-items: center;
        margin-bottom: 5px;
        height: 40px;
        overflow: hidden;
      "
    >
      <el-input
        @input="inputChange"
        v-model="inputValue"
        style="width: 130px"
        :placeholder="t('com_input_placeholder')"
      >
      </el-input>
      <el-button
        :title="t('tb_append_all')"
        link
        class="collapseButton"
        @click="openAllNode"
        ><i class="fa fa-angle-double-down"></i>
      </el-button>
      <el-button
        :title="t('tb_collapse_all')"
        link
        class="collapseButton"
        @click="colseAllNode"
        ><i class="fa fa-angle-double-up"></i>
      </el-button>
      <el-button
        :title="t('tb_elements_config')"
        link
        class="collapseButton"
        @click="openElementBarConfig"
        ><i class="fa-solid fa-gear"></i>
      </el-button>
    </div>
    <div style="flex: 1; overflow: auto">
      <el-collapse v-model="activeNode">
        <el-collapse-item
          :title="t(item.label)"
          v-for="(item, index) in activeDeviceList"
          :key="index"
          :name="item.name"
        >
          <div
            style="
              width: 70px;
              display: grid;
              grid-template-columns: 1fr 1fr 1fr;
            "
          >
            <div
              v-for="(device, index) in item.children"
              :key="index"
              style="
                width: 70px;
                height: 80px;
                padding: 0;
                margin: 5px;
                cursor: pointer;
                display: flex;
                justify-content: center;
                flex-direction: column;
                align-items: center;
              "
            >
              <img
                :src="device.imageUrl"
                :id="device.name"
                style="width: 55px; height: 60px"
                class="divImg"
                :draggable="true"
                @dragstart="
                  (evt) =>
                    handleDragStart(evt, device, item.elementType, item.name)
                "
                @dragend="(evt) => handleDragEnd(evt, device)"
              />
              <div
                style="
                  width: 70px;
                  height: 10px;
                  display: inline-block;
                  text-align: center;
                  white-space: nowrap;
                  font-size: 11px;
                "
              >
                {{ t(device.label) }}
              </div>
            </div>
          </div>
        </el-collapse-item>
      </el-collapse>
    </div>

    <el-dialog
      v-model="dialogVisible"
      width="700px"
      :close-on-click-modal="false"
      destroy-on-close
      center
    >
      <ElementBarConfig></ElementBarConfig>
    </el-dialog>
  </div>
</template>
<style scoped>
.collapseButton {
  width: 20px;
  height: 20px;
  margin: 0 !important;
  font-size: medium;
}

.divImg {
  cursor: pointer;
  transition: all 0.6s;
}
.divImg:hover {
  transform: scale(1.5);
}
</style>
