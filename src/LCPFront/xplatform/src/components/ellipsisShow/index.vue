<template>
    <el-tooltip effect="dark" :disabled="isShowTooltip" :content="content" placement="top">
        <div :style="styleInfo" :ref="setItemRef" @mouseover="onMouseOver(refName)">
            {{content}}
        </div>
    </el-tooltip>
</template>
<script setup>
import { ref} from 'vue'
import { provideNames } from '../../common';
/**
 * 属性定义区域
 */
const props=defineProps({
    //显示的内容
    content:{
        type:String,
        default:'',
    },
    //ref名称
    refName:{
        type:String,
        default:''
    },
    //缩略宽度
    widthStr:{
        type:String,
        default:'218px'
    }
})
const refObj=ref({});
const setItemRef=(el)=>{
    if(el)
    {
        refObj.value[props.refName]=el;
    }
}
const isShowTooltip = ref(true);
const onMouseOver = str => {
  let scrollWidth = refObj.value[str].scrollWidth;
  let clientWidth = refObj.value[str].clientWidth;
  // 判断是否开启tooltip功能
  if (scrollWidth > clientWidth) {
    isShowTooltip.value = false;
  } else {
    isShowTooltip.value = true;
  }
}

const styleInfo={
    width:props.widthStr,
    paddingLeft:'2px',
    overflow:'hidden',
    textOverflow:'ellipsis',
    whiteSpace:'nowrap'
}
</script>
<style scoped>
/* .linkInfo{
    width:218px;
    padding-left:2px;
    overflow:hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
} */
</style>