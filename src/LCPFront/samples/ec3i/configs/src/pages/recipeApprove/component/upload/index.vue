<template>
  <div>
    <img v-if="imgUrl" :src="imgUrl" class="avatar" />
    <el-upload
      v-else
      class="avatar-uploader"
      action=""
      :auto-upload="false"
      :show-file-list="false"
      :on-change="fileChange"
      accept="image/png"
    >
      <i class="el-icon-plus avatar-uploader-icon"></i>
    </el-upload>
  </div>
</template>

<script>
export default {
  props: {
    imgUrl: {
      type: String,
    },
  },
  data() {
    return {
      upImgUrl: undefined,
      upFile: undefined,
    };
  },
  methods: {
    fileChange(file) {
      var img = file.name.substring(file.name.lastIndexOf(".") + 1);
      const suffix = img === "png";
      if (!suffix) {
        this.$XModal.message({
          message: this.$t("tb_pic_png_only"),
          status: "warning",
        });
        return false;
      }
      this.upImgUrl = URL.createObjectURL(file.raw);
      this.upFile = file.raw;
      this.$emit("fileChange", this.upImgUrl, this.upFile);
    },
  },
};
</script>

<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}
.avatar {
  width: 178px;
  height: 178px;
  display: block;
}
</style>