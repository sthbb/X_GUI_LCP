<script setup>
//带分页的stripHist组件

import { toRef, ref, defineExpose } from "vue";
import { components } from "@lcp/xwidgets";

import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";

const { WidgetRegister } = Registers;
const { CStripHist } = { ...components };
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const { t, scopedData, refDisabled, refVisible, events, methods } =
  WidgetRegister.registCommon(Definition, props);

const refStripHistWithPage = ref(null);

const refWw = toRef(props, "ww");
const refHh = toRef(props, "hh");
const refGap = toRef(props, "gap");
const currentPage = ref(1);
const pageSize = ref(5);
const refTotal = toRef(props, "total");
const refStripMapDataList = toRef(props, "stripMapDataList");

const handleSizeChange = (val) => {
  pageSize.value = val;
  currentPage.value = 1;
  console.log("pagesize", pageSize);
};

const handleCurrentChange = (val) => {
  currentPage.value = val;
  console.log("currentPage", currentPage);
};

//暴露方法
defineExpose({
  print() {
    refStripHistWithPage.value.printCanvas();
  },
});
</script>
<template>
  <div class="strip-hist-with-page-box">
    <!-- 基板历史履历 -->
    <div class="strip-hist-with-page-main">
      <CStripHist
        ref="refStripHistWithPage"
        :ww="refWw"
        :hh="refHh"
        :gap="refGap"
        :isShowLoacation="true"
        :isShowStripDetail="true"
        :interactive="true"
        :isTrace="true"
        :isCross="false"
        :isFrameSelection="false"
        :stripMapDataList="
          refStripMapDataList.slice(
            (currentPage - 1) * pageSize,
            currentPage * pageSize
          )
        "
      ></CStripHist>
    </div>
    <!-- 分页组件 -->
    <div>
      <el-pagination
        :current-page="currentPage"
        :page-size="pageSize"
        :page-sizes="[5, 15, 30, 50]"
        layout=" prev, pager, next, jumper, sizes,total"
        :total="refTotal"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>
  </div>
</template>

<style lang="scss" scoped>
// .strip-hist-with-page-main {
//   // height: 62vh;
// }
</style>
