<template>
    <darkCollapse>
        <el-collapse v-model="activeNames">
            <el-collapse-item :title="$t('query_string_params')" name="queryString">
                <el-row v-for="(value, key) in payLoadData.QueryString">
                    <el-col :span="labelSpan">
                        {{ key }}
                    </el-col>
                    <el-col :span="contentSpan">
                        {{ value }}
                    </el-col>
                </el-row>
            </el-collapse-item>
            <el-collapse-item :title="$t('request_payload')" name="request_payload">
                <darkJsonViewer v-if="payLoadData.IsJson" :jsonData="JSON.parse(payLoadData.RequestPayload)"></darkJsonViewer>
                <div v-else>{{ payLoadData.RequestPayload }}</div>
            </el-collapse-item>
        </el-collapse>
    </darkCollapse>
</template>
<script setup>
import { ref } from 'vue'
import darkCollapse from '@/components/darkCollapse'
import darkJsonViewer from '@/components/darkJsonViewer'
const labelSpan = 6;
const contentSpan = 18
/**
 * 定义变量区域
 */
//设置激活名称为所以，默认全部展开
const activeNames = ref(["queryString", "request_payload"]);
//载荷数据
const payLoadData = ref({});
/**
 * 方法定义区域
 */
 const setData=(data)=>{
    payLoadData.value=data;
}

/**
 * 暴露方法
 */
defineExpose({
    setData
})
</script>
<style scoped type="scss"></style>