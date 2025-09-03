<script setup>
import { defineProps, defineEmits } from "vue";
import { Hooks } from "@lcp/xrenderer";

const { I18n } = Hooks;
//props
const props = defineProps({
  tags: {
    type: Array,
    default: () => [],
  },
  activedId: {
    type: String,
    default: () => null,
  },
});

//翻译方法
const { t } = I18n.useTranslate();

const emits = defineEmits(["click", "close"]);
</script>
<template>
  <div class="c-tags">
    <span :key="tag.id" v-for="tag of props.tags">
      <el-tag
        :class="['c-tag', 'm-r-10', { 'cursor-pointer': activedId !== tag.id }]"
        :type="activedId === tag.id ? '' : 'info'"
        :effect="activedId === tag.id ? 'dark' : 'light'"
        :disable-transitions="true"
        :closable="tag?.closable ?? true"
        @click="() => emits('click', tag)"
        @close="() => emits('close', tag)"
        >{{ t(tag.label) }}</el-tag
      >
    </span>
  </div>
</template>
