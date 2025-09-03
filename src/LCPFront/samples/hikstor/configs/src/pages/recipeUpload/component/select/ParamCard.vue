<template>
    <el-card class="box-card" :body-style="{ padding: '2px' }">
<!--      <div slot="header" class="para-card-header clearfix">-->

      <div slot="header" class="para-card-header clearfix">
            <span class="header-span">{{info.PARA_NAME + '    [Group:' + info.PARA_GROUP + ']'}}</span>
<!--            <el-button style="float: right; padding: 3px 0" type="text">修改</el-button>-->
        </div>
        <div class="para-card-body">
            <vxe-form class="param-card-frm"
                      :data="info"
                      title-align="left"
                      title-width="108">
                <vxe-form-item class="vxe-frm-item" :title="'当前值'" field="CURR_VAL">
                    <template v-slot>
                        <vxe-input class="normalInput" v-model="info.CURR_VAL" :placeholder="'备注信息'"></vxe-input>
                        <vxe-button class="unitOrTillInput" type="button" status="normal" disabled>{{info.PARA_UNITS}}</vxe-button>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="'范围值'" field="PARA_RANGE" v-if="info.PARA_MODE === 'Range'">
                    <template v-slot>
                        <vxe-input class="lowerInput" v-model="info.LOWER_LIMIT" :placeholder="'备注信息'" ></vxe-input>
                        <vxe-button class="unitOrTillInput" type="button" status="normal" icon="el-icon-minus" disabled></vxe-button>
                        <vxe-input class="upperInput" v-model="info.UPPER_LIMIT" :placeholder="'备注信息'"></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="'目标值'" field="TARGET" v-if="!(info.PARA_MODE === 'Range')">
                    <template v-slot>
                        <vxe-input class="normalInput" v-model="info.TARGET" :placeholder="'备注信息'"></vxe-input>
                        <vxe-button class="unitOrTillInput" type="button" status="normal" disabled>{{info.PARA_UNITS}}</vxe-button>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="'卡控模式'" field="PARA_MODE">
                    <vxe-select v-model="info.PARA_MODE" placement="top">
                        <vxe-option v-for="paramModel in ParamModelList" :key="paramModel.value" :value="paramModel.value" :label="paramModel.label"></vxe-option>
                    </vxe-select>
                </vxe-form-item>
            </vxe-form>
        </div>
    </el-card>
</template>

