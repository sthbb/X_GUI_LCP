<script setup>
import { defineProps, defineEmits, reactive, ref, watch, computed } from "vue";
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue"]);
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <div class="x-position">
      <div class="position_inner"></div>
      <el-input
        :class="['position_input', `input_${item}`]"
        v-for="item in ['left', 'right', 'top', 'bottom']"
        :model-value="props.modelValue ? props.modelValue[item] : null"
        @update:modelValue="
          (v) =>
            emits('update:modelValue', {
              ...(props.modelValue || {}),
              [item]: v,
            })
        "
      />
      <div
        :class="['position_loc', 'position_' + item]"
        v-for="item in ['lt', 'lb', 'rt', 'rb']"
      ></div>
    </div>
  </el-form-item>
</template>
<style lang="scss" scoped>
.x-position {
  background-color: #e0efff;
  overflow: hidden;
  padding: 18px;
  position: relative;
  width: 100%;
  .position_inner {
    background-color: #fff;
    height: 100%;
    min-height: 20px;
    padding: 2px;
    width: 100%;
  }
  .position_input {
    background: none;
    border: none;
    color: rgba(0, 0, 0, 0.85);
    font-size: 12px;
    padding: 0;
    position: absolute;
    text-align: center;
    transform: scale(0.8);
    :deep(.el-input__wrapper) {
      background-color: #e0efff;
      box-shadow: none;
      .el-input__inner {
        text-align: center;
      }
    }
    &.input_left {
      height: 100%;
      left: -6px;
      top: 0;
      width: 28px !important;
    }
    &.input_right {
      height: 100%;
      right: -6px;
      top: 0;
      width: 28px !important;
    }
    &.input_top {
      height: 14px;
      left: 0;
      right: 0;
      top: 2px;
      width: 100%;
    }
    &.input_bottom {
      bottom: 0;
      height: 14px;
      left: 0;
      right: 0;
      width: 100%;
    }
  }
  .position_loc {
    background-color: #fff;
    height: 50px;
    position: absolute;
    width: 2px;
    &.position_rb {
      bottom: -24px;
      right: 0;
      transform: rotate(-45deg);
    }
    &.position_rt {
      right: 0;
      top: -24px;
      transform: rotate(45deg);
    }
    &.position_lb {
      bottom: -24px;
      left: 0;
      transform: rotate(45deg);
    }
    &.position_lt {
      left: 0;
      top: -24px;
      transform: rotate(-45deg);
    }
  }
}
</style>
