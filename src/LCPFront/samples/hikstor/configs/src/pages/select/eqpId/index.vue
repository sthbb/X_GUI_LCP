<template>
  <el-select
    :value="eqpId"
    :placeholder="placeholder"
    :clearable="clearable"
    :style="styleStr"
    @change="change"
    @clear="clear"
    class="select"
    :disabled="disabled"
    :filterable="filterable"
  >
    <el-option v-for="(item, index) in eqpIdList"
    :key="index"
    :value="item.value"
    :label="item.label"></el-option>
  </el-select>
</template>

<script>
  import {GetAllEqpInfo} from "../../api";
  import { request, Auth } from "@lcp/xrenderer/utils/index.js";
export default {
    model:{
        prop:'eqpId',
        event:'change',
    },
    props:{
        placeholder:{
            type:String
        },
        clearable:{
            type:Boolean,
            default:false,
        },
        styleStr:{
            type:String
        },
        eqpId:{
            type:String
        },
        disabled:{
            type:Boolean,
            default:false,
        },
        filterable:{
            type:Boolean,
            default:false,
        }
    },
    data(){
        return{
            eqpIdList:[],
        }
    },
    methods:{
        //初始化设备编号
        initComboEqpId(eqpType,eqpModel){
            if(eqpModel){
                let reqData={
                    eqpType:eqpType,
                    eqpModel:eqpModel
                }
                request({
                    method: "get",
                    url: GetAllEqpInfo,
                    reqData
                }).then((res) => {
                    this.eqpIdList = res.data.records.map(m =>{
                        return {
                            id: m.EQP_ID,
                            value: m.EQP_ID,
                            label: m.EQP_ID,
                        }
                    })
                });
            }else{
                this.eqpIdList = []
            }
        },
        //改变事件
        change(event){
            this.$emit('change',event.value);
        },
        //清空事件
        clear(event){
            this.$emit('clear',event);
        }
    }
}
</script>
<style scoped>
.select{
    background: var(--el-bg-color);
    color: var(--el-text-color-regular);
}
</style>