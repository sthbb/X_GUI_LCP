<script setup>
import { Hooks, Utils } from "@lcp/xrenderer";

import elIconList from "./XIconBind/iconList.js";

const { I18n } = Hooks;
const { Identity } = Utils;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
const changeTime = (data, index, type) => {
  const newValue = props.modelValue || [];
  newValue[index][type] = data;
  emits("update:modelValue", newValue);
};
const toDel = (index) => {
  const newValue = props.modelValue || [];
  newValue.splice(index, 1);
  emits("update:modelValue", newValue);
};
const toAdd = () => {
  const newValue = props.modelValue || [];
  newValue.push({
    ctype: "c-dropdown-item",
  });
  emits("update:modelValue", newValue);
};
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <div
      class="dropdown-container m-b-10"
      v-for="(item, index) in props.modelValue || []"
    >
      <div class="dropdown-item m-b-10">
        <div class="title">{{ t("tb_menu_icon") }}</div>
        <el-popover
          placement="bottom-start"
          trigger="click"
          popper-class="dropdown-pop"
        >
          <template #reference>
            <el-button :icon="item.icon" class="dropdown-button"> </el-button>
          </template>
          <ul class="dropdown-list">
            <li
              class="dropdown-icon-item flex-box"
              v-for="item in elIconList"
              @click="changeTime(item, index, 'icon')"
            >
              <component :is="item" width="20px" />
            </li>
          </ul>
        </el-popover>
      </div>
      <div class="dropdown-item m-b-10">
        <div class="title">{{ t("panel_title") }}</div>
        <el-input
          :modelValue="item.label"
          @update:modelValue="(v) => changeTime(v, index, 'label')"
        />
      </div>
      <div class="dropdown-item">
        <div class="title">{{ t("is_disabled") }}</div>
        <el-switch
          :modelValue="item.disabled"
          @update:modelValue="(v) => changeTime(v, index, 'disabled')"
        />
      </div>
      <div class="dropdown-del" @click="toDel(index)">
        <el-icon :size="20">
          <SemiSelect />
        </el-icon>
      </div>
    </div>
    <el-button class="add-tab" @click="toAdd">{{ t("a_add") }}</el-button>
  </el-form-item>
</template>
<style lang="scss" scoped>
.dropdown-container {
  border: 1px solid var(--el-border-color);
  border-radius: 4px;
  padding: 10px;
  position: relative;
  &:last-child {
    margin-bottom: 0 !important;
  }
  &:hover {
    .dropdown-del {
      display: block;
    }
  }
  .dropdown-item {
    display: flex;
    align-items: center;
    .title {
      width: 30px;
      //   text-align: right;
      margin-right: 10px;
    }
    .dropdown-button {
      height: 32px;
      width: 100%;
    }
  }
  .dropdown-del {
    width: 22px;
    height: 22px;
    line-height: 22px;
    border: 1px solid var(--el-color-danger);
    border-radius: 50%;
    text-align: center;
    position: absolute;
    top: -10px;
    right: -10px;
    display: none;
    cursor: pointer;
    .el-icon {
      color: var(--el-color-danger);
    }
  }
}
.dropdown-pop {
  .dropdown-list {
    display: flex;
    flex-wrap: wrap;
    max-height: 300px;
    overflow-y: auto;
    .dropdown-icon-item {
      width: 30px;
      height: 30px;
      justify-content: center;
      margin: 4px;
      cursor: pointer;
    }
  }
}

.add-tab {
  width: 100%;
}
</style>
