<template>
    <el-form-item :label="props.propInfo.propLabel" label-width="120px">
        <el-icon style="cursor: pointer;" @click="showDialog">
            <Setting />
        </el-icon>
    </el-form-item>
    <vxe-modal v-model="dialogVisible" :title="props.propInfo.propLabel" width="40%" :before-hide-method="handleClose">
        <XApiForm ref="apiFromRef" v-model="apiBindForm" @saveSuccess="saveSuccess"></XApiForm>
    </vxe-modal>
</template>
<script setup>
import { ref, onMounted, watch } from 'vue';
import { XApiForm } from './apiform/index';
/**
 * 定义变量区域
 */


//定义属性
const props = defineProps({
    propInfo: {

    },
    modelValue: {
        type: Object,
    },
})

const dialogVisible = ref(false);

//表单对象
const apiBindForm = ref({});

//表单ref对象
const apiFromRef = ref();

//model事件名称
const eventName = 'update:modelValue';

//定义事件
const emits = defineEmits([eventName, "deleteProp"]);


/**
 * 定义方法区域
 */

//显示弹框
const showDialog = () => {
    dialogVisible.value = true;
}




//关闭他弹框之前
const handleClose = () => {
    apiFromRef.value.cancel();
}

//保存成功触发双向绑定
const saveSuccess=()=>{
    emits(eventName,apiBindForm.value);
    dialogVisible.value = false;
}

const initData=(data)=>{
    apiBindForm.value = { ...data };
}

/**
 * 生命周期定义区域
 */
onMounted(() => {
    initData(props.modelValue);
})



/**
 * 监视定义区域
 */
watch(() => props.modelValue, (newValue, oldValue) => {
    initData(newValue);
}, {
    deep: true,
})






</script>
<style scoped></style>