<script setup>
import { defineProps } from "vue";
const props = defineProps({
  caption: {
    type: String,
  },
});
</script>
<template>
  <el-card class="box-card">
    <template #header>
      <div class="card-header">
        <span>{{ props.caption }}</span>
      </div>
    </template>
    <template #default>
      <slot></slot>
    </template>
  </el-card>
</template>
