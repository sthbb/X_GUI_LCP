<template>
    <div style="display: flex;border-bottom:  1px solid #383a3c;">
        <div>
            <ul>
                <li v-for="(item, index) in items" @click="setActive(item, index)" :key="index"
                    :class="{ active: item.active }">{{
                        item.text }}</li>
            </ul>
        </div>
    </div>
    <div ref="resDetailRef" style="display: flex;flex-direction: column; font-size: 14px;overflow: auto;">
        <div v-show="contentIndex === 0">
            <headers ref="headersRef"></headers>
        </div>
        <div v-show="contentIndex === 1">
            <payload ref="payloadRef"></payload>
        </div>
        <div v-show="contentIndex === 2">
            <previewAndReponse :responseData="responseData"></previewAndReponse>
        </div>
        <div v-show="contentIndex === 3">
            <previewAndReponse :responseData="responseData" :showArrayIndex="false" :previewMode="true"></previewAndReponse>
        </div>
    </div>
</template>
<script setup>
import { inject, reactive, ref } from 'vue';
import { useI18n } from 'vue-i18n';
import headers from './components/headers'
import payload from './components/payload'
import previewAndReponse from './components/previewAndReponse.vue';
import {isJson} from '@/common'
import { provideNames } from '../../../../../../common';
//获取翻译方法
const { t } = useI18n();

/**
 * 定义变量区域
 */
//结果项
const items = reactive([{
    text: t('headers'),
    active: true,
},
{
    text: t('payload'),
    active: false,
},
{
    text: t('preview'),
    active: false,
},
{
    text: t('reponse'),
    active: false,
}])
//内容坐标
const contentIndex = ref(0);
//响应详情
const resDetailRef = ref();
//标头ref
const headersRef = ref();
//载荷ref
const payloadRef = ref();

//响应数据
const responseData = ref({});

//接口编号
const testResData=ref('');


/**
 * 定义方法区域
 */

//设置激活样式
const setActive = (item, index) => {
    items.forEach(i => {
        i.active = false;
    })
    item.active = true;
    contentIndex.value = index;
}
//设置响应详情高度
const setResDetailRefHeight = (height) => {
    resDetailRef.value.style.height = height + 'px';
}

//更改测试数据
const changeTestData = (testData) => {
    if(!testData)
    {
        testResData.value=undefined;
        headersRef.value.setData({});
        payloadRef.value.setData({});
        responseData.value={};
        return;
    }
    testResData.value=testData;
    headersRef.value.setData({
        General: JSON.parse(testData.General),
        RequestHeaders: JSON.parse(testData.RequestHeaders),
        ResponseHeaders: JSON.parse(testData.ResponseHeaders)
    })
    payloadRef.value.setData({
        QueryString: testData.QueryParmeters?JSON.parse(testData.QueryParmeters):{},
        RequestPayload: testData.RequestPlayload,
        IsJson:isJson(testData.RequestPlayload)
    })
    
    if (isJson(testData.ResponseBody)) {
        responseData.value = {
            IsJson: true,
            Content: JSON.parse(testData.ResponseBody)
        }
    }
    else {
        responseData.value = {
            IsJson: false,
            Content: testData.ResponseBody
        }
    }
}

/**
 * 暴露对象
 */

defineExpose({
    setResDetailRefHeight,
    changeTestData,
})


</script>
<style scoped>
ul {
    display: flex;
    flex-wrap: nowrap;
}

li {
    line-height: 24px;
    font-size: 14px;
    padding: 0 10px;
    list-style: none;
    cursor: pointer;
    box-sizing: border-box;
}

li:hover {}

.syncBtn{
    line-height: 18px;
    font-size: 12px;
    box-sizing: border-box;
    padding: 0 8px;
    cursor: pointer;
    color: #fff;
    border-radius: 7px;
    background-color: #409eff;
    margin-right: 3px;
}

.active {
    color: #bbbcbd;
    background-color: #000000;
}
</style>