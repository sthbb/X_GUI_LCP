<template>
    <div class="x-lcp">
        <XDesigner :modelValue="props.modelValue" @update:modelValue="(v) => emits('update:modelValue', v)" />
    </div>
  </template>
  
  <script setup>
import { defineProps, defineEmits } from 'vue'
import { XDesigner } from '@lcp/xdesigner'
// import '@lcp/xdesigner/style.css'
//XDesigner
console.log(XDesigner, 'XDesigner')
const props = defineProps({
  modelValue: {}
})
const emits = defineEmits(['update:modelValue'])
</script>
<style lang="scss">
@import '@lcp/xdesigner/style.css';
.x-lcp{
  width: 100%;
  height: 100%;
}
</style>
<style lang="scss">
//这里的样式要处理一下全部增加lcp-designer 前缀
@import '@lcp/xwidgets/es/wrap-style.css';
</style>