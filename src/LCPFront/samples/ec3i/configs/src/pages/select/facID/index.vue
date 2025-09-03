<template>
  <el-select
    :value="props.facID"
    :placeholder="props.placeholder"
    :clearable="props.clearable"
    :style="props.styleStr"
    @change="props.change"
    @clear="props.clear"
    class="select"
    :disabled="props.disabled"
    :filterable="props.filterable"
    :transfer="props.transfer"
  >
    <el-option
      v-for="(item, index) in facIDList"
      :key="index"
      :value="item"
      :label="item"
    ></el-option>
  </el-select>
</template>

<script setup>
import { Utils } from "@lcp/xrenderer";
import { ref, onMounted } from "vue";
import { GetFactory } from "../../api";

const { request } = Utils;
const props = defineProps({
  placeholder: {
    type: String,
  },
  clearable: {
    type: Boolean,
    default: false,
  },
  styleStr: {
    type: String,
  },
  facID: {
    type: String,
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  filterable: {
    type: Boolean,
    default: false,
  },
  transfer: {
    type: Boolean,
    default: false,
  },
});

const facIDList = ref([]);

onMounted(() => {
  initComboFacId();
});
const emits = defineEmits("change", "clear");
//工厂数据
const initComboFacId = () => {
  request({
    method: "get",
    url: GetFactory,
  }).then((res) => {
    facIDList.value = res.data.list;
  });
};
//改变事件
const change = (event) => {
  emits("change", event.value);
};
//清空事件
const clear = (event) => {
  emits("clear", event);
};
</script>

<style>
.select {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
</style>
