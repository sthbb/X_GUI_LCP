<script setup>
import { computed, defineProps, onBeforeUnmount, onMounted, ref, watch } from "vue";
import DrawBasicStrip from "./DrawBasicStrip.vue";
import DrawLine from "./DrawLine.vue";
import DrawRect from "./DrawRect.vue";
const props = defineProps({
  scale:{
    type:Number,
    default:1
  },
  type: {
    type: String,
    default: "all",
  },
  showLine:{
    type:Boolean,
    default:true
  },
  graphyList: {
    type: Object,
    default: {},
  },
});
let types = ref([]);
let scale = ref(props.scale)
watch(
  () => [props.type,props.scale],
  (newData) => {
    types.value = newData[0] === "all" ? ["target", "golden"] : [newData[0]]
    scale.value = newData[1]
  },
  { immediate: true }
);
const getText = computed(()=>{
    let rectNum = 0;
    let lineNum = 0;
    types.forEach(type =>{
        rectNum+=props.graphyList[type].rectList.length
        lineNum+=props.graphyList[type].lineList.length
    })
    return `当前矩形个数：${rectNum} 当前线段条数：${lineNum}}`
})
// svg拖拽
let isDraging = ref(false)
let moveInit = ref({
  x:0,
  y:0
})
let offsetObj = ref({
  moveX:0,
  moveY:0
})
const mousedown = (event)=>{
  isDraging.value = true
  moveInit.value = {
    x:event.offsetX,
    y:event.offsetY,
  }
}
const mousemove = (event)=>{
  const moveX = event.offsetX - moveInit.value.x
  const moveY = event.offsetY - moveInit.value.y
  if(!isDraging.value || !(Math.abs(moveX) > 10 || Math.abs(moveY) > 10)){
    return
  }
  moveInit.value = {
    x:event.offsetX,
    y:event.offsetY
  }
  offsetObj.value = {
    moveX:offsetObj.value.moveX + moveX,
    moveY:offsetObj.value.moveY + moveY
  }
}
const mouseup = ()=>{
  isDraging.value = false
}
onMounted(()=>{
  document.addEventListener("mouseup",mouseup)
})
onBeforeUnmount(()=>{
  document.removeEventListener("mouseup",mouseup)
})
</script>
<template>
  <svg
    :width="graphyList.basicStripConfig.width"
    :height="graphyList.basicStripConfig.height"
    xmlns="http://www.w3.org/2000/svg"
    :style="{
      minWidth:'100%',
      minHeight:'inherit',
      backgroundColor:'black',
      cursor: 'move'
    }"
    @mousedown="mousedown"  
    @mousemove="mousemove"
  >
    <g :style="{transform:`translate(${offsetObj.moveX}px,${offsetObj.moveY}px) scale(${scale})`}">
      <!--因数据中无基板信息,所以此处暂时注释-->
      <!-- <DrawBasicStrip
        :fromX="graphyList.basicStripConfig.topX || 20"
        :fromY="graphyList.basicStripConfig.topY || 20"
        :width="graphyList.basicStripConfig.width - 40"
        :height="graphyList.basicStripConfig.height - 40"
        :topLeftColor="graphyList.basicStripConfig.basicStripColorLeft"
        :bottomRightColor="graphyList.basicStripConfig.basicStripColorRight"
      ></DrawBasicStrip> -->
      <!-- <text x="0" y="20" dx="30" dy="10" fill="yellow"> {{getText}} </text> -->
      <g v-for="type in types">
        <!-- 方框一 -->
        <DrawRect
          v-for="item in graphyList[type].rectList"
          :key="item.id"
          :topLeftColor="item.COLOR || graphyList.basicStripConfig.rectColorLeft"
          :bottomRightColor="item.COLOR || graphyList.basicStripConfig.rectColorRight"
          :fromX="item.ALIGN_X1"
          :fromY="item.ALIGN_Y1"
          :toX="item.ALIGN_X2"
          :toY="item.ALIGN_Y2"
        />
        <!-- 线条 -->
        <DrawLine
          v-for="item in graphyList[type].lineList"
          :key="item.id"
          :color="item.COLOR || graphyList.basicStripConfig[type].color"
          :pointColor="item.COLOR_POINT || graphyList.basicStripConfig[type].colorPoint"
          :fromX="item.START_X + graphyList.basicStripConfig.offsetX"
          :fromY="item.START_Y + graphyList.basicStripConfig.offsetY"
          :toX="item.END_X + graphyList.basicStripConfig.offsetX"
          :toY="item.END_Y + graphyList.basicStripConfig.offsetY"
          :lineWidth="showLine ? 2 : 0"
        />
      </g>
    </g>
  </svg>
</template>
