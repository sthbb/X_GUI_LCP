<script setup>
import { ref, defineEmits, watch } from "vue";
import { Hooks } from "@lcp/xrenderer";
import industryBlueHeader from "@/assets/default/industry-blue-header.png";
import industryGreenHeader from "@/assets/default/industry-green-header.png";
import industryBlueSidebar from "@/assets/default/industry-blue-sidebar.png";
import industryGreenSidebar from "@/assets/default/industry-green-sidebar.png";

const { I18n } = Hooks;

const { t } = I18n.useTranslate();
const headers = [
  { name: "industry-blue-header", url: industryBlueHeader },
  { name: "industry-green-header", url: industryGreenHeader },
];
const siderbars = [
  { name: "industry-blue-sidebar", url: industryBlueSidebar },
  { name: "industry-green-sidebar", url: industryGreenSidebar },
];
const emits = defineEmits(["selectImg"]);
const props = defineProps({
  type: {
    type: Number,
    default: 1,
  },
  selctImgName: String,
});
const curImg = ref(null);
const dialogImageUrl = ref("");
const dialogVisible = ref(false);

const toSelectImg = (item) => {
  curImg.value = item.name;
  emits("selectImg", item.name);
};

const handlePictureCardPreview = (uploadFile) => {
  dialogImageUrl.value = uploadFile.url;
  dialogVisible.value = true;
};
watch(
  () => props.selctImgName,
  (value, oldValue) => {
    curImg.value = value;
  },
  { immediate: true }
);
</script>
<template>
  <div class="c-theme-images">
    <ul class="el-upload-list el-upload-list--picture-card">
      <div class="image-item" v-for="item in type === 1 ? headers : siderbars">
        <div
          :class="['image-select-box', { active: item.name === curImg }]"
          @click="toSelectImg(item)"
        >
          <el-icon v-if="item.name === curImg"><Check /></el-icon>
        </div>
        <li class="el-upload-list__item is-success cursor-pointer">
          <img :src="item.url" alt="" />
          <span class="el-upload-list__item-actions">
            <span
              class="el-upload-list__item-preview"
              @click="handlePictureCardPreview(item)"
            >
              <el-icon><ZoomIn /></el-icon>
            </span>
          </span>
        </li>
      </div>
    </ul>
    <el-dialog v-model="dialogVisible" :title="t('theme_preview_image')">
      <img
        w-full
        :src="dialogImageUrl"
        alt="Preview Image"
        style="max-width: 100%; max-height: 100%"
      />
    </el-dialog>
  </div>
</template>
