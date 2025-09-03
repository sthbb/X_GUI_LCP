<script setup>
import { ref, defineEmits, computed, nextTick } from "vue";
import XWidgetPanel from "@/components/XWidgetPanel.vue";
import componentSvg from "@/assets/icons/component.svg";
import treeSvg from "@/assets/icons/tree.svg";
import codeSvg from "@/assets/icons/code.svg";
import { useElementSize } from "./utils/useElementSize";

//事件发射器
const emits = defineEmits(["toolitemmousedown", "collapse"]);

const imgSize = { width: 15, height: 15 };
const collapsed = ref(false);

//切换显示状态
const handleToggleStatus = () => {
  collapsed.value = !collapsed.value;
  nextTick(() => {
    emits("collapse", collapsed.value);
  });
};
//最大高度
const { height } = useElementSize(".x-tools");
const offsetHeight = 50;
const refMaxHeight = computed(() => height.value - offsetHeight);
const refMaxWidth = ref(220);
</script>
<template>
  <div class="x-tool-sidebar">
    <div :class="{ 'x-tools': true, collapsed: collapsed }">
      <el-tabs tab-position="left" type="border-card" class="x-sidebar-tabs">
        <el-tab-pane>
          <template #label>
            <img
              :src="componentSvg"
              :width="imgSize.width"
              :height="imgSize.height"
            />
          </template>
          <template #default>
            <div class="x-tools-tab-content">
              <el-scrollbar
                :style="{ height: `${refMaxHeight}px` }"
              >
                <XWidgetPanel
                  @toolitemmousedown="(p) => emits('toolitemmousedown', p)"
                />
              </el-scrollbar>
            </div>
          </template>
        </el-tab-pane>
        <el-tab-pane>
          <template #label>
            <img
              :src="treeSvg"
              :width="imgSize.width"
              :height="imgSize.height"
            />
          </template>
          <template #default>
            <div class="x-tools-tab-content">
              <el-scrollbar
                :style="{ height: `${refMaxHeight}px` }"
              >
                <slot name="second"></slot>
              </el-scrollbar>
            </div>
          </template>
        </el-tab-pane>
        <el-tab-pane>
          <template #label>
            <img
              :src="codeSvg"
              :width="imgSize.width"
              :height="imgSize.height"
            />
          </template>
          <template #default>
            <div class="x-tools-tab-content">
              <el-scrollbar
              >
                <slot name="third"></slot>
              </el-scrollbar>
            </div>
          </template>
        </el-tab-pane>
      </el-tabs>
    </div>
    <div class="x-tools-arrow" @click="handleToggleStatus">
      <el-icon>
        <ArrowRightBold v-if="collapsed" />
        <ArrowLeftBold v-else />
      </el-icon>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.x-tool-sidebar {
  height: 100%;
  overflow: hidden;
  // display: grid;
  // grid-template-areas: "x_tools x_tools_arrow";
  // grid-template-columns: auto 14px;
  width: 100%;
  display: flex;
}

.x-tools {
  // grid-area: x_tools;
  // overflow: auto;
  height: 100%;
  // min-width:300px;
  // flex: 1;
  width:286px;
}

// :deep(.el-tabs--border-card) {
//   border: 0px;
// }

.x-sidebar-tabs {
  height: 100%;
  :deep(.el-tabs__header.is-left){
    margin-right: 14px;
  }
  :deep(.el-tabs__content) {
    padding: 14px 14px 14px 0 !important;
    // height: 100%;
    // overflow: auto;
    // box-sizing: border-box;
  }
}

.x-tools-arrow {
  // grid-area: x_tools_arrow;
  height: 100%;
  display: flex;
  align-items: center;
  cursor: pointer;
  width: 14px;
}

.x-tools-tab-content {
  // width: 220px; //内容定宽
}

.collapsed {
  display: none;
}
</style>
