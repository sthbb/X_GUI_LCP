<script setup>
import { defineProps, defineEmits, onMounted, watch, ref, inject } from "vue";

const props = defineProps({
  config: {},
});
let svg = ref(null);
//舞台数据
const stageData = inject("stageData");
const preview = inject("preview");
//高亮辅助线
let highlightHorizontalLine = "";
let highlightVerticalLine = "";
let highlightauxiliaryRectangle = "";
onMounted(() => {
  //高亮辅助线
  highlightHorizontalLine = document.getElementById("highlightHorizontalLine");
  highlightVerticalLine = document.getElementById("highlightVerticalLine");
  highlightauxiliaryRectangle = document.getElementById(
    "highlightauxiliaryRectangle"
  );
  computeGuideLines();
});
watch(
  () => stageData.value.width,
  (newVal) => {
    svgWidth.value = newVal;
    computeGuideLines();
  }
);
watch(
  () => stageData.value.height,
  (newVal) => {
    svgHeight.value = newVal;
    computeGuideLines();
  }
);
const auxiliaryLineSpacing = 50;

//防止页面缩放辅助线显示不全
const svgWidth = ref(stageData.value.width ?? 5000);
const svgHeight = ref(stageData.value.height ?? 5000);

//辅助线网格
const horizontalLineList = ref([]);
const verticalLineList = ref([]);

//辅助格坐标
const rectCenterX = ref(null);
const rectCenterY = ref(null);

const draggingItem = ref({
  width: 50,
  height: 50,
});

const emits = defineEmits([
  "dragover",
  "drop",
  "clickLeft",
  "mouseover",
  "mouseup",
  "mousedown",
  "emitRectCenterCoordinate",
  "dragend",
]);

const handleDragOver = (evt) => {
  evt.preventDefault();
  emits("dragover", evt);
};

const handleDrop = (evt) => {
  evt.preventDefault();
  emits("drop", evt);
};
const handleLeave = (evt) => {
  evt.preventDefault();
};

//计算底层辅助线坐标
const computeGuideLines = () => {
  horizontalLineList.value = [];
  verticalLineList.value = [];
  const horizontalLinesNumber = svgHeight.value / auxiliaryLineSpacing;
  const verticalLinesNumber = svgWidth.value / auxiliaryLineSpacing;
  for (let i = 0; i < horizontalLinesNumber; i++) {
    // 计算并添加横向辅助线的属性值
    horizontalLineList.value.push({
      x1: 0,
      y1: auxiliaryLineSpacing * (i + 1),
      x2: svgWidth.value,
      y2: auxiliaryLineSpacing * (i + 1),
    });
  }
  for (let j = 0; j < verticalLinesNumber; j++) {
    // 计算并添加纵向辅助线的属性值
    verticalLineList.value.push({
      x1: auxiliaryLineSpacing * (j + 1),
      y1: 0,
      x2: auxiliaryLineSpacing * (j + 1),
      y2: svgHeight.value,
    });
  }
};

//计算高亮画图辅助坐标
const updateDrawHelper = (draggingDevice, evt) => {
  draggingItem.value = draggingDevice.value;

  //鼠标位置
  const mouseX = evt.offsetX;
  const mouseY = evt.offsetY;

  //以鼠标位置 计算辅助线坐标
  const verticalX =
    Math.ceil(mouseX / auxiliaryLineSpacing) * auxiliaryLineSpacing;
  const horizontalY =
    Math.ceil(mouseY / auxiliaryLineSpacing) * auxiliaryLineSpacing;

  // 以左下角计算辅助线坐标
  // const verticalX =
  //   Math.ceil((mouseX + draggingItem.value.width / 2) / auxiliaryLineSpacing) *
  //   auxiliaryLineSpacing;
  // const horizontalY =
  //   Math.ceil((mouseY + draggingItem.value.height / 2) / auxiliaryLineSpacing) *
  //   auxiliaryLineSpacing;

  //计算辅助格坐标
  const rectX = verticalX - draggingItem.value.width;
  const rectY = horizontalY - draggingItem.value.height;

  //更新辅助格中心坐标
  rectCenterX.value = rectX;
  rectCenterY.value = rectY;

  //更新辅助格坐标
  highlightauxiliaryRectangle.setAttribute("x", rectX);
  highlightauxiliaryRectangle.setAttribute("y", rectY);

  // 更新辅助线的属性值
  highlightHorizontalLine.setAttribute("x1", 0);
  highlightHorizontalLine.setAttribute("y1", horizontalY);
  highlightHorizontalLine.setAttribute("x2", svgWidth.value);
  highlightHorizontalLine.setAttribute("y2", horizontalY);

  highlightVerticalLine.setAttribute("x1", verticalX);
  highlightVerticalLine.setAttribute("y1", 0);
  highlightVerticalLine.setAttribute("x2", verticalX);
  highlightVerticalLine.setAttribute("y2", svgHeight.value);

  // 显示辅助线
  highlightVerticalLine.style.visibility = "visible";
  highlightHorizontalLine.style.visibility = "visible";

  //显示辅助格
  highlightauxiliaryRectangle.style.visibility = "visible";
};

