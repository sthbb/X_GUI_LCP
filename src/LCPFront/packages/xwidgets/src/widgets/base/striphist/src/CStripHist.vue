<script setup>
import {
  defineProps,
  ref,
  toRef,
  onBeforeUpdate,
  defineExpose,
  getCurrentInstance,
} from "vue";
import CStrip from "../../strip/src/CStrip.vue";
import printJS from "print-js";
import html2canvas from "html2canvas";
import { Utils } from "@lcp/xrenderer";

const { Identity } = Utils;
const props = defineProps({
  interactive: Boolean,
  ww: Number, //单元格宽度
  hh: Number, //单元格高度
  gap: Number, //单元格间隔
  isTrace: Boolean, //是否显示Die边框
  stripMapDataList: {
    //基板数据集合
    type: Array,
    default: () => [],
  },
  isShowLoacation: Boolean, //显示坐标
  isOffSetOne: Boolean, //是否从1开始
  isShowStripDetail: Boolean, //是否显示基板详情
  isFrameSelection: Boolean, //是否框选
  minWidth: {
    //画板最小宽度
    type: Number,
    default: 1400,
  },
});

const refStripMapDataList = toRef(props, "stripMapDataList");
const refInteractive = toRef(props, "interactive");
const refWw = toRef(props, "ww");
const refHh = toRef(props, "hh");
const refGap = toRef(props, "gap");
const refIsTrace = toRef(props, "isTrace");
const refIsShowLoacation = toRef(props, "isShowLoacation");
const refIsOffSetOne = toRef(props, "isOffSetOne");
const refIsShowStripDetail = toRef(props, "isShowStripDetail");
const refIsFrameSelection = toRef(props, "isFrameSelection");

const stripRefs = ref([]);

const refStripHist = ref(null);
const newId = () => Identity.newId();

const printId = "print-box-" + newId();

const HandleTraceAll = (data) => {
  //将自己和其他基板组件同样的位置也选择
  for (let i = 0; i < refStripMapDataList.value.length; i++) {
    stripRefs.value[i] !== data.curObj
      ? stripRefs.value[i] && stripRefs.value[i].ShowBin(data.loc)
      : "";
  }
};

const RightClick = () => {
  //将自己和其他基板组件同样的位置也选择
  for (let i = 0; i < refStripMapDataList.value.length; i++) {
    stripRefs.value[i] && stripRefs.value[i].configRestore();
  }
};

//打印SVG
const printCanvas = () => {
  printJS(printId, "html");
};

//确保在每次更新之前重置
onBeforeUpdate(() => {
  stripRefs.value = [];
});

//暴露方法
defineExpose({ printCanvas });
</script>

<template>
  <div :id="`${printId}`">
    <div ref="refStripHist">
      <CStrip
        class="c-strip-hist-item"
        style="page-break-inside: avoid"
        v-for="(item, index) in refStripMapDataList"
        :key="item.stripid"
        :interactive="refInteractive"
        :ref="
          (el) => {
            stripRefs[index] = el;
          }
        "
        :id="'strip_' + index"
        :stripMapData="item"
        :ww="refWw"
        :hh="refHh"
        :gap="refGap"
        :isTrace="refIsTrace"
        :isShowLoacation="refIsShowLoacation"
        :isOffSetOne="refIsOffSetOne"
        :isShowStripDetail="refIsShowStripDetail"
        :isCross="false"
        :isFrameSelection="refIsFrameSelection"
        @HandleTraceAll="HandleTraceAll"
        @RightClick="RightClick"
      />
    </div>
  </div>
</template>
