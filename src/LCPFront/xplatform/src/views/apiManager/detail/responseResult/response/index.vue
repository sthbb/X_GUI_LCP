<template>
    <div style="color:#3f434c;height: 100%;">
        <div class="reponseDiv">
            <el-row class="responseHeader">
                <el-col :span="codeSpan">
                    Code
                </el-col>
                <el-col :span="descriptionSpan">
                    Description
                </el-col>
            </el-row>
            <el-row v-for="(item, index) in props.responseInfo" :key="index" style="padding-top: 5px;">
                <el-col :span="codeSpan">
                    {{ item.Code }}
                </el-col>
                <el-col :span="descriptionSpan">
                    {{ item.Description }}
                </el-col>
                <el-col>&nbsp;</el-col>
                <el-col :span="codeSpan" v-if="item.Contents"></el-col>
                <el-col :span="descriptionSpan" v-if="item.Contents.length>0">
                    <el-col style="font-size: 12px;padding-bottom: 5px;">Media type</el-col>
                    <el-col>
                        <el-select v-model="item.Contents[0].MediaType" class="m-2" placeholder="Select" size="small">
                            <el-option v-for="item in item.Contents" :key="item.MediaType" :label="item.MediaType"
                                :value="item.MediaType" />
                        </el-select>
                    </el-col>
                    <el-col>&nbsp;</el-col>
                    <el-col style="font-size: 12px;padding-bottom:5px;">ExampleValue</el-col>
                    <el-col>
                        <darkJsonViewer :jsonData="toJson(item.Contents[0].ExampleValue)" :previewMode="true"
                            :show-array-index="false"></darkJsonViewer>
                    </el-col>
                    <el-col>&nbsp;</el-col>
                </el-col>
            </el-row>
        </div>
    </div>
</template>
<script setup>
import { computed } from 'vue';
import darkJsonViewer from '@/components/darkJsonViewer'
/**
 * 属性定义区域
 */
//接口详情
const props = defineProps({
    responseInfo: {
        type: Array,
        default: () => []
    }
})

/**
 * 变量定义区域
 */
const codeSpan = 2;
const descriptionSpan = 22;

/**
 * 计算属性
 */
//将字符串转换为json
const toJson = computed(() =>(val)=> {
    if(val)
    {
        return JSON.parse(val);
    }
    return '';
})

</script>
<style scoped>
.reponseDiv {
    padding-top: 10px;
    padding-left: 10px;
    padding-right: 10px;
}

.responseHeader {
    padding-bottom: 5px;
    border-bottom: 1px solid #b4bbc5;
}
</style>