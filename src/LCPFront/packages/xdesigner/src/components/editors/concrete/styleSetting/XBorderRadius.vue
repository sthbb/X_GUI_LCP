<script setup>
import { ref } from "vue";
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
const refType = ref(1);

const borderRadius = [
  "border-top-left-radius",
  "border-top-right-radius",
  "border-bottom-right-radius",
  "border-bottom-left-radius",
];
const getCurrentValue = (type) => {
  const newValue = props.modelValue || {};
  const radiusIsEqual = borderRadius.every(
    (v) => newValue[v] === newValue[borderRadius[0]]
  );
  return type !== "radius"
    ? newValue[borderRadius[type]]
    : radiusIsEqual
    ? newValue[borderRadius[0]]
    : null;
};

const getChangeValue = (value, type) => {
  const newValue = props.modelValue || {};
  type === "radius"
    ? borderRadius.forEach((v) =>
        value !== null ? (newValue[v] = value) : newValue[v]
      )
    : (newValue[borderRadius[type]] = value);
  emits("update:modelValue", newValue);
};
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel || '')"
    :class="props.propInfo.className"
  >
    <div class="radius-box w-100">
      <div class="radius-setting flex-box m-b-10">
        <div class="radius-types flex-box">
          <div
            :class="['radius-type', { active: refType === index }]"
            @click="refType = index"
            v-for="index of 2"
          ></div>
        </div>
        <el-select
          :disabled="refType === 2"
          :model-value="getCurrentValue('radius')"
          :placeholder="t('com_select_placeholder')"
          :filterable="props.propInfo.filterable"
          :clearable="props.propInfo.clearable || true"
          @update:modelValue="(v) => getChangeValue(v, 'radius')"
        >
          <el-option
            v-for="item in props.propInfo.options || []"
            :key="item.value"
            :label="t(item.label)"
            :value="item.value"
          />
        </el-select>
      </div>
      <div class="radius-value" v-if="refType === 2">
        <el-select
          v-for="index of 4"
          :key="index"
          :model-value="getCurrentValue(index - 1)"
          :placeholder="t('com_select_placeholder')"
          :filterable="props.propInfo.filterable"
          :clearable="props.propInfo.clearable || true"
          @update:modelValue="(v) => getChangeValue(v, index - 1)"
        >
          <el-option
            v-for="item in props.propInfo.options || []"
            :key="item.value"
            :label="t(item.label)"
            :value="item.value"
          />
        </el-select>
      </div>
      <div class="radius-value" v-if="refType === 2">
        <div class="radius-value-direction" v-for="index of 4"></div>
      </div>
    </div>
  </el-form-item>
</template>
<style lang="scss" scoped>
.radius-setting {
  gap: 10px;
  .radius-type {
    background: #f7f7f9;
    height: 28px;
    position: relative;
    width: 28px;
    cursor: pointer;
    &:first-child {
      border-radius: 4px 0 0 4px;
      &::before {
        border: 2px solid #5c5f66;
        border-radius: 2px;
        content: "";
        display: block;
        height: 14px;
        width: 14px;
        position: absolute;
        top: 7px;
        left: 7px;
        box-sizing: border-box;
      }
    }
    &:last-child {
      border-left: 1px solid #e8e9eb;
      border-radius: 0 4px 4px 0;
      &::before {
        border: 2px solid #5c5f66;
        border-radius: 2px;
        content: "";
        height: 14px;
        width: 14px;
        position: absolute;
        top: 7px;
        left: 7px;
        box-sizing: border-box;
      }
      &::after {
        color: #f7f7f9;
        content: "＋";
        font-size: 1.875rem;
        font-weight: 900;
        position: absolute;
        top: -1px;
        left: 1px;
      }
    }
    &.active {
      &::before,
      &::after {
        border-color: var(--el-color-primary);
      }
    }
  }
}
.radius-value {
  display: flex;
  align-items: center;
  gap: 10px;
  .radius-value-direction {
    flex: 1;
    text-align: center;
    border: 0 solid #5c5f66;
    border-radius: 2px;
    height: 8px;
    width: 8px;
    margin: 0 auto;
    &:first-child {
      border-left-width: 2px;
      border-top-width: 2px;
    }
    &:nth-child(2) {
      border-top-width: 2px;
      border-right-width: 2px;
    }
    &:nth-child(3) {
      border-right-width: 2px;
      border-bottom-width: 2px;
    }
    &:nth-child(4) {
      border-left-width: 2px;
      border-bottom-width: 2px;
    }
  }
  &:last-child {
    display: grid;
    grid-template-columns: repeat(4, 25%);
    height: 30px;
    text-align: center;
    gap: 0;
  }
}
</style>
