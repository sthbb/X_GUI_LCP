<script setup>
import {
  defineProps,
  defineEmits,
  onMounted,
  ref,
  nextTick,
  useSlots,
  inject,
} from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { request } = Utils;
//属性
const props = defineProps({
  modelValue: {},
});

//这个是从父组件传入的slots
const _slots = useSlots();
//事件
const emits = defineEmits(["update:modelValue"]);

const i18nList = ref([]);

//获取多语言数据
const i18nApi = I18n.useI18nApi();
const locale = I18n.useInnerCurrentLang();

onMounted(() => {
  nextTick(async () => {
    const message = await request({
      url: i18nApi,
      reqData: {
        lang: locale?.value,
      },
    });
    i18nList.value = Object.keys(message).map((key) => {
      return { label: message[key], value: key };
    });
  });
});

const querySearch = (queryString, cb) => {
  const results = queryString
    ? i18nList.value.filter(createFilter(queryString))
    : i18nList.value;
  cb(results);
};

const createFilter = (queryString) => {
  return (restaurant) => {
    return (
      restaurant.value.toLowerCase().indexOf(queryString.toLowerCase()) === 0 ||
      restaurant.label.toLowerCase().indexOf(queryString.toLowerCase()) === 0
    );
  };
};
</script>
<template>
  <el-autocomplete
    :modelValue="props.modelValue"
    :fetch-suggestions="querySearch"
    @update:modelValue="(v) => emits('update:modelValue', v)"
  >
    <template #default="{ item }">
      <span style="float: left">{{ item.label }}</span>
      <span class="i18nValueStyle">{{ item.value }}</span>
    </template>
    <template #append v-if="_slots.append">
      <slot name="append"></slot>
    </template>
  </el-autocomplete>
</template>

<style lang="scss" scoped>
.i18nValueStyle {
  float: right;
  color: var(--el-text-color-secondary);
  font-size: 13px;
}
</style>
