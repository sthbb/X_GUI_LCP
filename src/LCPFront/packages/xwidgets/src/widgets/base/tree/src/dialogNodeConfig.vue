<script setup>
import { defineProps, toRef, ref, defineEmits, onMounted } from "vue";
import { XSchemaNode, Hooks } from "@lcp/xrenderer";

const { ScopedData } = Hooks;

const props = defineProps({
  dialogVisible: {
    type: Boolean,
    default: false,
  },
  dialogType: Number,
  title: String,
  actionCtrls: Array,
  defaultVal: {},
});

const refTitle = toRef(props, "title");

const refVisual = toRef(props, "dialogVisible");

const refActionCtrls = toRef(props, "actionCtrls");

//数据域链提供者
const propData = ScopedData.getPropData(props);
//特殊容器
const { ownScope: scopedData } = ScopedData.createOwnScope(propData);

scopedData.value = { ...scopedData.value, ...props.defaultVal };
console.log("scopedData.value", props.defaultVal, scopedData.value);

const onSubmit = () => {
  console.log("ScopedData", scopedData.value);
  //将表单中的节点信息传给树形控件
  emit("onSubmit", scopedData.value);
};

const emit = defineEmits(["onSubmit"]);
</script>

<template>
  <div>
    <el-dialog :title="refTitle" v-model="refVisual">
      <el-form ref="refForm">
        <XSchemaNode :config="refActionCtrls" />
        <el-form-item>
          <el-button type="primary" @click="onSubmit(from)">确认</el-button>
          <el-button>取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>
