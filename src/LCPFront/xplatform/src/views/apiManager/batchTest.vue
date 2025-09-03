<template>
    <el-container style="background-color: #292d3d;">
        <div style="display: flex;flex-direction: column;width: 100%;">
            <div>
                <ul>
                    <li>
                        <div style="display: flex;">
                            <div style="flex-basis: 180px;">{{ t('api_group') }}</div>
                            <div style="margin:0 3px;">|</div>
                            <div style="display: flex;flex:1;justify-content: space-between;">
                                <div style="flex-basis:600px;">{{ t('api_path') }}</div>
                                <div style="width: 60px;">{{ t('req_method') }}</div>
                                <div style="width: 50px;">{{ t('instance') }}</div>
                                <div style="width: 50px;">{{ t('success') }}</div>
                                <div style="width: 50px;">{{ t('fail') }}</div>
                            </div>
                        </div>
                    </li>
                </ul>
            </div>
            <div class="apiLi">
                <ul>

                    <li v-for="item in chooseApis" @click="gotoDetail(item.Id)">
                        <div style="display: flex;">
                            <div style="flex-basis: 180px;">
                                <elipsisShow widthStr="180px" :content="item.GroupName"></elipsisShow>
                            </div>
                            <div style="margin:0 3px;">|</div>
                            <div style="display: flex;flex:1;justify-content: space-between;">
                                <div style="flex-basis:600px;">
                                    <elipsisShow widthStr="600px" :content="item.Path"></elipsisShow>
                                </div>
                                <div style="width: 60px;text-align: center;">
                                    <el-tooltip effect="dark" :content="item.ReqMethod.toUpperCase()" placement="top">
                                        <el-button circle size="small"
                                            :type="reqMethodType(item.ReqMethod.toUpperCase())">{{
                                                item.ReqMethod.substr(0, 1) }} </el-button>
                                    </el-tooltip>
                                </div>
                                <div style="width: 50px;text-align: center;">{{ item.InstanceCount }}</div>
                                <div style="color:green;width: 50px;text-align: center;;">{{ item.SuccessCount }}</div>
                                <div style="color:red;width: 50px;text-align: center;;">{{ item.FailCount }}</div>
                            </div>
                        </div>

                    </li>
                </ul>
            </div>
        </div>
        <el-button v-show="isBeginTest" :type="'danger'" class="floating-button" circle :icon="VideoPause"
            @click="testOperate()"></el-button>
    </el-container>
</template>
<script setup>
import { ref, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus';
import { VideoPause } from '@element-plus/icons-vue'
import { useI18n } from 'vue-i18n';
import { emitNames, provideNames, reqMethod } from '@/common'
import elipsisShow from '@/components/ellipsisShow'

//获取翻译方法
const { t } = useI18n();

/**
 * 属性定义区域
 */
const props = defineProps({
    //选择的api
    chooseApis: Array,
    default: () => []
})


/**
 * 变量定义区域
 */
//是否开始测试
const isBeginTest = ref(false);


/**
 * 方法定义区域
 */
//测试操作
const testOperate = () => {
    if (isBeginTest.value) {
        //暂停确认提示
        ElMessageBox.confirm(
            t('pause_confirm'),
            t('warning'),
            {
                confirmButtonText: t('confirm'),
                cancelButtonText: t('cancel'),
                type: 'warning',
            }).then(() => {
                changeTestStatus();
            })
            .catch(() => { })
        return;
    }
    changeTestStatus();


}
//改变测试状态
const changeTestStatus = () => {
    isBeginTest.value = !isBeginTest.value;
    //触发改变开始测试状态
    emits(emitNames.testStatusChange, isBeginTest.value);
}

//跳转到详情
const gotoDetail = (apiId) => {
    emits(emitNames.gotoDetail, apiId);
}

/**
* 定义事件
*/
//测试状态更改事件
const emits = defineEmits([emitNames.testStatusChange, emitNames.gotoDetail]);

/**
 * 计算属性定义区域
 */
//获取请求类型对应的按钮type
const reqMethodType = computed(() => (item) => {
    if (item == reqMethod.get) {
        return 'success';
    }
    if (item == reqMethod.post) {
        return 'warning';
    }
    if (item == reqMethod.put) {
        return 'primary';
    }
    if (item == reqMethod.delete) {
        return 'danger';
    }
})

/**
 * 定义暴露对象
 */
defineExpose({
    changeTestStatus
})
</script>
<style scoped>
ul {
    display: flex;
    flex-direction: column;
    flex-wrap: nowrap;
    width: 100%;
}

li {
    line-height: 36px;
    font-size: 14px;
    padding: 0 10px;
    list-style: none;
    cursor: pointer;
    box-sizing: border-box;
    background-color: #3c4154;
    margin-bottom: 5px;
    color: #d6d7d9;
}

.floating-button {
    position: fixed;
    right: 50px;
    bottom: 100px;
    z-index: 988;
}
.apiLi{
    overflow: auto;
}

.apiLi ul li:hover{
    background-color: #3d435b;
}

</style>