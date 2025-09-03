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
const marginCurType = ref(0);
const marginsType = [
  "margin-top",
  "margin-right",
  "margin-bottom",
  "margin-left",
  "padding-top",
  "padding-right",
  "padding-bottom",
  "padding-left",
];
const margins = marginsType.filter((v) => v.startsWith("margin-"));
const paddings = marginsType.filter((v) => v.startsWith("padding-"));
const getCurrentValue = (type) => {
  const newValue = props.modelValue || {};
  const marginIsEqual = margins.every(
    (v) => newValue[v] === newValue[margins[0]]
  );
  const paddingIsEqual = paddings.every(
    (v) => newValue[v] === newValue[paddings[0]]
  );
  const curTypeArr = type === "margin" ? margins : paddings;
  const marginOrPaddingValue =
    (type === "margin" && marginIsEqual) ||
    (type === "padding" && paddingIsEqual)
      ? newValue[curTypeArr[0]]
      : null;
  return type
    ? marginOrPaddingValue
    : newValue[marginsType[marginCurType.value]];
};
const getChangeValue = (type, value) => {
  const newValue = props.modelValue || {};
  const curTypeArr = type === "margin" ? margins : paddings;
  ["margin", "padding"].includes(type)
    ? curTypeArr.forEach((v) =>
        value ? (newValue[v] = value) : delete newValue[v]
      )
    : (newValue[type] = value);
  emits("update:modelValue", newValue);
};
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel || '')"
    :class="props.propInfo.className"
  >
    <div class="margin-box w-100">
      <div class="margin-settings-types display-flex">
        <div class="setting-types display-flex">
          <div
            :class="['setting-type', { active: refType === 1 }]"
            @click="refType = 1"
          ></div>
          <div
            :class="['setting-type', { active: refType === 2 }]"
            @click="refType = 2"
          >
            <div v-for="index of 2"></div>
          </div>
        </div>
        <template v-if="refType === 1">
          <div class="text-center">
            <el-select
              :disabled="refType === 2"
              :model-value="getCurrentValue('margin')"
              :placeholder="t('com_select_placeholder')"
              :filterable="props.propInfo.filterable"
              :clearable="props.propInfo.clearable || true"
              @update:modelValue="(v) => getChangeValue('margin', v)"
            >
              <el-option
                v-for="item in props.propInfo.options || []"
                :key="item.value"
                :label="t(item.label)"
                :value="item.value"
              />
            </el-select>
            <span class="f-12">{{ t("custom_margin") }}</span>
          </div>
          <div class="text-center">
            <el-select
              :disabled="refType === 2"
              :model-value="getCurrentValue('padding')"
              :placeholder="t('com_select_placeholder')"
              :filterable="props.propInfo.filterable"
              :clearable="props.propInfo.clearable || true"
              @update:modelValue="(v) => getChangeValue('padding', v)"
            >
              <el-option
                v-for="item in props.propInfo.options || []"
                :key="item.value"
                :label="t(item.label)"
                :value="item.value"
              />
            </el-select>
            <span class="f-12">{{ t("custom_padding") }}</span>
          </div>
        </template>
      </div>
      <div class="margin-setting-img" v-if="refType === 2">
        <el-popover placement="bottom" trigger="click" v-for="index of 8">
          <template #reference>
            <div
              :class="['margin-item', 'margin-item-' + index]"
              @click="marginCurType = index - 1"
            >
              {{
                props.modelValue
                  ? props.modelValue[marginsType[index - 1]]
                  : null
              }}
            </div>
          </template>
          <el-select
            :model-value="getCurrentValue()"
            :placeholder="t('com_select_placeholder')"
            :filterable="props.propInfo.filterable"
            :clearable="props.propInfo.clearable || true"
            @update:modelValue="
              (v) => getChangeValue(marginsType[marginCurType], v)
            "
          >
            <el-option
              v-for="item in props.propInfo.options || []"
              :key="item.value"
              :label="t(item.label)"
              :value="item.value"
            />
          </el-select>
        </el-popover>
      </div>
    </div>
  </el-form-item>
