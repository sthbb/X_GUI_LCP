<template>
    <darkCollapse>
        <el-collapse v-model="activeNames">
            <el-collapse-item :title="$t('general')" name="general">
                <el-row v-for="(value, key) in headersData.General">
                    <el-col :span="labelSpan">
                        {{ key }}
                    </el-col>
                    <el-col :span="contentSpan" style="width: 0;">
                        {{ value }}
                    </el-col>
                </el-row>
            </el-collapse-item>
            <el-collapse-item :title="$t('response_headers')" name="response_headers">
                <el-row v-for="(value, key) in headersData.ResponseHeaders">
                    <el-col :span="labelSpan">
                        {{ key }}
                    </el-col>
                    <el-col :span="contentSpan" style="width: 0;">
                        {{ value }}
                    </el-col>
                </el-row>
            </el-collapse-item>
            <el-collapse-item :title="$t('request_headers')" name="request_headers">
                <el-row v-for="(value, key) in headersData.RequestHeaders">
                    <el-col :span="labelSpan">
                        {{ key }}
                    </el-col>
                    <el-col :span="contentSpan" style="width: 0;">
                        {{ value }}
                    </el-col>
                </el-row>
            </el-collapse-item>
        </el-collapse>
    </darkCollapse>
</template>
<script setup>
import { ref } from 'vue'
import { useI18n } from 'vue-i18n';
import darkCollapse from '@/components/darkCollapse'
const { t } = useI18n();
/**
 * 定义变量区域
 */
//设置激活名称为所以，默认全部展开
const activeNames = ref(["general", "response_headers", "request_headers"]);

const headersData = ref({})
const labelSpan = 6;
const contentSpan = 18
/**
 * 方法定义区域
 */
const setData=(data)=>{
    headersData.value=data;
}

/**
 * 暴露方法
 */
defineExpose({
    setData
})
</script>
<style scoped type="scss"></style>