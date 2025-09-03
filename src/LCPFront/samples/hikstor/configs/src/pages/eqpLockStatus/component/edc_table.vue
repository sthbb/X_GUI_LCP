<template>
    <el-table
            ref="eltable"
            :data="data"
            :header-cell-style="{
                            'background-color': '#E9E4DA',
                            'color': '#000'}"
            size="mini"
            fit
            stripe
            height="200px"
            highlight-current-row
            border
            current-row-key = '0'
            @cell-click="$emit('cell-click',$event)"
            :row-class-name="tableRowClassName">
        <el-table-column align="center" v-for="(item,pos) in header" :prop="item.p"  :label="item.l" :min-width="item.w" :fixed ='item.fx' ><!--:render-header="(h,obj) =>renderSpecNameHeader(h,obj,item.l,item.p)"-->
<!--            <template slot-scope="scope">-->
<!--                <el-tooltip :content="scope.row[item.p]" placement="top" effect="light">-->
<!--                    <div style="white-space: nowrap;text-overflow: ellipsis;overflow:hidden;"-->
<!--                    >{{scope.row[item.p]}}</div>-->
<!--                </el-tooltip>-->
<!--            </template>-->
        </el-table-column>
    </el-table>
</template>
<script>
    import SelectHeader from "./SelectHeader.vue";

    export default {
        props: {
            //  表格数据和表格部分属性的对象
            data: {
                type:Array
            },
            header:{
                type:Array
            },
        },
        methods: {
            //设置颜色
            tableRowClassName({row, rowIndex}) {
                if ( rowIndex%2=== 1)  //=>这里可以改成 rowIndex%2=== 1，后面直接else即可达到隔行变色效果。
                {
                    return 'warning-row';
                }else{
                    return 'success-row';
                }
            },
            //设置默认选中
            setCurrentRow(row){
                let _this = this;
                setTimeout(function() {
                    _this.$refs.eltable.setCurrentRow(_this.data[row] );
                }, 100);
            },
            //渲染**的tableheader
            renderSpecNameHeader(createElement, { column, $index },prop,label) {
                let self = this;

                //该列的绑定数据
                console.log(column);
                //列号
                console.log($index);

                return createElement(
                    "div",
                    {
                        style: "display:flex;"
                    },
                    [
                        createElement("div", {
                            domProps: {
                                innerHTML: column.label
                            }
                        }),
                        createElement(SelectHeader, {
                            style: "cursor: pointer;",
                            // 组件 prop
                            props: {
                                type: 'DGP8761',
                                options: self.Options, //下拉框选项
                                defaultValue: '11', //默认值
                                defaultProps: {
                                    value: 'DGP8761',
                                    label: 'DGP8761'
                                }
                            },
                            // 事件监听器在 `on` 属性内，
                            // 但不再支持如 `v-on:keyup.enter` 这样的修饰器。
                            // 需要在处理函数中手动检查 keyCode。
                            on: {
                                selectChange: self.selectChange
                                // click: this.clickHandler
                            },
                            // 仅用于组件，用于监听原生事件，而不是组件内部使用
                            // `vm.$emit` 触发的事件。
                            nativeOn: {
                                // click: this.nativeClickHandler
                            }
                        })
                    ]
                );
            },
            //选择框回调
            selectChange(){
                //写点啥吧

            }
        }
    }
</script>

<style scoped>
    .warning-row {
        /*background: oldlace;//这里可以修改颜色*/
        background: #F9F9F9!important;
    }

     .success-row {
    }
    .el-table--border:after,
    .el-table--group:after,
    .el-table:before {
        background-color: #B3C0D1;
    }

    .el-table--border,
    .el-table--group {
        border-color: #B3C0D1;
    }

    .el-table td,
    .el-table th.is-leaf {
        border-bottom: 1px solid #B3C0D1;
    }

    .el-table--border th,
    .el-table--border th.gutter:last-of-type {
        border-bottom: 1px solid #B3C0D1;
    }

    .el-table--border td,
    .el-table--border th {
        border-right: 1px solid #B3C0D1;
    }
</style>
