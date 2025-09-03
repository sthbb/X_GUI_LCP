<template>
   <darkJsonViewer :jsonData="responseData.Content" :previewMode="previewMode" v-if="responseData.IsJson"
      :show-array-index="showArrayIndex"></darkJsonViewer>
   <div v-else style="padding:5px 5px;">{{ responseData.Content }}</div>
</template>
<script setup>
import darkJsonViewer from '@/components/darkJsonViewer'
/**
 * 属性定义区域
 */
const props = defineProps({
   //响应数据
   responseData: {
      type: Object
   },
   //显示模式，true时，json显示折叠，false不显示折叠
   previewMode: {
      type: Boolean,
      default: false
   },
   showArrayIndex: {
      type: Boolean,
      default: true,
   }
})
</script>
<style scoped></style>