<script setup>
import { ref } from "vue";

import { useI18n } from "vue-i18n";

const { t } = useI18n();

const langValue = ref("zh_cn");

const langOptions = [
  {
    value: "zh_cn",
    label: "简体中文",
  },
  {
    value: "en",
    label: "English",
  },
];

console.log(t("headbar_title"));
const themeValue = ref("default");

const themeOptions = [
  {
    value: "default",
    label: "默认",
  },
  {
    value: "simple",
    label: "简约",
  },
];
</script>

<template>
  <div class="x-headbar">
    <!-- <span>{{ $t("headbar_title") }}</span
    >----------
    <span>{{ t("headbar_title") }}</span> -->

    <el-select v-model="langValue" placeholder="Select">
      <el-option
        v-for="item in langOptions"
        :key="item.value"
        :label="item.label"
        :value="item.value"
      />
    </el-select>

    <el-select v-model="themeValue" placeholder="Select">
      <el-option
        v-for="item in themeOptions"
        :key="item.value"
        :label="item.label"
        :value="item.value"
      />
    </el-select>
  </div>
</template>
