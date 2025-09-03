<script>
//CMenuItem
export default {
  name: "CMenuItem",
};
</script>
<script setup>
import { defineProps, defineEmits, onMounted, toRef, computed, ref } from "vue";
import { Hooks } from "@lcp/xrenderer";
import {
  Document,
  Menu as IconMenu,
  Location,
  Setting,
} from "@element-plus/icons-vue";
const props = defineProps({
  menuItem: {
    type: Object,
  },
});

const { I18n } = Hooks;
//翻译方法
const { t } = I18n.useTranslate();

const emits = defineEmits(["leafClick"]);

//默认选中的问题处理
const refMenuItemButton = ref();

//处理默认选中打开tag的问题
const refMenuItem = toRef(props, "menuItem");
const refIsLeaf = computed(() => (refMenuItem.value?.subs?.length ?? 0) <= 0);

if (refIsLeaf.value && refMenuItem.value.actived) {
  onMounted(() => {
    refMenuItemButton?.value?.$el?.click?.();
  });
}
</script>
<template>
  <template v-if="menuItem?.subs?.length">
    <el-sub-menu :index="`${menuItem.id}`" class="c-submenu">
      <template #title>
        <el-icon><Setting /></el-icon>
        <span>{{ t(menuItem.label) }}</span>
      </template>
      <CMenuItem
        v-for="subMenuItem of menuItem.subs"
        :menuItem="subMenuItem"
        @leafClick="(...p) => emits('leafClick', ...p)"
      />
    </el-sub-menu>
  </template>
  <template v-else>
    <el-menu-item
      ref="refMenuItemButton"
      :index="`${menuItem.id}`"
      @click="
        (evt) =>
          emits('leafClick', { evt: evt, menuItem: menuItem, leaf: true })
      "
      class="c-menu-item"
    >
      <el-icon><Document /></el-icon>
      <template #title>{{ t(menuItem.label) }}</template>
    </el-menu-item>
  </template>
</template>
