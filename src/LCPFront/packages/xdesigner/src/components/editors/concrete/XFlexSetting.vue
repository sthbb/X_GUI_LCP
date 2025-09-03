<script setup>
import { defineProps, defineEmits, reactive, ref, watch, computed } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { initDatas, camelToHyphen } from "../../utils/flexSettingInit.js";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue"]);
const getInitData = reactive(initDatas);
// 筛选
const selectFlex = (subject, item) => {
  let newValue = props.modelValue || { diaplay: "flex" };
  newValue[subject] = camelToHyphen(item.value);
  emits("update:modelValue", newValue);
};
// 获取默认高亮项
const getActive = computed(() => (item, subject) => {
  const hasModelValue =
    props.modelValue &&
    Object.keys(props.modelValue).length > 0 &&
    props.modelValue[subject];
  const hasDefaultValue = Object.keys(props.propInfo.defaultValue).length > 0;
  return hasModelValue
    ? item.value === props.modelValue[subject]
    : hasDefaultValue && item.value === props.propInfo.defaultValue[subject];
});
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <div class="x-flex">
      <!-- <div class="x-flex-label">{{ t("x_flex_setting") }}</div> -->
      <div
        :class="['x-flex-item', `x-flex-${subject}`]"
        v-for="subject in Object.keys(getInitData)"
      >
        <el-tooltip
          effect="light"
          placement="top"
          :content="t(item.label)"
          v-for="item in getInitData[subject]"
        >
          <div
            :class="['x-flex-svg-box', { active: getActive(item, subject) }]"
            @click="selectFlex(subject, item)"
          >
            <img :src="item.img" alt="" width="18" height="18" />
          </div>
        </el-tooltip>
      </div>
    </div>
  </el-form-item>
</template>
<style lang="scss" scoped>
.x-flex {
  background: #ececec;
  margin: 0;
  padding: 6px 10px;
  .x-flex-label {
    font-size: 12px;
  }
  .x-flex-item {
    display: flex;
    margin-top: 4px;
    .x-flex-svg-box {
      background: #fff;
      border-right: 1px solid #e8e9eb;
      box-shadow: 0 0 0 0 transparent;
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 6px 12px;
      overflow: hidden;
      cursor: pointer;
      &.active {
        border: 0.5px solid #144bcc;
        img {
          filter: drop-shadow(#144bcc 40px 0);
          transform: translateX(-40px);
        }
      }
      &:first-child {
        border-radius: 4px 0 0 4px;
      }
      &:last-child {
        border-right: none;
        border-radius: 0 4px 4px 0;
      }
    }
  }
}
</style>
