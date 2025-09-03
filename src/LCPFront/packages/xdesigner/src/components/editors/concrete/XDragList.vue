<script setup>
import { Hooks, Utils, Common } from "@lcp/xrenderer";

import { getChangeValue, getCurrentValue } from "../../utils/comData";
import draggable from "vuedraggable";

const { I18n } = Hooks;
const { Identity } = Utils;
const { swapArr } = Common;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
const getEend = (data) => {
  const startIndex = data.moved.oldIndex;
  const endIndex = data.moved.newIndex;
  if (startIndex === endIndex) {
    return;
  }
  props.modelValue = swapArr(props.modelValue, endIndex, startIndex);
  dataToParent(props.modelValue);
};
const remove = (index) => {
  props.modelValue.splice(index, 1);
  dataToParent(props.modelValue);
};
const add = () => {
  const tabsOption = {
    title: "x_tabs_item",
    ctype: "c-n-tab-item",
    body: [],
    dndKey: Identity.newDndKey(),
  };
  const radioOptions = {
    label: "option",
    value: "option",
  };
  const map = new Map([["tabs", tabsOption],["options",radioOptions],['tagOptions',"tag"]]);
  props.modelValue.push(map.get(props.propInfo.propBind));
  dataToParent(props.modelValue);
};
const changeValue = (e, index) => {
  if (props.propInfo.propBind === "tabs") {
    props.modelValue[index].title = e;
  } else if(props.propInfo.propBind === "options"){
    props.modelValue[index].value = e;
    props.modelValue[index].label = e;
  }else{
    props.modelValue[index] = e
  }
  dataToParent(props.modelValue);
};
const dataToParent = (data = []) => {
  emits("update:modelValue", data);
};
const getValue = (element)=>{
  const temp = props.propInfo.propBind
  return temp === 'tabs' ? element.title : temp === 'options' ? element.value : element
}
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <draggable
      :modelValue="props.modelValue"
      item-key="id"
      animation="300"
      chosenClass="chosen"
      forceFallback="true"
      class="drag-box"
      @change="getEend"
    >
      <template #item="{ element, index }">
        <div class="drag-contain">
          <div class="drag-icon">
            <span class="point" v-for="(index, key) of 6" :key="key"></span>
          </div>
          <el-input
            :model-value="
              t(getValue(element))
            "
            @update:modelValue="(e) => changeValue(e, index)"
          />
          <div
            class="close"
            @click="remove(index)"
            v-if="modelValue.length > 1"
          >
            <el-icon><Close /></el-icon>
          </div>
        </div>
      </template>
    </draggable>
  </el-form-item>
  <el-button class="add-tab" @click="add">{{ t("a_add") }}</el-button>
</template>
<style lang="scss" scoped>
.drag-box {
  background-color: #f7f7f9;
  padding: 10px;
  border-radius: 4px;
  .drag-contain {
    display: flex;
    align-items: center;
    gap: 10px;
    width: 100%;
    margin-bottom: 10px;
    &:last-child {
      margin-bottom: 0;
    }
    .drag-icon {
      width: 16px;
      height: 16px;
      line-height: 0;
      .point {
        width: 4px;
        height: 4px;
        border-radius: 50%;
        background-color: #84878c;
        margin-right: 2px;
        margin-bottom: 2px;
        display: inline-block;
        &:nth-child(2n) {
          margin-right: 0;
        }
        &:nth-child(odd) {
          margin-left: 3px;
        }
      }
      &:hover {
        cursor: move;
        .point {
          background-color: var(--el-color-primary);
        }
      }
    }
    .close {
      width: 20px;
      height: 20px;
      border: 1px solid var(--el-border-color);
      border-radius: 50%;
      text-align: center;
      color: var(--el-text-color-regular);
      cursor: pointer;
    }
    .el-input {
      flex: 1;
    }
  }
}
.add-tab {
  width: 100%;
}
</style>
