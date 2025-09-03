<script setup>
import { ref } from "vue";
import { Hooks } from "@lcp/xrenderer";
import XFilterColor from "@/components/editors/concrete/styleSetting/XFilterColor.vue";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
let refType = ref(5);
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
const borders = ["border-top", "border-right", "border-bottom", "border-left"];
const getCurrentValue = (type) => {
  const newValue = props.modelValue || {};
  const isSame = borders.every(
    (v) => newValue[v + "-" + type] === newValue[borders[0] + "-" + type]
  );
  let result =
    refType.value === 5
      ? isSame
        ? newValue[borders[0] + "-" + type]
        : null
      : newValue[borders[refType.value - 1] + "-" + type];
  if (type === "color" && result && result.endsWith("!important")) {
    result = result.split("!important")[0];
  }
  return result;
};

const getChangeValue = (value, type) => {
  const newValue = props.modelValue || {};
  if (refType.value === 5) {
    borders.forEach((border) => {
      newValue[border + "-" + type] = value;
    });
  } else {
    newValue[`${borders[refType.value - 1]}-${type}`] = value;
  }
  emits("update:modelValue", newValue);
};
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel || '')"
    :class="props.propInfo.className"
  >
    <div class="border-box w-100">
      <div class="border-items">
        <div
          :class="[
            'border-item',
            borders[index - 1],
            { active: index === refType },
            { 'border-center': index === 5 },
          ]"
          v-for="index in 5"
          @click="refType = index"
        ></div>
      </div>
      <div class="border-setting">
        <el-select
          class="m-b-8"
          :model-value="getCurrentValue('width')"
          :placeholder="t('com_select_placeholder')"
          :filterable="props.propInfo.filterable"
          :clearable="props.propInfo.clearable || true"
          @update:modelValue="(v) => getChangeValue(v, 'width')"
        >
          <el-option
            v-for="item in props.propInfo.options || []"
            :key="item.value"
            :label="t(item.label)"
            :value="item.value"
          />
        </el-select>
        <div class="flex-box">
          <el-select
            class="m-r-10"
            style="width: calc(100% - 30px)"
            :model-value="getCurrentValue('style')"
            :placeholder="t('com_select_placeholder')"
            :filterable="props.propInfo.filterable"
            :clearable="props.propInfo.clearable || true"
            @update:modelValue="(v) => getChangeValue(v, 'style')"
          >
            <el-option
              v-for="item in props.propInfo.sOptions || []"
              :key="item.value"
              :label="t(item.label)"
              :value="item.value"
            />
          </el-select>
          <XFilterColor
            :modelValue="getCurrentValue('color')"
            @update:modelValue="(v) => getChangeValue(v, 'color')"
          />
        </div>
      </div>
    </div>
  </el-form-item>
</template>
<style lang="scss" scoped>
.m-b-8 {
  margin-bottom: 8px;
}
.border-box {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  .border-items {
    background: #f7f7f9;
    border-radius: 4px;
    height: 72px;
    position: relative;
    width: 72px;
    .border-item {
      cursor: pointer;
      height: 14px;
      position: absolute;
      width: 14px;
      position: absolute;
      box-sizing: border-box;
      border: 2px solid #d4d6d9;
      &.border-top {
        left: 50%;
        top: 7px;
        transform: translate(-50%);
        border-top-color: #5c5f66;
        &.active {
          border-top-color: var(--el-color-primary);
        }
      }
      &.border-center {
        left: 50%;
        top: 50%;
        transform: translate(-50%, -50%);
        border-color: #5c5f66;
        &.active {
          border-color: var(--el-color-primary);
        }
      }
      &.border-left {
        left: 0.4375rem;
        top: 50%;
        transform: translateY(-50%);
        border-left-color: #5c5f66;
        &.active {
          border-left-color: var(--el-color-primary);
        }
      }
      &.border-right {
        right: 7px;
        top: 50%;
        transform: translateY(-50%);
        border-right-color: #5c5f66;
        &.active {
          border-right-color: var(--el-color-primary);
        }
      }
      &.border-bottom {
        bottom: 0.4375rem;
        left: 50%;
        transform: translate(-50%);
        border-bottom-color: #5c5f66;
        &.active {
          border-bottom-color: var(--el-color-primary);
        }
      }
    }
  }
  .border-setting {
    flex: 1;
    padding-top: 6px;
  }
}
</style>
