<script setup>
import { toRef, defineProps } from "vue";
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { t } = I18n.useTranslate();
const props = defineProps({
  info: {
    //Item值
    type: Object,
    default: {},
  },
});

const refInfo = toRef(props, "info");
const tempText = refInfo.value.CURR_VAL + refInfo.value.PARA_UNITS;
</script>
<template>
  <el-card :body-style="{ padding: '2px' }">
    <el-form label-align="right" label-width="auto">
      <el-form-item
        :label="t('tb_param_name') + '[Group:' + refInfo.PARA_GROUP + ']'"
      >
        <el-input v-model="tempText" disabled></el-input>
      </el-form-item>
      <el-form-item :label="t('param_item_pre_ver')">
        <el-input v-model="refInfo.PRE_VAL" disabled></el-input>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<style type="scss" scoped></style>
