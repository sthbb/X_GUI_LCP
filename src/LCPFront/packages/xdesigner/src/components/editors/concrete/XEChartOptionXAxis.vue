<script setup>
import { defineProps, defineEmits, ref } from "vue";
import { ECHART_BIND_PLACEHOLDER, notify } from "./consts.js";
import { Delete } from "@element-plus/icons-vue";
import XCodeMirror from "../../XCodeMirror.vue";
import { cloneDeep } from "lodash-es";

//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});

//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);

//data
const refData = ref();
const dialogVisible = ref(false);

//outData->innerStr
const parseOut2Inner = (outData) => {
  if (outData === undefined) {
    return undefined;
  }
  return JSON.stringify(outData, null, 2);
};

//innerStr->outData
const parseInner2Out = (innerStr) => {
  if (innerStr === undefined) {
    return undefined;
  }
  try {
    return JSON.parse(innerStr);
  } catch (err) {
    return innerStr;
  }
};

//保存数据
const handleSaveData = () => {
  try {
    //这里可以做数据转换
    const _outData = refData.value ? parseInner2Out(refData.value) : []; //当数据内容为空的时候,将数据转成数组
    //update2schema
    const _schema = cloneDeep(props.modelValue);
    if (!_schema.xAxis) {
      _schema.xAxis = {};
    }
    _schema.xAxis.data = _outData;
    emits("update:modelValue", _schema);
    //将数据转换回
    dialogVisible.value = false;
  } catch (err) {
    notify("输入的JSON格式有误请检查");
  }
};

//打开后
const handleOpened = () => {
  //这里深拷贝z这样在调整过程中不会影响外部的属性设定
  //内部数据
  const _innerData = parseOut2Inner(props.modelValue?.xAxis?.data);
  //这里可以将数据做一个转换
  refData.value = _innerData;
};
//关闭后
const handleClosed = () => {
  refData.value = undefined;
};
</script>
<template>
  <div
    class="x-echart-option-bind"
    v-if="props?.modelValue?.series?.[0]?.type !== 'pie'"
  >
    <el-form-item :label="props.propInfo.propLabel">
      <el-button @click="dialogVisible = true"> 点击配置 </el-button>
      <!-- <el-col :span="20">
        <el-button @click="dialogVisible = true"> 点击配置 </el-button>
      </el-col>
      <el-col :span="2" style="text-align: left">
        <el-button :icon="Delete" @click="(v) => emits('deleteProp')" />
      </el-col> -->
    </el-form-item>
    <el-dialog
      v-model="dialogVisible"
      v-if="dialogVisible"
      title="图表配置"
      append-to-body
      destroy-on-close
      @opened="handleOpened"
      @closed="handleClosed"
      draggable
    >
      <template #default>
        <div class="center-container">
          <XCodeMirror
            :width="800"
            :height="400"
            v-model="refData"
            :placeholder="ECHART_BIND_PLACEHOLDER"
          />
        </div>
      </template>

      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleSaveData"> 确认 </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
<style scoped>
.center-container {
  display: flex;
  align-items: center;
  align-content: center;
  justify-content: center;
}
</style>
