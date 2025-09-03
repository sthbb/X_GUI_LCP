<template>
  <div>
    ---------流程追踪示例--------(在vue页面中调用)------
    <vxe-button status="primary" @click="seeBpm()">查看弹框里的BPM</vxe-button>

    <CBpmTrace
      :id="'sdafsdafsdafsdafsdaf2313123'"
      :procMain="proceMain1"
      :procSteps="proceSteps1"
      :isProcessEnd="isProcessEnd1"
    >
    </CBpmTrace>

    <vxe-modal
      ref="myModelDetail"
      v-model="showModelDetail"
      title="弹窗里的BPM"
      width="1500"
      height="800"
      destroy-on-close
      :esc-closable="true"
      :showFooter="true"
    >
      <CBpmTrace
        :id="'sdafsdafsdafsdafsdaf'"
        :procMain="proceMain2"
        :procSteps="proceSteps2"
        :isProcessEnd="isProcessEnd2"
      >
      </CBpmTrace>
    </vxe-modal>
  </div>
</template>
<script>
import CBpmTrace from "../../../widgets/bpmTrace/src/CBpmTrace.vue";
export default {
  components: {
    CBpmTrace,
  },
  data() {
    return {
      proceMain1:
        '{"stageConfig":{"width":1300,"height":590,"zoom":100},"wfNodeList":[{"wType":"wf-action-node","id":"943ea5b4a90d4c1e96f5f28c53ba8bab","name":"943ea5b4a90d4c1e96f5f28c53ba8bab","title":"开始","caption":"Start","label":"开始","x":299.03,"y":112.53,"imageWidth":50,"imageHeight":50,"icon":"start.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"begin","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8682","condition":"","color":"#409EFF","x":285,"y":168}],"isvertical":true,"varName":"result1"},{"wType":"wf-action-node","id":"b7590cbd5f374ac994697843ac92fd51","name":"b7590cbd5f374ac994697843ac92fd51","title":"人员","caption":"Action","label":"人员","x":299.28,"y":262.78,"imageWidth":50,"imageHeight":50,"icon":"person.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"normal","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8681","condition":"","color":"#409EFF","x":230,"y":304}],"isvertical":true,"varName":"result2","setting":{"normal":{"nodetype":"普通","nodename":"","allowoperation":[1,2,3,8,9],"label":"核准","options":{"back":1,"retreat":{"mode":1,"ismultiselect":true,"users":[]}}},"candidate":{"users":[{"mode":"2","modename":"直接指定","username":"殷巍康","userid":"3a095c21-d82e-d556-43fa-7611beae67b4"}],"normal_rule":1,"nocandidate_rule":1,"multicandidate_rule":{"mode":1,"resultmode":1,"selectresult":1}},"outdate":{"parameter":1,"duringtime":10,"remind":{"mode":[1,2],"beforeminutes":10,"intervalminutes":10},"handle":{"mode":1,"retreatnode":2},"templateid":""},"notice":{"allowoperation":[2],"templateid":"","ischoosesponsor":true,"ischooseothers":true,"others":[]},"rule":{"mode":1,"passcount":1},"expression":[]}},{"wType":"wf-action-node","id":"e5227ee4548945569e9a3fc6cdb3ec29","name":"e5227ee4548945569e9a3fc6cdb3ec29","title":"结束","caption":"End","label":"结束","x":299.17,"y":412.67,"imageWidth":50,"imageHeight":50,"icon":"end.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"end","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8683","condition":"","color":"#409EFF","x":293,"y":496}],"isvertical":true,"varName":"result3"}],"wfConnectorList":[{"id":"c640ca8cdcc84524acaa69714719989c","name":"c640ca8cdcc84524acaa69714719989c","points":[299.03,167.53,299.03,177.53,299.03,186.65499999999997,299.28,186.65499999999997,299.28,195.77999999999997,299.28,205.77999999999997],"fromWFNode":{"x":299.03,"y":167.53,"wfNodeId":"943ea5b4a90d4c1e96f5f28c53ba8bab","wfEndPointId":"0f14b97f77564ad2bed8161d4eba8682"},"toWFNode":{"x":299.28,"y":205.77999999999997,"wfNodeId":"b7590cbd5f374ac994697843ac92fd51","wfEndPointId":"TOP_BE_DIRECTED"},"pointerLength":5,"pointerWidth":5,"fill":"#409EFF","stroke":"#409EFF","dashed":false,"strokeWidth":2,"isvertical":true},{"id":"39eb97afbfba48798a686c9324abfa79","name":"39eb97afbfba48798a686c9324abfa79","points":[299.28,317.78,299.28,327.78,299.28,336.725,299.17,336.725,299.17,345.67,299.17,355.67],"fromWFNode":{"x":299.28,"y":317.78,"wfNodeId":"b7590cbd5f374ac994697843ac92fd51","wfEndPointId":"0f14b97f77564ad2bed8161d4eba8681"},"toWFNode":{"x":299.17,"y":355.67,"wfNodeId":"e5227ee4548945569e9a3fc6cdb3ec29","wfEndPointId":"TOP_BE_DIRECTED"},"pointerLength":5,"pointerWidth":5,"fill":"#409EFF","stroke":"#409EFF","dashed":false,"strokeWidth":2,"isvertical":true}]}',
      proceSteps1: [
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35722",
          STEP_NAME: "开始",
          ACTION_NAME: "开始",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b1b",
          OPERATION_NAME: "开始登记",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35723",
          STEP_NAME: "节点一",
          ACTION_NAME: "节点一",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY1",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b44",
          OPERATION_NAME: "步骤一",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35752",
          STEP_NAME: "结束",
          ACTION_NAME: "结束",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY2",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b45",
          OPERATION_NAME: "结束",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
      ],
      isProcessEnd1: true,
      showModelDetail: false,
      proceMain2:
        '{"stageConfig":{"width":1300,"height":590,"zoom":100},"wfNodeList":[{"wType":"wf-action-node","id":"943ea5b4a90d4c1e96f5f28c53ba8bab","name":"943ea5b4a90d4c1e96f5f28c53ba8bab","title":"开始","caption":"Start","label":"开始","x":299.03,"y":112.53,"imageWidth":50,"imageHeight":50,"icon":"start.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"begin","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8682","condition":"","color":"#409EFF","x":285,"y":168}],"isvertical":true,"varName":"result1"},{"wType":"wf-action-node","id":"b7590cbd5f374ac994697843ac92fd51","name":"b7590cbd5f374ac994697843ac92fd51","title":"人员","caption":"Action","label":"人员","x":299.28,"y":262.78,"imageWidth":50,"imageHeight":50,"icon":"person.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"normal","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8681","condition":"","color":"#409EFF","x":230,"y":304}],"isvertical":true,"varName":"result2","setting":{"normal":{"nodetype":"普通","nodename":"","allowoperation":[1,2,3,8,9],"label":"核准","options":{"back":1,"retreat":{"mode":1,"ismultiselect":true,"users":[]}}},"candidate":{"users":[{"mode":"2","modename":"直接指定","username":"殷巍康","userid":"3a095c21-d82e-d556-43fa-7611beae67b4"}],"normal_rule":1,"nocandidate_rule":1,"multicandidate_rule":{"mode":1,"resultmode":1,"selectresult":1}},"outdate":{"parameter":1,"duringtime":10,"remind":{"mode":[1,2],"beforeminutes":10,"intervalminutes":10},"handle":{"mode":1,"retreatnode":2},"templateid":""},"notice":{"allowoperation":[2],"templateid":"","ischoosesponsor":true,"ischooseothers":true,"others":[]},"rule":{"mode":1,"passcount":1},"expression":[]}},{"wType":"wf-action-node","id":"e5227ee4548945569e9a3fc6cdb3ec29","name":"e5227ee4548945569e9a3fc6cdb3ec29","title":"结束","caption":"End","label":"结束","x":299.17,"y":412.67,"imageWidth":50,"imageHeight":50,"icon":"end.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"end","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8683","condition":"","color":"#409EFF","x":293,"y":496}],"isvertical":true,"varName":"result3"}],"wfConnectorList":[{"id":"c640ca8cdcc84524acaa69714719989c","name":"c640ca8cdcc84524acaa69714719989c","points":[299.03,167.53,299.03,177.53,299.03,186.65499999999997,299.28,186.65499999999997,299.28,195.77999999999997,299.28,205.77999999999997],"fromWFNode":{"x":299.03,"y":167.53,"wfNodeId":"943ea5b4a90d4c1e96f5f28c53ba8bab","wfEndPointId":"0f14b97f77564ad2bed8161d4eba8682"},"toWFNode":{"x":299.28,"y":205.77999999999997,"wfNodeId":"b7590cbd5f374ac994697843ac92fd51","wfEndPointId":"TOP_BE_DIRECTED"},"pointerLength":5,"pointerWidth":5,"fill":"#409EFF","stroke":"#409EFF","dashed":false,"strokeWidth":2,"isvertical":true},{"id":"39eb97afbfba48798a686c9324abfa79","name":"39eb97afbfba48798a686c9324abfa79","points":[299.28,317.78,299.28,327.78,299.28,336.725,299.17,336.725,299.17,345.67,299.17,355.67],"fromWFNode":{"x":299.28,"y":317.78,"wfNodeId":"b7590cbd5f374ac994697843ac92fd51","wfEndPointId":"0f14b97f77564ad2bed8161d4eba8681"},"toWFNode":{"x":299.17,"y":355.67,"wfNodeId":"e5227ee4548945569e9a3fc6cdb3ec29","wfEndPointId":"TOP_BE_DIRECTED"},"pointerLength":5,"pointerWidth":5,"fill":"#409EFF","stroke":"#409EFF","dashed":false,"strokeWidth":2,"isvertical":true}]}',
      proceSteps2: [
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35722",
          STEP_NAME: "开始",
          ACTION_NAME: "开始",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b1b",
          OPERATION_NAME: "开始登记",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35723",
          STEP_NAME: "节点一",
          ACTION_NAME: "节点一",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY1",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b44",
          OPERATION_NAME: "步骤一",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35752",
          STEP_NAME: "节点二",
          ACTION_NAME: "节点二",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY2",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b45",
          OPERATION_NAME: "步骤二",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e55752",
          STEP_NAME: "节点三",
          ACTION_NAME: "节点三",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY3",
          IS_HANDLE: false,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53b58b45",
          OPERATION_NAME: "步骤三",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
        {
          STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e3575y",
          STEP_NAME: "结束",
          ACTION_NAME: "结束",
          CREATE_TIME: "2023-06-08 17:54:10",
          FINISH_TIME: "2023-06-08 17:54:10",
          HANDLER_NAME: "WXY4",
          IS_HANDLE: true,
          USED_MINS: 0,
          WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8b4y",
          OPERATION_NAME: "结束",
          OPERATION_KIND: 0,
          IS_IN_USE: false,
          IS_AUTO_BUILD: true,
        },
      ],
      isProcessEnd2: true,
    };
  },
  methods: {
    seeBpm() {
      this.showModelDetail = true;
    },
  },
};
</script>
<style></style>
