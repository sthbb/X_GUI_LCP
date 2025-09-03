<script setup>
import { ref } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { filterColors } from "../../../utils/initDefaultData.js";

const { I18n } = Hooks;
//属性
const props = defineProps({
  modelValue: "",
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue"]);
const colors = ref(filterColors);
const tabType = ref(1);
const isVisible = ref(false);
const selectColor = (color) => {
  emits("update:modelValue", color + "!important");
};
</script>
<template>
  <div>
    <el-popover
      placement="bottom-end"
      trigger="click"
      :teleported="false"
      width="280px"
    >
      <template #reference>
        <slot>
          <div
            :class="[
              'no-color',
              {
                'default-color':
                  props.modelValue === 'none' || !props.modelValue,
                transparent: props.modelValue === 'transparent',
              },
            ]"
            :style="{ backgroundColor: props.modelValue }"
          ></div>
        </slot>
      </template>
      <div
        class="filter-color-container"
        :style="{ height: tabType === 1 ? 'auto' : '270px' }"
      >
        <div class="title-box">
          <span
            @click="
              tabType = 1;
              isVisible = false;
            "
            :class="{ active: tabType === 1 }"
            >{{ t("primary_color") }}</span
          >
          <span
            @click="
              tabType = 2;
              isVisible = true;
            "
            :class="{ active: tabType === 2 }"
          >
            {{ t("custorm_color") }}
          </span>
        </div>
        <template v-if="tabType === 1">
          <div class="color-item flex-box" v-for="item in colors">
            <span class="color-title">{{ item.title }}</span>
            <div>
              <div class="colors-box">
                <el-tooltip
                  :content="t(colorItem.title)"
                  placement="top"
                  v-for="colorItem in item.colors"
                  :disabled="!item.title"
                >
                  <div
                    :class="[
                      'no-color',
                      'cursor-pointer',
                      {
                        transparent: colorItem.color === 'transparent',
                        'default-color': colorItem.color === 'none',
                      },
                    ]"
                    :style="{ backgroundColor: colorItem.color }"
                    @click="selectColor(colorItem.color)"
                  ></div>
                </el-tooltip>
              </div>
            </div>
          </div>
        </template>
        <template v-if="tabType === 2">
          <el-color-picker
            :visible="isVisible"
            popper-class="filter-color"
            :teleported="false"
            @change="selectColor"
            v-model="props.modelValue"
          />
        </template>
      </div>
    </el-popover>
  </div>
</template>
<style lang="scss" scoped>
.no-color {
  height: 32px;
  width: 32px;
  border-radius: 4px;
  border: 1px solid var(--el-border-color);
  position: relative;
  box-sizing: border-box;
  &.transparent {
    background-color: #fff;
    background-image: linear-gradient(
        45deg,
        #f7f8fa 25%,
        transparent 0,
        transparent 75%,
        #f7f8fa 0,
        #f7f8fa
      ),
      linear-gradient(
        45deg,
        #f7f8fa 25%,
        transparent 0,
        transparent 75%,
        #f7f8fa 0,
        #f7f8fa
      );
    background-position: 0 0, 5px 5px;
    background-size: 10px 10px;
  }
  &.default-color {
    background-color: #fff !important;
    &::before {
      position: absolute;
      content: "";
      transform: rotate(-45deg) translateY(-50%);
      width: 100%;
      height: 2px;
      background-color: #f23d3d;
      display: block;
      margin-top: 50%;
    }
  }
}
.filter-color-container {
  position: relative;
  .title-box {
    padding: 0 0 12px;
    border-bottom: 1px solid #e8e9eb;
    margin-bottom: 12px;
    > span {
      margin-top: 12px;
      cursor: pointer;
      &:first-child {
        margin-right: 30px;
      }
    }
    .active {
      color: var(--el-color-primary);
    }
  }
  .color-item {
    gap: 10px;
    margin-bottom: 10px;
    &:last-child {
      margin-bottom: 0;
    }
    .color-title {
      display: flex;
      align-items: center;
      justify-content: flex-end;
      width: -webkit-fill-available;
      width: fill-available;
    }
    .colors-box {
      width: 150px;
      display: flex;
      gap: 10px;
    }
  }
  :deep(.el-color-picker__trigger) {
    display: none !important;
  }
}
:deep(.filter-color.el-popper.el-color-dropdown) {
  width: 230px !important;
  top: 42px !important;
  left: 0px !important;
  .el-color-svpanel {
    width: 210px !important;
  }
  .el-color-dropdown__value {
    width: 120px !important;
  }
}
</style>
