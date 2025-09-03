<script setup>
import { Hooks } from "@lcp/xrenderer";
import { computed } from "vue";
import { getCurrentValue } from "../../utils/comData";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
// 当有宽度或者高度时候展示固定选项的特殊操作
const getSpecialValue = computed(() => (item) => {
  const specilaKeys = ["width", "height"];
  const {
    modelValue,
    propInfo: { propChildBind, propBind },
  } = props;
  return (
    propBind === "style" &&
    specilaKeys.includes(propChildBind) &&
    (modelValue || {})[propChildBind] &&
    item.value === "300px"
  );
});

const getChangeValue = (value)=>{
  const {
    modelValue={},
    propInfo: { propChildBind },
  } = props;
  propChildBind && propChildBind === 'height' && ['maxHeight','minHeight'].forEach(v=>delete modelValue[v])
  propChildBind && propChildBind === 'width' && ['maxWidth','minWidth'].forEach(v=>delete modelValue[v])
  return propChildBind ? {...(modelValue||{}),[propChildBind]:value} : value;;
}
</script>
<template>
  <el-form-item :label="t(props.propInfo.propLabel)">
    <el-button
      :type="
        getCurrentValue(props) === item.value || getSpecialValue(item)
          ? 'primary'
          : 'default'
      "
      round
      :title="item.title"
      v-for="item in props.propInfo.options"
      @click="emits('update:modelValue', getChangeValue(item.value))"
    >
      {{ t(item.label) }}
      <template v-if="item.icon">
        <i :class="item.icon" v-if="item.icon.includes('fa')"></i>
        <el-icon v-else>
          <component :is="item.icon" />
        </el-icon>
      </template>
    </el-button>
  </el-form-item>
</template>
<style scoped lang="scss">
:deep(.el-form-item__content) {
  justify-content: flex-end;
}
.el-button {
  margin: 0 0 8px -1px !important;
  border-radius: 0 !important;
  &:first-child {
    border-radius: 4px 0 0 4px;
  }
  &:last-child {
    border-radius: 0 4px 4px 0;
  }
}
</style>
