<script setup>
import { defineProps, defineEmits } from "vue";
import XValidateSelectet from "./XValidateSelectet.vue";
import XReloadSelect from "./XReloadSelect.vue";
import XConfirmBind from "../conditions/XConfirmBind.vue";
import XPromptBind from "../conditions/XPromptBind.vue";
import XOutputVar from "./XOutputVar.vue";

const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);
</script>
<template>
  <div class="x-behaviors-settings">
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>执行开始前</span>
        </div>
      </template>
      <template #default>
        <el-form :model="props.modelValue" label-width="120px">
          <el-form-item label="验证表单">
            <XValidateSelectet v-model="props.modelValue['validate']" />
          </el-form-item>
        </el-form>
      </template>
    </el-card>
    <div class="x-confirm-bind">
      <XConfirmBind v-model="props.modelValue['confirm']" />
    </div>
    <div class="x-prompt-bind">
      <XPromptBind v-model="props.modelValue['prompt']" />
    </div>
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>执行完毕后</span>
        </div>
      </template>
      <template #default>
        <el-form :model="props.modelValue" label-width="120px">
          <el-form-item label="关闭窗口">
            <el-switch v-model="props.modelValue['close']" />
          </el-form-item>
          <el-form-item label="刷新组件">
            <XReloadSelect v-model="props.modelValue['reload']" />
          </el-form-item>
        </el-form>
      </template>
    </el-card>
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>返回值</span>
        </div>
      </template>
      <template #default>
        <el-form :model="props.modelValue" label-width="0px">
          <el-form-item prop="outputVar">
            <XOutputVar v-model="props.modelValue['outputVar']" />
          </el-form-item>
        </el-form>
      </template>
    </el-card>
  </div>
</template>
<style scoped>
.x-behaviors-settings > div {
  margin-top: 20px;
}
</style>
