<script setup>
import { defineProps, defineEmits, ref, onMounted } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { Delete } from "@element-plus/icons-vue";
import { DesignerContext } from "../../hooks/index.js";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);

const { idList } = DesignerContext.useContext();

//验证Id规则
const validateIdRules = (rule, value, callback) => {
  //value不为undefined
  if (value) {
    //判断value是否合法
    const _duplicateList = idList.value.filter((_i) => _i._id === value);
    //重复Id的列表
    console.log(_duplicateList, "_duplicateList");
    const _duplicateCount = _duplicateList?.length ?? 0;
    if (_duplicateCount >= 2) {
      return callback(new Error("存在重复的id请检查"));
    }
  }
  //正确
  return callback();
};
const refRules = ref([
  { validator: validateIdRules, trigger: ["change", "blur"] },
]);

//表单项
const formItem = ref();
onMounted(() => {
  //立刻校验
  formItem.value.validate();
});
</script>
<template>
  <el-form-item
    prop="id"
    :rules="refRules"
    :label="t(props.propInfo.propLabel)"
    ref="formItem"
  >
    <el-input
      :modelValue="props.modelValue"
      @update:modelValue="(v) => emits('update:modelValue', v)"
    >
      <template #append>
        <el-button :icon="Delete" @click="(v) => emits('deleteProp')" />
      </template>
    </el-input>
  </el-form-item>
</template>