</template>
<style lang="scss" scoped>
.margin-box {
  .margin-settings-types {
    gap: 10px;
    .setting-types {
      margin-top: -2px;
      .setting-type {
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
          div {
            &::before,
            &::after {
              position: absolute;
              background: #5c5f66;
              border-radius: 1px;
              content: "";
              display: block;
              height: 2px;
              width: 2px;
            }
          }
          div:first-child {
            &::before {
              left: 10px;
              top: 7px;
              width: 8px;
            }
            &::after {
              height: 8px;
              left: 7px;
              top: 10px;
            }
          }
          div:last-child {
            &::before {
              bottom: 7px;
              left: 10px;
              width: 8px;
            }
            &::after {
              top: 10px;
              height: 8px;
              right: 7px;
            }
          }
        }
        &.active {
          &::before,
          &::after {
            border-color: var(--el-color-primary);
          }
          div::before,
          div::after {
            background-color: var(--el-color-primary);
          }
        }
      }
    }
  }
  .margin-setting-img {
    background: url(data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjU2IiBoZWlnaHQ9IjEzMiIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48ZyBmaWxsPSJub25lIiBmaWxsLXJ1bGU9ImV2ZW5vZGQiPjxyZWN0IGZpbGw9IiNFRUYzRkUiIHdpZHRoPSIyNTYiIGhlaWdodD0iMTMyIiByeD0iNCIvPjxwYXRoIGQ9Ik0xLjU4LjgxNCAxMjggNjYgMS41OCAxMzEuMTg2QTMuOTk0IDMuOTk0IDAgMCAxIDAgMTI4VjRDMCAyLjcuNjIgMS41NDUgMS41OC44MTRaTTI1NiA0djEyNGMwIDEuMy0uNjIgMi40NTQtMS41OCAzLjE4NUwxMjggNjYgMjU0LjQyLjgxNEMyNTUuMzggMS41NDQgMjU2IDIuNyAyNTYgNFoiIGZpbGw9IiNFM0VFRkYiLz48cGF0aCBkPSJNMjExIDIzdjg2SDQ0VjIzaDE2N1ptLTEyIDZINTZ2NzRoMTQzVjI5WiIgZmlsbD0iI0ZGRiIvPjxwYXRoIGZpbGw9IiNGRkYiIGQ9Ik0xMTEgNTdoMzR2MThoLTM0eiIvPjwvZz48L3N2Zz4=);
    height: 132px;
    margin: 8px auto;
    position: relative;
    width: 256px;
    &::before,
    &::after {
      color: #b8babf;
      font-size: 10px;
      transform: scale(0.8);
      position: absolute;
    }
    &::before {
      content: "Margin";
      left: 2px;
      top: -2px;
    }
    &::after {
      content: "Padding";
      left: 56px;
      top: 26px;
    }
    .margin-item {
      word-wrap: break-word;
      align-items: center;
      border: 1px solid transparent;
      color: #5c5f66;
      cursor: pointer;
      display: flex;
      font-size: 12px;
      justify-content: center;
      line-height: 0.8;
      min-height: 14px;
      min-width: 40px;
      padding: 2px;
      position: absolute;
      &:hover {
        border-color: var(--el-color-primary);
        border-radius: 2px;
        color: var(--el-color-primary);
      }
      &.margin-item-1 {
        left: 50%;
        top: 4px;
        transform: translateX(-50%);
      }
      &.margin-item-2 {
        right: 4px;
        top: 50%;
        transform: translateY(-50%);
        width: 40px;
      }
      &.margin-item-3 {
        bottom: 4px;
        left: 50%;
        transform: translateX(-50%);
      }
      &.margin-item-4 {
        left: 4px;
        top: 50%;
        transform: translateY(-50%);
        width: 40px;
      }
      &.margin-item-5 {
        left: 50%;
        top: 34px;
        transform: translateX(-50%);
      }
      &.margin-item-6 {
        right: 60px;
        top: 50%;
        transform: translateY(-50%);
        width: 40px;
      }
      &.margin-item-7 {
        bottom: 34px;
        left: 50%;
        transform: translateX(-50%);
      }
      &.margin-item-8 {
        left: 60px;
        top: 50%;
        transform: translateY(-50%);
        width: 40px;
      }
    }
  }
}
</style>
