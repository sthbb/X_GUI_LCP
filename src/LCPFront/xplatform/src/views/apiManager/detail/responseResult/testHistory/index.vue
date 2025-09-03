<template>
    <div class="historyContainer">
        <div class="historyLink" ref="parentDivRef">
            <div class="linkName">{{t('link_name')}}</div>
            <ul ref="ulRef">
                <li v-for="(item,index) in historyLinks" :class="liClassName(item,index)" @click="setActive(item)">
                    <div class="radiusRect"></div>
                    <elipsisShow :content="item.Name" :refName="'linkInfoRef'+index"></elipsisShow>
                    <div>{{ item.StatusCode }}</div>
                </li>
            </ul>
        </div>
        <div style="flex:3;height: inherit;">
            <historyResult ref="historyResultRef"></historyResult>
        </div>
    </div>
</template>
<script setup>
import { provideNames,  resCode } from '@/common'
import {ref, computed,inject, nextTick} from 'vue'
import historyResult from './historyResult'
import elipsisShow from '@/components/ellipsisShow'
import { useI18n } from 'vue-i18n';
//获取翻译方法
const { t } = useI18n();

//导入api对象
const api = inject(provideNames.apiName);

/**
 * 变量定义区域
 */
//获取ref对象
const parentDivRef=ref();
const ulRef=ref();
//测试历史数据
const historyLinks=ref([]);
//历史结果
const historyResultRef=ref();

/**
 * 计算属性
 */
//获取li对应的样式
const liClassName=computed(()=>(item,index)=>{
    if(item.Active)
    {
        return 'active';
    }
    if(index%2==0)
    {
        return 'even_li'
    }
    return 'odd_li'
})
 


/**
 * 定义方法区域
 */
//设置ul高度
const setUlHeight=(height)=>{
    //名称高度
    const nameHeight=24;
    const finalHeight=height-nameHeight;
    ulRef.value.style.height=finalHeight+'px';
    historyResultRef.value.setResDetailRefHeight(finalHeight-1);
}
//获取测试历史方法
const getTestHistory=(instanceId)=>{
    if(!instanceId)
    {
        return;
    }
    api.apiManager.getTestHistory({
        instanceId
    }).then(res => {
        const resData = res.data;
        //后台返回异常
        if (resData.Code != resCode.normal) {
            ElMessage.error(resData.Msg);
            return;
        }
        historyLinks.value = resData.Data;
        //数据绑定完自动选择第一个
        nextTick(()=>{
            if(historyLinks.value.length>0)
            {
                setActive(historyLinks.value[0]);
            }
        })
    });
}
//设置激活样式
const setActive=(item)=>{
    historyLinks.value.forEach(i=>{
        i.Active=false;
    })
    item.Active=true;

    //设置标头/载荷/预览/响应数据
    historyResultRef.value.changeTestData(item);
}
//清空测试历史
const clearHistData=()=>{
    historyLinks.value=[];
    historyResultRef.value.changeTestData(undefined);
}

/**
 * 暴露对象
 */

 defineExpose({
    setUlHeight,
    getTestHistory,
    clearHistData
 })

</script>
<style scoped>
.historyContainer{
    display:flex;
    background-color: #1c1e20;
    color:#b8babd;
}
.historyLink{
    width:220px;
    border-right: 1px solid #383a3c;
    background-color: #1d1e21;
}
.linkName{
    border-bottom: 1px solid #383a3c;
    height: 24px;
    line-height: 24px;
    padding-left:5px;
    background-color: #252528;
}
.radiusRect{
    border:1px solid #757b80;
    width:10px;
    height: 12px;
    border-radius: 2px;
}
 ul{
    display: flex;
    flex-direction: column;
    flex-wrap: nowrap;
    overflow: auto;
 }
 li{
    line-height: 24px;
    font-size: 14px;
    padding-left:5px;
    list-style: none;
    cursor: pointer;
    box-sizing: border-box;
    display:flex;
    align-items: center;
 }
 
 .odd_li{
    background-color: #252525;
 }

 .even_li{
    background-color: #212121;
 }
 li:hover{
    background-color: #3c3c3c;
 }
 .active{
    background-color: #3c3c3c;
 }
</style>