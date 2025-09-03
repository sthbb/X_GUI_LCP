<script setup>
import { Hooks } from "@lcp/xrenderer";
import XFilterColor from "@/components/editors/concrete/styleSetting/XFilterColor.vue";
import { getChangeValue } from "../../../utils/comData";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();

const getCurrentValue = () => {
  const {
    propInfo: { propChildBind },
  } = props;
  const newValue =
    (propChildBind && props.modelValue
      ? props.modelValue[propChildBind]
      : props.modelValue) || "";
  return newValue.includes("!important")
    ? newValue.split("!important")[0]
    : newValue;
};

//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel || '')"
    :class="props.propInfo.className"
  >
    <XFilterColor
      :modelValue="getCurrentValue(props)"
      @update:modelValue="
        (v) => emits('update:modelValue', getChangeValue(v, props))
      "
    >
      <div class="background-container">
        <div class="background-color flex-box">
          <span
            :class="[
              'color',
              {
                'no-color': getCurrentValue() === 'none' || !getCurrentValue(),
                transparent: getCurrentValue() === 'transparent',
              },
            ]"
            :style="{ backgroundColor: getCurrentValue() || 'none' }"
          />
          <span v-if="getCurrentValue()">{{ getCurrentValue() }}</span>
        </div>
      </div>
    </XFilterColor>
  </el-form-item>
</template>
<style lang="scss" scoped>
.el-form-item__content {
  > div {
    width: 100%;
  }
}
.background-container {
  height: 30px;
  width: 100%;
  border-radius: 4px;
  border: 1px solid var(--el-border-color);
  padding: 0 10px;
  display: flex;
  align-items: center;
  box-sizing: border-box;
  cursor: pointer;
  .background-color {
    gap: 8px;
    .color {
      height: 20px;
      width: 20px;
      border-radius: 4px;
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
      &.no-color {
        background-color: #fff !important;
        border: 1px solid var(--el-border-color);
        position: relative;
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
  }
}
</style>
