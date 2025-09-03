<template>
  <el-container style="width: 100%; min-width: 350px; overflow-y: auto; height: 450px;padding: 8px;" class="testclass">
      <div style="margin: 0 2px" id="time-line">
          <el-timeline>
              <el-timeline-item center :type="item.STEP_ID != selectedstepId.value ? '' : 'primary'"
                  v-for="(item, index) in tableData" :key="item">
                  <template #default>
                      <p class="step" :id="item.STEP_ID">{{ item.STEP_NAME }}</p>
                      <p class="create_time" v-if="!item.IS_HANDLE">
                          <span>已发送</span>:{{ item.CREATE_TIME }}
                      </p>
                      <div class="content" :style="[
                          item.STEP_ID != selectedstepId.value ? '' : 'border-color:#409eff',
                      ]">
                          <h4>
                              {{ item.ACTION_NAME }}
                          </h4>
                          <p class="opinion" v-if="item.IS_HANDLE">{{ item.COMMENTS }}</p>
                          <p class="opinion" v-else>
                              {{ item.HANDLER_NAME }}&nbsp;<span>处理中</span>....
                          </p>
                          <h4 class="handle" v-if="!(index == tableData.length - 1 && isprocessEnd) &&
                              item.IS_HANDLE
                              ">
                              <span>处理人</span>：{{ item.HANDLER_NAME }}
                          </h4>
                      </div>
                      <div class="footer" v-if="item.IS_HANDLE">
                          <p class="finish_time">
                            <el-icon size="small">
                                    <Clock />
                                </el-icon>{{ item.FINISH_TIME }}
                          </p>
                          <p class="used_mins">
                            <i style="margin-right: 12px;"></i>耗时(min):{{ item.USED_MINS }}
                          </p>
                      </div>
                  </template>
              </el-timeline-item>
          </el-timeline>
      </div>
  </el-container>
</template>
<script setup> 
import { ref, defineProps, onMounted,watch } from "vue"
const props = defineProps({
  tableData: {
      type: Array,
      default: () => [],
  },
  isprocessEnd: {
      type: Boolean,
      default: false,
  },
  currentNodeId: {
      type: String,
      default: ''
  }
})
const selectedstepId = ref('')

watch(
  () => props.currentNodeId,
  (newVal, oldVal) => {
      setCurrentNode(newVal);
  }
)

onMounted(() => {

})

function setCurrentNode(nodeid) {
  let pageH = document.body.clientHeight * 0.5;
  let tempData = JSON.parse(JSON.stringify(props.tableData)); 
  const lastIndex = tempData.reverse().findIndex(item => item.WFNODE_ID === nodeid);
  const index = lastIndex !== -1 ? tempData.length - 1 - lastIndex : -1;


  var scrollTopIndex = index * 120 * 1.5 - pageH;
  if (scrollTopIndex > 0) {
      document.getElementsByClassName("testclass")[0].scrollTop =
          scrollTopIndex;
  }

  let selectedstep = props.tableData
      .filter((item) => item.IS_IN_USE == true)
      .find((item) => item.WFNODE_ID == nodeid);
  if (selectedstep != undefined) {
     selectedstepId.value = selectedstep.STEP_ID;
  }
}
defineExpose({
  setCurrentNode
})
</script>
<!-- 
<script>


export default {
  components: {},
  data() {
      return {
          operationKinds: null,
          selectedstepId: "",
      };
  },
  props: {
      tableData: {
          type: Array,
          default: () => [],
      },
      isprocessEnd: {
          type: Boolean,
          default: false,
      },
  },
  created() {
      this.operationKinds = {
          Submit: operationKind.Submit,
          Retreat: operationKind.Retreat,
          //取回
          Back: operationKind.Back,
          //撤销
          Revoke: operationKind.Revoke,
          //拒绝
          Reject: operationKind.Reject,
          //加签
          Countersign: operationKind.Countersign,
          //转交
          Transfer: operationKind.Transfer,
          //阅示
          Reading: operationKind.Reading,
          //知会
          Notify: operationKind.Notify,
          //直送
          Delivery: operationKind.Delivery,
      };
  },
  mounted() { },

  methods: {
      setData(nodeid) {

          let pageH = document.body.clientHeight * 0.5;
          let tempData = JSON.parse(JSON.stringify(this.tableData));

          const lastIndex = tempData.reverse().findIndex(item => item.WFNODE_ID === nodeid);
          const index = lastIndex !== -1 ? tempData.length - 1 - lastIndex : -1;


          var scrollTopIndex = index * 120 * 1.5 - pageH;
          if (scrollTopIndex > 0) {
              document.getElementsByClassName("testclass")[0].scrollTop =
                  scrollTopIndex;
          }

          let selectedstep = this.tableData
              .filter((item) => item.IS_IN_USE == true)
              .find((item) => item.WFNODE_ID == nodeid);
          if (selectedstep != undefined) {
              this.selectedstepId = selectedstep.STEP_ID;
          }
      },
      close() { },
  },
};
</script> -->
<style lang="scss" scoped>
$background-color: color-mix(in srgb,#8a8080 20%,var(--el-bg-color) 80%);
$border-color: var(--el-text-color-secondary);
$text-color:  var(--el-text-color-secondary);
$border-shadow:  var(--el-box-shadow-light);
$border-radius: var(--el-input-border-radius, var(--el-border-radius-base));


.selectedColor {
  border-color: $border-color;
}

.create_time {
  text-align: right;
  color: $text-color;
}

#time-line {
  .step {
      position: absolute;
      top: 48px;
      width: 76px;
      font-weight: bolder;
      right: 256px;
      text-align: right;
  }

  .footer {
      color: $text-color;

      .finish_time {
          display: inline-block;
          float: left;
      }

      .used_mins {
          display: inline-block;
          float: right;
      }
  }

  .content {
      box-sizing: border-box;
      border: 1px solid $border-color; 
      padding: 8px;
      border-radius: $border-radius;
      box-shadow: $border-shadow;
      margin: 7px 0px;

      p {
          padding: 2px;
      }

      .opinion {
          color: gray;
      }

      .handle {
          text-align: right;
          text-indent: 2em;
      }
  }

  .el-timeline {
      margin-left: 85px;
  }

  :deep(.el-timeline-item__tail),
  :deep(.el-timeline-item__node) {
    background-color: $border-color;
    border-left: 2px solid $border-color;
  }
}
</style>