<script>
    export default {
        name: "ParamCard",
        // props:['itemList'],
        props:{
            info: {
                type: Object,
                default:()=>{
                    return{
                        PARA_NAME: '默认参数名',
                        // PARA_NAME: 'DefaultName',
                        CURR_VAL: 19,
                        PARA_MODE: 'Range',
                        LOWER_LIMIT: 17,
                        UPPER_LIMIT: 23,
                        UNIT_PROPORTION:'',
                        PARA_UNITS:'um',
                        TARGET:20,
                        IS_RESULT:'',
                        PARA_ID:'',
                        MODEL_ID:'',
                        RECIPE_ID:''
                    }
                }


            },
            spec: {
                type: Object,
                default:()=>{
                    return {
                        PARA_NAME: 'DefaultName',
                        CURR_VAL: 19,
                        PARA_MODE: 'Range',
                        LOWER_LIMIT: 17,
                        UPPER_LIMIT: 23,
                        UNIT_PROPORTION:'',
                        PARA_UNITS:'%',
                        TARGET:20,
                        IS_RESULT:'',
                        PARA_ID:'',
                        MODEL_ID:'',
                        RECIPE_ID:''
                    }
                }


            },
        },
        data(){
            return {
                ParamModelList:[
                    { value:'Exact', label:'Exact' },
                    { value:'Range', label:'Range' },
                    { value:'None', label:'None' }
                ],
                isRange: true,
                infoCopy:{}
            }
        },
        computed:{
            // ParamFormDataComputed: function () {
            //
            //     let ParamFormDataCopy = {
            //     }
            //     Object.assign(ParamFormDataCopy, this.info)
            //
            //     let currVal = 0
            //     let unitProportion = 1
            //     let currValDisp = 0
            //
            //     unitProportion = parseFloat(ParamFormDataCopy.UNIT_PROPORTION)
            //
            //     if(this.isNumber(ParamFormDataCopy.CURR_VAL))
            //     {
            //         currVal = parseFloat(ParamFormDataCopy.CURR_VAL)
            //         currValDisp = (currVal / unitProportion).toFixed(3) //+ ParamFormDataCopy.PARA_UNITS
            //     }
            //     else
            //     {
            //         currValDisp = ParamFormDataCopy.CURR_VAL //+ ParamFormDataCopy.PARA_UNITS
            //     }
            //     ParamFormDataCopy.CURR_VAL = currValDisp
            //
            //     if(ParamFormDataCopy.PARA_MODE==='Exact'){
            //         if(this.isNumber(ParamFormDataCopy.CURR_VAL))
            //         {
            //             ParamFormDataCopy.TARGET = (currVal / unitProportion).toFixed(3)
            //             this.info.TARGET = currVal / unitProportion
            //             this.spec.TARGET = currVal / unitProportion
            //         }
            //         else
            //         {
            //             this.info.TARGET = ParamFormDataCopy.CURR_VAL
            //             this.spec.TARGET = ParamFormDataCopy.CURR_VAL
            //         }
            //     }
            //     else if(ParamFormDataCopy.PARA_MODE==='Range') {
            //         let lowerLimit = 0
            //         let upperLimit = 0
            //         lowerLimit = parseFloat(ParamFormDataCopy.LOWER_LIMIT.replace("%" , ""))
            //         upperLimit = parseFloat(ParamFormDataCopy.UPPER_LIMIT.replace("%" , ""))
            //
            //         if(lowerLimit === NaN && upperLimit === NaN)
            //         {
            //
            //         }
            //         else
            //         {
            //
            //         }
            //         /*
            //         if (lowerLimit==0&& upperLimit==0)
            //         {
            //             this.lb_CURR_VAL.Appearance.ForeColor = Color.Red;
            //             this.txtSpecValue.Text = "基准数据不不准确";
            //             info.IS_RESULT = "N";
            //             info.IS_RESULT = "N";
            //         }
            //         else
            //         {
            //             if ((info.PARA_ID == "VDT_ORG_THICK[2]-0" || info.PARA_ID == "PPD_Z_ORG_THICK[8]-0" )&& info.MODEL_ID == "DFD8761")
            //             {
            //                 if (info.RECIPE_ID.Contains("OS"))
            //                 {
            //                     this.txtSpecValue.Text = 860 + "-" + 1080;
            //                     info.UPPER_LIMIT = 1080+"";
            //                     info.LOWER_LIMIT = 860+"";
            //                     spec.LOWER_LIMIT = 1080+"";
            //                     spec.UPPER_LIMIT = 1080+"";
            //                 }
            //                 else
            //                 {
            //                     this.txtSpecValue.Text = 860 + "-" + 1060;
            //                     info.LOWER_LIMIT = 860 + "";
            //                     spec.LOWER_LIMIT = 860 + "";
            //                     info.UPPER_LIMIT = 1060 + "";
            //                     spec.UPPER_LIMIT = 1060 + "";
            //                 }
            //             }
            //             else
            //             {
            //                 if (LOWER_LIMIT.Contains("%"))
            //                 {
            //                     lowerLimit = currVal / unitProrotion - Math.Abs(currVal / unitProrotion) * lowerLimit;
            //                 }
            //                 else
            //                 {
            //                     lowerLimit = currVal / unitProrotion - lowerLimit;
            //                 }
            //                 if (UPPER_LIMIT.Contains("%"))
            //                 {
            //                     upperLimit = currVal / unitProrotion + Math.Abs(currVal / unitProrotion) * upperLimit;
            //                 }
            //                 else
            //                 {
            //                     upperLimit = currVal/unitProrotion + upperLimit;
            //                 }
            //                 int lenght = -1;
            //                 if (info.MODEL_ID == Common.Models.DFD6361)
            //                 {
            //                     lenght = 4;
            //                 }else
            //                 if (info.MODEL_ID == Common.Models.DGP8761)
            //                 {
            //                     lenght = 3;
            //                 }else
            //                 if (info.MODEL_ID == Common.Models.DFL7161)
            //                 {
            //                     lenght = 5;
            //                 }
            //                 if (lenght!=-1)
            //                 {
            //                     info.LOWER_LIMIT =Math.Round(lowerLimit, lenght)  + "";
            //                     spec.LOWER_LIMIT = Math.Round(lowerLimit, lenght)  + "";
            //                     info.UPPER_LIMIT = Math.Round(upperLimit, lenght) + "";
            //                     spec.UPPER_LIMIT = Math.Round(upperLimit, lenght) + "";
            //                     this.txtSpecValue.Text = Math.Round(lowerLimit, lenght) + "-" + Math.Round(upperLimit, lenght);
            //                 }
            //                 else
            //                 {
            //                     info.LOWER_LIMIT = lowerLimit + "";
            //                     spec.LOWER_LIMIT = lowerLimit + "";
            //                     info.UPPER_LIMIT = upperLimit + "";
            //                     spec.UPPER_LIMIT = upperLimit + "";
            //                     this.txtSpecValue.Text = lowerLimit + "-" + upperLimit;
            //                 }
            //             }
            //         }
            //         */
            //     }
            //     else {
            //         ParamFormDataCopy.TARGET = '不做限制'
            //     }
            //
            //     ParamFormDataCopy.UPPER_LIMIT += 1
            //
            //     return ParamFormDataCopy
            // }
        },
        methods: {
            isNumber(any) {
                if (parseFloat(any).toString() == "NaN") {
                    return false;
                } else {
                    return true;
                }
            }
        },
        mounted() {
            Object.assign(this.infoCopy, this.info)
        }
    }