//隐藏画图辅助
const resetDrawHelper = () => {
  //隐藏辅助格
  highlightauxiliaryRectangle.style.visibility = "hidden";
  // 隐藏辅助线
  highlightHorizontalLine.style.visibility = "hidden";
  highlightVerticalLine.style.visibility = "hidden";
};

//吸附到格子内，辅助格坐标弹出至父组件
const getRectCenterCoordinate = () => {
  const coordinate = {
    x: rectCenterX.value < 0 ? 0 : rectCenterX.value,
    y: rectCenterY.value < 0 ? 0 : rectCenterY.value,
  };

  emits("emitRectCenterCoordinate", coordinate);
};

//暴露给父组件的方法
defineExpose({
  updateDrawHelper,
  resetDrawHelper,
  getRectCenterCoordinate,
});
</script>
<template>
  <svg
    ref="svg"
    xmlns="http://www.w3.org/2000/svg"
    version="1.1"
    :style="{
      backgroundColor: `rgb(255, 255, 255)`,
      // height: `calc(100% - 6px)`,
      // width: `calc(100% - 2px)`,
      height: `100%`,
      width: `100%`,
      margin: ` 1px`,
      transformOrigin: `top left`,
      transform: `scale(${stageData.scale}) translateZ(0)`,
    }"
    @dragover="handleDragOver"
    @drop="handleDrop"
    @dragleave="handleLeave"
    @click.left="(evt) => emits('clickLeft', evt)"
    @click.right="menuShow"
    @mouseover="(evt) => emits('mouseover', evt)"
    @mousedown="(evt) => emits('mousedown', evt)"
    @mouseup="(evt) => emits('mouseup', evt)"
  >
    <!-- 元素 -->
    <slot></slot>
    <!-- 网格辅助线 -->
    <g v-if="!preview">
      <!-- 水平线 -->
      <line
        v-for="(item, index) in horizontalLineList"
        :key="index"
        :x1="item.x1"
        :x2="item.x2"
        :y1="item.y1"
        :y2="item.y2"
        style="
          stroke: rgb(206, 206, 206);
          stroke-width: 1;
          stroke-dasharray: 6px;
          pointer-events: none;
        "
      />
      <!-- 垂直线 -->
      <line
        v-for="(item, index) in verticalLineList"
        :key="index"
        :x1="item.x1"
        :x2="item.x2"
        :y1="item.y1"
        :y2="item.y2"
        style="
          stroke: rgb(206, 206, 206);
          stroke-width: 1;
          stroke-dasharray: 6px;
          pointer-events: none;
        "
      />
    </g>
    <!-- 高亮辅助线 -->
    <g>
      <line
        id="highlightHorizontalLine"
        stroke="red"
        stroke-dasharray="5"
        style="pointer-events: none"
      />
      <line
        id="highlightVerticalLine"
        stroke="red"
        stroke-dasharray="5"
        style="pointer-events: none"
      />
    </g>
    <!-- 高亮方格 -->
    <g>
      <rect
        id="highlightauxiliaryRectangle"
        :style="{
          width: draggingItem.width,
          height: draggingItem.height,
        }"
        style="
          fill: rgba(222, 184, 135, 0.363);
          visibility: hidden;
          pointer-events: none;
        "
      />
    </g>
    <!-- <g v-show="false">
      <image
        id="WireBond"
        :xlink:href="imageList['WireBond']"
        :height="33"
        :width="46"
      />
    </g> -->
  </svg>
</template>
<style scoped>
svg * {
  transform-box: fill-box;
}
</style>
<!-- <style>
svg {
  shape-rendering: optimizeSpeed;
  text-rendering: optimizeSpeed;
  color-rendering: optimizeSpeed;
}
</style> -->
