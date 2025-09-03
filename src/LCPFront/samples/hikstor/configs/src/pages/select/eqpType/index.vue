<template>
  <el-select
    :value="eqpType"
    :placeholder="placeholder"
    :clearable="clearable"
    :style="styleStr"
    @change="change"
    @clear="clear"
    class="select"
    :disabled="disabled"
    :filterable="filterable"
    :transfer="transfer"
>
    <el-option
    v-for="(item, index) in eqpTypeList"
    :key="index"
    :value="item.value"
    :label="item.label"
    ></el-option>
  </el-select>
</template>

<script>
  import {GetAllEqpType} from "../../api";
  import { request, Auth } from "@lcp/xrenderer/utils/index.js";
export default {
    model:{
        prop:'eqpType',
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
        eqpType:{
            type:String,
        },
        disabled:{
            type:Boolean,
            default:false
        },
        filterable:{
            type:Boolean,
            default:false,
        },
        transfer: {
            type: Boolean,
            default: false
        }
    },
    data(){
        return{
            eqpTypeList:[],
        }
    },
    created(){
        this.initComboEqpType();
    },
    methods:{
        //初始化设备工站
        initComboEqpType() {
            request({
            method: "get",
            url: GetAllEqpType,
          }).then((res) => {
                this.eqpTypeList = res.data.map(m=>{
                    return {
                        id: m.ENUM_VAL,
                        value: m.ENUM_VAL,
                        label: m.ENUM_VAL,
                    }
                });
            });
        },
        //改变事件
        change(event){
            this.$emit('change',event.value);
        },
        //清空事件
        clear(event){
            this.$emit('clear',event)
        }
    }
}
</script>

<style>
.select{
    background: var(--el-bg-color);
    color: var(--el-text-color-regular);
}
</style>