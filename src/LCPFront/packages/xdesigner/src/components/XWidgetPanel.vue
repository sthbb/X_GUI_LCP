<script setup>
import { ref, defineEmits } from "vue";
import { tools } from "../meta/tools.js";

//事件发射器
const emits = defineEmits(["toolitemmousedown"]);

const activeNames = ref(["c-1"]);

const refCategories = ref(tools);
const handleMouseDown = (evt, _tool) => {
  evt.preventDefault(); //阻止浏览器的默认行为->选中文本元素等
  emits("toolitemmousedown", _tool);
};
</script>
<template>
  <div class="x-widget-panel">
    <el-collapse v-model="activeNames" class="x-widget-tools">
      <el-collapse-item
        v-for="(category, cindex) in refCategories"
        :key="category.id"
        :name="category.id"
        :title="category.label ?? category.name"
      >
        <div>
          <el-row>
            <el-col
              v-for="(_tool, tindex) in category.toolList"
              :key="`c_${category.id}_${_tool.id}`"
              :span="12"
            >
              <div
                class="x-tool-item"
                @mousedown="(evt) => handleMouseDown(evt, _tool)"
              >
                <el-icon style="vertical-align: text-top;margin-right:3px">
                  <Present />
                </el-icon>
                <span>
                  {{ _tool.label ?? _tool.name }}
                </span>
              </div>
            </el-col>
          </el-row>
        </div>
      </el-collapse-item>
    </el-collapse>
  </div>
</template>
<style lang="scss">
.x-widget-panel {
  width: 200px;
}

.x-widget-tools {
  width: 100%;
}

.x-tool-item {
  border-style: solid;
  border-width: 1px;
  border-color: transparent;
  cursor: pointer;
  box-sizing: border-box;
  padding: 2px;

  &:hover {
    border-color: lightblue;
  }
}
</style>
