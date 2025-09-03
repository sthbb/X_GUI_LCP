<template>
  <el-select
    :value="facID"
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
        v-for="(item, index) in facIDList"
        :facId="item"
        :key="index"
        :value="item"
        :label="item"
    ></el-option>
  </el-select>
</template>

<script>
import { request,Auth } from "@lcp/xrenderer/utils/index.js";
import { GetFactory } from "../../api";
export default {
    model:{
        prop:'facID',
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
        facID:{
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
          facIDList:[],
        }
    },
    created(){
        this.initComboFacId();
    },
    methods:{
        //工厂数据
      initComboFacId() {
        request({
        method: "get",
        url:GetFactory,
      }).then((res) => {
            this.facIDList = res.data.list;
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