</script>

<style type="scss" scoped>
    .text {
        font-size: 14px;
    }
    .header-span{
      color: #ffffff;
    }

    .item {
        margin-bottom: 18px;
    }

    .clearfix:before,
    .clearfix:after {
        display: table;
        content: "";
    }
    .clearfix:after {
        clear: both
    }

    .box-card {
        width: 320px;
        height: 200px;
        /*float: left;*/
        /*margin-top: 10px;*/
        /*margin-left: 10px;*/
      background-color: #1f2d3d;
      border-color: #1f2d3d;
    }

    .lowerInput,
    .upperInput {
        width: 68px;
    }
    .normalInput {
      width: 138px;
    }

    .unitOrTillInput {
      margin-left: 0px!important;
      background:  #1f2d3d;
      border-color: #3a4b60;
    }
    .param-card-frm .vxe-frm-item {
        padding: .2em .3em .2em .2em!important;
      background-color: #1f2d3d;

    }

    .param-card-frm{
      background-color: #1f2d3d;
    }


    .box-card .para-card-header{
      margin-left: -17px!important;
      background-color: #1f2d3d;
    }

    .box-card .para-card-body{
      background-color: #1f2d3d;
      border-color: #1f2d3d;
    }

    /*标题栏线框颜色*/
    /deep/ .el-card__header{
      border-color: #1f2d3d;
    }
    /*下拉菜单的背景色*/
    /deep/ .vxe-select-option--wrapper,
      /*按钮的背景色*/
    /deep/ .vxe-button--content,
    /*输入框的背景色*/
    /deep/.vxe-input--inner{
      background-color: #1f2d3d;
      color: #ffffff;
      border-color: #3a4b60;
    }
    /deep/.vxe-form--item-title{
      color: #ffffff;
    }





</style>
