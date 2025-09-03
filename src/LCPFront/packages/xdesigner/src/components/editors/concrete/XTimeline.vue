<script setup>
import { Hooks, Utils } from "@lcp/xrenderer";

import XFilterColor from "@/components/editors/concrete/styleSetting/XFilterColor.vue";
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
    ctype: "c-timeline-item",
    hasExpand: true,
    isExpand: true,
    body: [],
    dndKey: Identity.newDndKey(),
  });
  emits("update:modelValue", newValue);
};
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <div
      class="timeline-container m-b-10"
      v-for="(item, index) in props.modelValue || []"
    >
      <div class="timeline-item m-b-10">
        <div class="title">{{ t("tb_menu_icon") }}</div>
        <el-popover
          placement="bottom-start"
          trigger="click"
          popper-class="timeline-pop"
        >
          <template #reference>
            <el-button :icon="item.icon" class="timeline-button"> </el-button>
          </template>
          <ul class="timeline-list">
            <li
              class="timeline-icon-item flex-box"
              v-for="item in elIconList"
              @click="changeTime(item, index, 'icon')"
            >
              <i :class="item" v-if="(item ?? '').startsWith('fa')" width="20px"></i>
              <el-icon v-else>
                <component :is="item" width="20px"/>
              </el-icon>
            </li>
          </ul>
        </el-popover>
      </div>
      <div class="timeline-item m-b-10">
        <div class="title">{{ t("colorset_color") }}</div>
        <XFilterColor
          class="w-100"
          :modelValue="item.color"
          @update:modelValue="(v) => changeTime(v, index, 'color')"
        />
      </div>
      <div class="timeline-item m-b-10">
        <div class="title">{{ t("tb_log_time") }}</div>
        <el-input
          :modelValue="item.time"
          @update:modelValue="(v) => changeTime(v, index, 'time')"
        />
      </div>
      <div class="timeline-item">
        <div class="title">{{ t("panel_title") }}</div>
        <el-input
          :modelValue="item.title"
          @update:modelValue="(v) => changeTime(v, index, 'title')"
        />
      </div>
      <div class="timeline-del" @click="toDel(index)">
        <el-icon :size="15">
          <SemiSelect />
        </el-icon>
      </div>
    </div>
    <el-button class="add-tab" @click="toAdd">{{ t("a_add") }}</el-button>
  </el-form-item>
</template>
<style lang="scss" scoped>
.timeline-container {
  border: 1px solid var(--el-border-color);
  border-radius: 4px;
  padding: 10px;
  position: relative;
  margin-right: 7px;
  &:last-child {
    margin-bottom: 0 !important;
  }
  &:hover {
    .timeline-del {
      display: block;
    }
  }
  .timeline-item {
    display: flex;
    align-items: center;
    .title {
      width: 30px;
      text-align: right;
      margin-right: 10px;
    }
    .timeline-button {
      height: 32px;
      width: 100%;
    }
  }
  .timeline-del {
    width: 16px;
    height: 16px;
    line-height: 16px;
    border: 1px solid var(--el-color-danger);
    border-radius: 50%;
    text-align: center;
    position: absolute;
    top: -8px;
    right: -8px;
    display: none;
    cursor: pointer;
    .el-icon {
      color: var(--el-color-danger);
    }
  }
}
.timeline-pop {
  .timeline-list {
    display: flex;
    flex-wrap: wrap;
    max-height: 300px;
    overflow-y: auto;
    .timeline-icon-item {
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
  margin-right: 7px;
}
</style>
