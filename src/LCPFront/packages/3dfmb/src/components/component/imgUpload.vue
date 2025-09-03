<script setup>
import { ref, watch } from "vue";
const props = defineProps({
  imageUrl: "",
  disable: "",
});
const emits = defineEmits(["clearImagurl"]);
const fileList = ref([]);
const dialogImageUrl = ref(props.imageUrl);
const dialogVisible = ref(false);

const handleRemove = () => {
  fileList.value = [];
  dialogImageUrl.value = "";
  emits("clearImagurl");
};
const handlePictureCardPreview = (file) => {
  dialogVisible.value = true;
};
const handleFlieChange = (file) => {
  fileList.value = [];
  fileList.value.push(file);
  dialogImageUrl.value = URL.createObjectURL(file.raw);
};
const getImgFile = () => {
  if (fileList.value.length > 0) {
    return fileList.value[0].raw;
  } else {
    return null;
  }
};
defineExpose({
  getImgFile,
});
watch(
  () => props,
  (newVal) => {
    dialogImageUrl.value = newVal.imageUrl;
  },
  {
    deep: true,
  }
);
</script>

<template>
  <div
    class="imgUpload el-upload-list el-upload-list--picture-card"
    v-if="dialogImageUrl != ''"
  >
    <img class="el-upload-list__item-thumbnail" :src="dialogImageUrl" alt="" />
    <span class="el-upload-list__item-actions">
      <span
        class="el-upload-list__item-preview"
        @click="handlePictureCardPreview()"
      >
        <el-icon><zoom-in /></el-icon>
      </span>
      <span
        v-if="props.disable"
        class="el-upload-list__item-delete"
        @click="handleRemove()"
      >
        <el-icon><Delete /></el-icon>
      </span>
    </span>
    <el-dialog v-model="dialogVisible">
      <img w-full :src="dialogImageUrl" alt="Preview Image" />
    </el-dialog>
  </div>
  <el-upload
    v-else
    class="imgUpload"
    :file-list="fileList"
    :limit="1"
    list-type="picture-card"
    action="#"
    :auto-upload="false"
    :show-file-list="false"
    :on-change="handleFlieChange"
  >
    <el-icon><Plus /></el-icon>
  </el-upload>
</template>
<style lang="scss" scoped>
.imgUpload {
  width: 60px;
  height: 60px;
  margin-bottom: 10px;
}
:deep(.el-upload--picture-card) {
  --el-upload-picture-card-size: 60px;
}
</style>
