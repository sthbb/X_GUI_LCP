<script setup>
import { ref } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { getChangeValue, getCurrentValue } from "../../../utils/comData";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
const label = ref("shadow_none");
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel || '')"
    :class="props.propInfo.className"
  >
    <div class="shadow-container flex-box w-100">
      <el-popover placement="top" :width="280" trigger="hover">
        <template #reference>
          <div class="shadow-preview">
            <div class="shadow-box"></div>
          </div>
        </template>
        <div class="pop-shadow-preview-box">
          <div class="f-12 m-b-10">{{ t("shadow_preview") }}</div>
          <div class="shadow-preview-box">
            <div class="shadow-preview">
              <div class="shadow-box"></div>
            </div>
            <div class="f-12">
              {{
                t(
                  (props.propInfo.options || []).find(
                    (v) => v.value === getCurrentValue(props)
                  )?.label || label
                )
              }}
            </div>
            <div class="shadow-value">{{ getCurrentValue(props) }}</div>
          </div>
        </div>
      </el-popover>
      <el-select
        :model-value="getCurrentValue(props)"
        :placeholder="t('com_select_placeholder')"
        :filterable="props.propInfo.filterable"
        :clearable="props.propInfo.clearable || true"
        @update:modelValue="
          (v) => emits('update:modelValue', getChangeValue(v, props))
        "
      >
        <el-option
          v-for="item in props.propInfo.options || []"
          :key="item.value"
          :label="t(item.label)"
          :value="item.value"
        />
      </el-select>
    </div>
  </el-form-item>
</template>
<style lang="scss" scoped>
.shadow-preview-box {
  border: 1px solid var(--el-border-color);
  border-radius: 4px;
  padding: 10px;

  .shadow-value {
    color: var(--el-text-color-secondary);
    margin-top: 6px;
  }

  .shadow-preview {
    width: 100%;
    height: 120px;
    margin-bottom: 10px;
    border: none;
  }
}

.shadow-preview {
  align-items: center;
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
  border: 1px solid hsla(0, 0%, 59%, 0.1);
  border-radius: 4px;
  display: flex;
  height: 28px;
  justify-content: center;
  overflow: hidden;
  width: 40px;
  position: relative;

  .shadow-box {
    width: 70%;
    height: 70%;
    background: #fff;
    box-shadow: transparent 0px 0px 0px 0px;
  }
}

.shadow-container {
  gap: 10px;
}
</style>
