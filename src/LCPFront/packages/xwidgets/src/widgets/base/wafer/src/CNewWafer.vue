<script setup>
import { toRef, ref, defineEmits, watch, defineExpose, nextTick } from "vue";
import { cloneDeep, isString, isArray } from "lodash-es";
import { Hooks } from "@lcp/xrenderer";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";
import cwafer from "./CWafer.vue";

import { ElMessage } from "element-plus";

const { Api } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t,
  dndKey,
  refVisible,
  scopedData,
  renderMode,
  Expr: { evaluateScopedData },
  methods,
} = WidgetRegister.registCommon(Definition, props);
//数据源
const refDataSource = toRef(props.dataSource);
//配置数据源(获取被选中的节点数据)
const {
  data,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {},
  refVisible
});
//组件中的ref对象
const newWafer = ref(null);

const refId = ref(cloneDeep(props.id));

const refIsShowRuler = ref(cloneDeep(props.isShowRuler));

const refIsTrace = ref(cloneDeep(props.isTrace));

const refIsCross = ref(cloneDeep(props.isCross));

const refOrignalAngel = ref(cloneDeep(props.orignalAngel));

const refIsMultiple = ref(cloneDeep(props.isMultiple));

const refIsEdit = ref(cloneDeep(props.isEdit));

const refIsFrameSelection = ref(cloneDeep(props.isFrameSelection));

const refWaferMapData = ref(cloneDeep(props.waferMapData));

const refIsMove = ref(cloneDeep(props.isMove));

const refWaferAngle = ref(cloneDeep(props.waferAngle));

const vaildWaferMapData = (newVal = {}) => {
  newWafer.value.resetWafer();
  if (
    Object.keys(newVal).filter(
      (key) =>
        key.includes("sourceText") ||
        key.includes("row") ||
        key.includes("column") ||
        key.includes("goodBin")
    )?.length < 4
  ) {
    //"数据格式错误，必须传入sourceText，row，column，goodBin"
    ElMessage.warning(t("tb_data_format_error"));
  } else if (!isArray(newVal.goodBin)) {
    //goodBin应转化为数组传入
    ElMessage.warning(t("tb_goodBin_isArray"));
  } else if (newVal.sourceText?.length < 0) {
    //sourceText为空，无法渲染
    ElMessage.warning(t("tb_empty_sourceText"));
  } else {
    refWaferMapData.value = cloneDeep(newVal);
  }
};
//监听数据源数据变化
watch(
  () => data,
  (newVal) => {
    vaildWaferMapData(newVal.value);
  },
  { deep: true }
);
//监听数据域中waferMapData的变化 (拼json页面 后续需要优化掉)
watch(
  () => scopedData.value.waferMapData,
  (newVal) => {
    vaildWaferMapData(newVal);
  },
  { deep: true }
);
//监听数据域中waferAngle的变化 (拼json页面 后续需要优化掉)
watch(
  () => scopedData.value.waferAngle,
  (newVal) => {
    refWaferAngle.value = cloneDeep(newVal);
  },
  { deep: true }
);
//暴露给外部的函数
defineExpose({
  ...methods,
  /**
   * 重新加载
   */
  reload() {
    return forceRefresh.value();
  },
  /**
   * 重置Wafer图
   */
  resetWafer() {
    newWafer.value.resetWafer();
  },
  /**
   * Wafer旋转
   */
  handleRotate(val) {
    newWafer.value.handleRotate(val.args.data.rotate);
  },
  /**
   * 多点追溯的预览
   */
  setMultipointShow(val) {
    newWafer.value.setMultipointShow(val.args.data.dieOriginPos);
  },
  /**
   * 行列预览
   */
  setPrePositionShow(val) {
    newWafer.value.setPrePositionShow(
      val.args.data.dieOriginPos,
      val.args.data.showTip ?? false
    );
  },
  /**
   * 转换坐标轴的坐标
   */
  transformLoc(val) {
    newWafer.value.transformLoc(val.args.data.dieLoc);
  },
  /**
   * 笛卡尔坐标预览
   */
  setDiePositionShow(val) {
    newWafer.value.setDiePositionShow(
      val.args.data.dieLoc,
      val.args.data.showTip ?? false
    );
  },
  /**
   * 高亮die并且die在可视区之内
   */
  highDie(val) {
    newWafer.value.highDie(val.args.data.dieLoc);
  },
  /**
   * 历史捡起点的集合，重置Die
   */
  resetHighDies() {
    newWafer.value.resetHighDies(val.args.data.dies, val.args.data.picksDie);
  },
  /**
   * 高亮pick的die
   */
  highPickDie() {
    newWafer.value.highPickDie(val.args.data.dies);
  },
  /**
   * 导出Wafer图数据
   */
  exportWaferData() {
    const waferData = newWafer.value.exportWaferData();
    return waferData;
  },
});
</script>

<template>
  <div
    v-loading="loading"
    style="width: 100%; height: 100%; overflow: hidden"
    class="dnd-widget dnd-common"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <cwafer
      ref="newWafer"
      :id="refId"
      :waferMapData="refWaferMapData"
      :isTrace="refIsTrace"
      :isCross="refIsCross"
      :isEdit="refIsEdit"
      :isMultiple="refIsMultiple"
      :isShowRuler="refIsShowRuler"
      :isMove="refIsMove"
      :orignalAngel="refOrignalAngel"
      :isFrameSelection="refIsFrameSelection"
      :waferAngle="refWaferAngle"
      :renderMode="renderMode"
      :visible="refVisible"
    />
  </div>
</template>

<style scoped></style>
