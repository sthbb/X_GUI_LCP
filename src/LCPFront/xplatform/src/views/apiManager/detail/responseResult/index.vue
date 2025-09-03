<template>
    <div style="display: flex;justify-content: space-between;border-bottom:  1px solid #dcdfe6;background-color: #ebf2fa;cursor: pointer;" @click="toggleExpand">
        <div  style="position: relative;;z-index: 1000;">
            <ul>
                <li v-for="(item,index) in items" @click.stop="setActive(item)" :key="index" :class="{active:item.active}">{{ item.text }}</li>
            </ul>
        </div>
        <div style="display: flex;align-items: center;margin-right: 10px;cursor:pointer;">
            <el-icon color="#979899" >
                <component :is="iconComponentName" style="width: 1em;height: 1em;"></component>
            </el-icon>
        </div>
    </div>
    <div ref="resContentRef" style="display: flex;flex-direction: column; font-size: 14px;overflow: auto;" v-show="isExpand">
        <transition name="el-collapse-transition">
            <div v-show="isShowResponses" style="height: 100%;overflow: auto;background-color: #d2e0ee;">
                <slot name="responses"></slot>
            </div>
        </transition>
            <transition name="el-collapse-transition">
            <div v-show="!isShowResponses">
                <slot name="testHistory"></slot>
            </div>
        </transition>
        </div>
</template>
<script setup>
import { computed, reactive,ref } from 'vue';
import { emitNames} from '@/common'
import { useI18n } from 'vue-i18n';
//获取翻译方法
const { t } = useI18n();
 
    /**
     * 定义变量区域
     */
    //结果项
    const items=reactive([{
        text:'Responses',
        active:false,
    },
    {
        text:t('test_history'),
        active:true,
    }])
    //折叠展开组件名称
    const isExpand=ref(false);
    //是否显示当前结果
    const isShowResponses=ref(false);

    const resContentRef=ref();


    /**
     * 计算属性
     */
    const iconComponentName=computed(()=>{
        return isExpand.value?"ArrowDownBold":"ArrowRightBold"
    });

    /**
     * 定义方法区域
     */

    //设置激活样式
    const setActive=(item)=>{
        
        items.forEach(i=>{
            i.active=false;
        })
        item.active=true;
        if(item.text==="Responses")
        {
            isShowResponses.value=true;
        }
        else
        {
            isShowResponses.value=false;
        }
        if(!isExpand.value)
        {
            toggleExpand();
        }
    }
    //展开收缩方法
    const toggleExpand=()=>{
        isExpand.value=!isExpand.value;
        //触发展开收缩事件
        emits(emitNames.expandOrCollapse,isExpand.value);
    }

    //设置响应结果内容高度
    const setResContentHeight=(height)=>{
        resContentRef.value.style.height=height+'px';
    }

    //设置测试历史默认显示
    const setTestHisShow=()=>{
        isShowResponses.value=false;
        items[0].active=false;
        items[1].active=true;
    }

    /**
    * 定义事件
    */
    //表单提交成功事件
    const emits = defineEmits([emitNames.expandOrCollapse]);

    /**
     *  定义暴露对象
     */
    defineExpose({
        setResContentHeight,
        isExpand,
        toggleExpand,
        setTestHisShow
    })
    
</script>
<style scoped>
 ul{
    display: flex;
    flex-wrap: nowrap;
 }
 li{
    line-height: 36px;
    font-size: 14px;
    padding:0 10px;
    list-style: none;
    cursor: pointer;
    box-sizing: border-box;
 }
 li:hover{
    /* background-color: #ecf5ff; */
 }
 .active{
    color: #409eff;
    border-bottom: 2px solid #409eff;
 }
 .el-collapse-transition-enter,
.el-collapse-transition-leave-to {
  height: 0;
  padding-top: 0;
  padding-bottom: 0;
  opacity: 0;
  overflow: hidden;
  transition: height 0.3s, padding-top 0.3s, padding-bottom 0.3s, opacity 0.3s;
}
</style>