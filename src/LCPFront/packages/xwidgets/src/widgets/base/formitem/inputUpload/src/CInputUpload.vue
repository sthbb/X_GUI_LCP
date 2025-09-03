<script setup>
import { defineProps, toRef, ref, watch, computed } from "vue";
import { ElMessage } from "element-plus";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

//属性定义
const props = defineProps(Definition.propsDefinition);

//注册组件
const {
  dndKey,
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const imgUrl = ref(null);
let fileName = ref(null)
function fileChange(file) {
  var img = file.name.substring(file.name.lastIndexOf(".") + 1);
  const suffix = props.accept.includes(img); //格式验证
  if (!suffix) {
    ElMessage.warning("只能上传" + props.accept + "类型的图片");
    return false;
  }
  fileName.value = file.name;
  imgUrl.value = URL.createObjectURL(file.raw);
  scopedData[props.name] = file.raw;
}
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    v-show="refVisible"
    :class="['dnd-widget','dnd-common',refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :labelWidth="props.labelWidth"
  >
    <div class="w-100">
      <img v-if="imgUrl" :src="imgUrl" class="avatar" />
      <el-upload
        v-else
        class="avatar-uploader"
        v-model="scopedData[props.name]"
        action=""
        :auto-upload="false"
        :on-change="fileChange"
        :accept="props.accept"
        :disabled="disabled"
      >
        <el-icon class="avatar-uploader-icon"><Plus /></el-icon>
      </el-upload>
      <div class="flex-box" v-if="props.showFileList && fileName">
        <el-icon class="m-r-6"><Document /></el-icon>
        <div class="one-line">{{fileName}}</div>
      </div>
    </div>
  </el-form-item>
</template>
