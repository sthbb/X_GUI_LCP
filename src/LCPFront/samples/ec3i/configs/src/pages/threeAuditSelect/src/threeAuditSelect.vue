<template>
  <!-- <div>接入BPM</div> -->
  <div>
    <el-row>
      <el-col :span="5">
        <!-- <el-col :span="14">
        <Timelinesteps
          ref="timeline"
          :tableData="PROC_STEPS"
          :isprocessEnd="PROCESS_END"
          v-if="openstep === true"
        >
        </Timelinesteps>
      </el-col>
      <el-col class="details-root-div" :span="10"> -->
        <vxe-form ref="refSearchForm" :data="searchForm" class="details-form">
          <vxe-form-item
            :span="24"
            :title="t('approve_type')"
            field="approveType"
            reset-value=""
          >
            <vxe-select
              v-model="searchForm.approveType"
              :disabled="disabledFlag ? 'disabled' : false"
            >
              <vxe-option value="Recipe" :label="t('recipe')"></vxe-option>
              <vxe-option value="EWI" label="EWI"></vxe-option>
              <vxe-option
                value="AlarmRepeat"
                :label="t('alarm_repeat')"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            :span="24"
            :title="t('tb_eqplv_facid')"
            field="FAC_ID"
            reset-value=""
          >
            <vxe-input
              v-model="searchForm.FAC_ID"
              :disabled="disabledFlag ? 'disabled' : false"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :span="24"
            :title="t('tb_eqp_type_kind')"
            field="EQP_TYPE"
            reset-value=""
          >
            <eqp-type
              v-model="searchForm.EQP_TYPE"
              :disabled="disabledFlag ? 'disabled' : false"
            ></eqp-type>
          </vxe-form-item>
          <vxe-form-item
            :span="24"
            :title="t('tb_addeqp_modelid')"
            field="MODEL_ID"
            reset-value=""
          >
            <eqp-model
              ref="eqpModel"
              v-model="searchForm.MODEL_ID"
              :disabled="disabledFlag ? 'disabled' : false"
            >
              <template slot="more">
                <vxe-option key="ALL" value="ALL" label="ALL"></vxe-option>
              </template>
            </eqp-model>
          </vxe-form-item>
          <template v-if="searchForm.approveType === 'Recipe'">
            <vxe-form-item
              :span="24"
              :title="t('tb_recipe_id')"
              field="RECIPE_ID"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.RECIPE_ID"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_recipe_ver')"
              field="RECIPE_VER"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.RECIPE_VER"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('frm_item_recipe_download_prodType')"
              field="PROD_TYPE"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.PROD_TYPE"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('frm_item_recipe_download_uploadEqpId')"
              field="UPLOAD_EQP_ID"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.UPLOAD_EQP_ID"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
          </template>
          <template v-if="searchForm.approveType === 'EWI'">
            <vxe-form-item
              :span="24"
              :title="t('tb_mapping_wi_name')"
              field="EWI_ID"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.EWI_ID"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_ewi_ver')"
              field="EWI_VER"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.EWI_VER"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_cust_id')"
              field="VENDER_ID"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.VENDER_ID"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_wafermap_type')"
              field="WAFER_TYPE"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.WAFER_TYPE"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_die_type')"
              field="DIE_TYPE"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.DIE_TYPE"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_fnloc')"
              field="FNLOC"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.FNLOC"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('frm_item_strip_trace_row')"
              field="ROWCT"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.ROWCT"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('frm_item_strip_trace_column')"
              field="COLCT"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.COLCT"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
          </template>
          <template v-if="searchForm.approveType === 'AlarmRepeat'">
            <vxe-form-item
              :span="24"
              :title="t('tb_alarm_id')"
              field="ALARM_ID"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.ALARM_ID"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_ewi_ver')"
              field="ALARM_VER"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.ALARM_VER"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_alarm_level')"
              field="ALARM_LEVEL"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.ALARM_LEVEL"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_menu_Alarmclearcode')"
              field="ALARM_CLEAR_CODE"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.ALARM_CLEAR_CODE"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_time_period')"
              field="REPEAT_TIME"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.REPEAT_TIME"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('Unit')"
              field="REPEAT_UNIT"
              reset-value=""
            >
              <vxe-select
                v-model="searchForm.REPEAT_UNIT"
                :disabled="disabledFlag ? 'disabled' : false"
              >
                <vxe-option
                  v-for="(item, index) in repeatUnitList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                >
                </vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_count')"
              field="REPEAT_COUNT"
              reset-value=""
            >
              <vxe-input
                v-model="searchForm.REPEAT_COUNT"
                :disabled="disabledFlag ? 'disabled' : false"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_lock_action')"
              field="REPEAT_ACTION"
              reset-value=""
            >
              <vxe-select
                v-model="searchForm.REPEAT_ACTION"
                :disabled="disabledFlag ? 'disabled' : false"
              >
                <vxe-option
                  v-for="(item, index) in repeatActionList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                >
                </vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item
              :span="24"
              :title="t('tb_alarm_desc')"
              field="ALARM_TEXT"
              reset-value=""
            >
              <vxe-textarea
                v-model="searchForm.ALARM_TEXT"
                rows="3"
                resize="none"
                showWordCount
                maxlength="500"
                style="width: 100%; background-color: $background-color"
                :autosize="{ minRows: 2, maxRows: 3 }"
                :disabled="disabledFlag ? 'disabled' : false"
              >
              </vxe-textarea>
            </vxe-form-item>
          </template>
          <template v-else> </template>
        </vxe-form>
      </el-col>
      <el-col :span="19">
        <trace
          ref="xBpmTrace"
          :procMain="PROC_MAIN"
          :isProcessEnd="PROCESS_END"
          :procSteps="PROC_STEPS"
        ></trace>
      </el-col>
    </el-row>
  </div>
</template>

<script setup>
import trace from "BpmDesign/components/trace.vue";
import Timelinesteps from "BpmDesign/components/timelinesteps.vue";
import EqpType from "@/pages/select/eqpType/index.vue";
import EqpModel from "@/pages/select/eqpModel/index.vue";
import { Hooks, Utils } from "@lcp/xrenderer";
const { t } = I18n.useTranslate();
import { onMounted, ref, defineProps, nextTick } from "vue";
import CNotification from "@/widgets/__notification/index.js";
import { GetProcessTraceInfo } from "@/pages/api.js";

import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";

const { I18n } = Hooks;
const { request, Auth, Expression } = Utils;
const { WidgetRegister } = Registers;

const disabledFlag = ref(true);
const openstep = ref(true);
const PROCESS_END = ref(false);
const PROC_MAIN = ref(
  '{"stageConfig":{"width":1300,"height":590,"zoom":100},"wfNodeList":[{"wType":"wf-action-node","id":"943ea5b4a90d4c1e96f5f28c53ba8bab","name":"943ea5b4a90d4c1e96f5f28c53ba8bab","title":"开始","caption":"Start","label":"开始","x":299.03,"y":112.53,"imageWidth":50,"imageHeight":50,"icon":"start.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"begin","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8682","condition":"","color":"#409EFF","x":285,"y":168}],"isvertical":true,"varName":"result1"},{"wType":"wf-action-node","id":"b7590cbd5f374ac994697843ac92fd51","name":"b7590cbd5f374ac994697843ac92fd51","title":"人员","caption":"Action","label":"人员","x":299.28,"y":262.78,"imageWidth":50,"imageHeight":50,"icon":"person.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"normal","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8681","condition":"","color":"#409EFF","x":230,"y":304}],"isvertical":true,"varName":"result2","setting":{"normal":{"nodetype":"普通","nodename":"","allowoperation":[1,2,3,8,9],"label":"核准","options":{"back":1,"retreat":{"mode":1,"ismultiselect":true,"users":[]}}},"candidate":{"users":[{"mode":"2","modename":"直接指定","username":"殷巍康","userid":"3a095c21-d82e-d556-43fa-7611beae67b4"}],"normal_rule":1,"nocandidate_rule":1,"multicandidate_rule":{"mode":1,"resultmode":1,"selectresult":1}},"outdate":{"parameter":1,"duringtime":10,"remind":{"mode":[1,2],"beforeminutes":10,"intervalminutes":10},"handle":{"mode":1,"retreatnode":2},"templateid":""},"notice":{"allowoperation":[2],"templateid":"","ischoosesponsor":true,"ischooseothers":true,"others":[]},"rule":{"mode":1,"passcount":1},"expression":[]}},{"wType":"wf-action-node","id":"e5227ee4548945569e9a3fc6cdb3ec29","name":"e5227ee4548945569e9a3fc6cdb3ec29","title":"结束","caption":"End","label":"结束","x":299.17,"y":412.67,"imageWidth":50,"imageHeight":50,"icon":"end.png","draggable":true,"disable":false,"lightColor":null,"nodetype":"end","isIn":false,"isOut":false,"remark":"","endpoints":[{"id":"0f14b97f77564ad2bed8161d4eba8683","condition":"","color":"#409EFF","x":293,"y":496}],"isvertical":true,"varName":"result3"}],"wfConnectorList":[{"id":"c640ca8cdcc84524acaa69714719989c","name":"c640ca8cdcc84524acaa69714719989c","points":[299.03,167.53,299.03,177.53,299.03,186.65499999999997,299.28,186.65499999999997,299.28,195.77999999999997,299.28,205.77999999999997],"fromWFNode":{"x":299.03,"y":167.53,"wfNodeId":"943ea5b4a90d4c1e96f5f28c53ba8bab","wfEndPointId":"0f14b97f77564ad2bed8161d4eba8682"},"toWFNode":{"x":299.28,"y":205.77999999999997,"wfNodeId":"b7590cbd5f374ac994697843ac92fd51","wfEndPointId":"TOP_BE_DIRECTED"},"pointerLength":5,"pointerWidth":5,"fill":"#409EFF","stroke":"#409EFF","dashed":false,"strokeWidth":2,"isvertical":true},{"id":"39eb97afbfba48798a686c9324abfa79","name":"39eb97afbfba48798a686c9324abfa79","points":[299.28,317.78,299.28,327.78,299.28,336.725,299.17,336.725,299.17,345.67,299.17,355.67],"fromWFNode":{"x":299.28,"y":317.78,"wfNodeId":"b7590cbd5f374ac994697843ac92fd51","wfEndPointId":"0f14b97f77564ad2bed8161d4eba8681"},"toWFNode":{"x":299.17,"y":355.67,"wfNodeId":"e5227ee4548945569e9a3fc6cdb3ec29","wfEndPointId":"TOP_BE_DIRECTED"},"pointerLength":5,"pointerWidth":5,"fill":"#409EFF","stroke":"#409EFF","dashed":false,"strokeWidth":2,"isvertical":true}]}'
);
const PROC_STEPS = ref([
  {
    STEP_ID: "3a0bac9a-6556-0c36-33a0-655b58e35722",
    STEP_NAME: "开始",
    ACTION_NAME: "开始",
    CREATE_TIME: "2023-06-08 17:54:10",
    FINISH_TIME: "2023-06-08 17:54:10",
    IS_HANDLE: true,
    USED_MINS: 0,
    WFNODE_ID: "943ea5b4a90d4c1e96f5f28c53ba8bab",
    OPERATION_NAME: "开始登记",
    OPERATION_KIND: 0,
    IS_IN_USE: false,
    IS_AUTO_BUILD: true,
  },
  {
    STEP_ID: "3a0bac9a-6559-3a09-94ff-b2f5cbc77a69",
    STEP_NAME: "人员",
    ACTION_NAME: "人员",
    CREATE_TIME: "2023-06-08 17:54:10",
    FINISH_TIME: "2023-06-08 17:54:21",
    IS_HANDLE: true,
    USED_MINS: 0,
    WFNODE_ID: "b7590cbd5f374ac994697843ac92fd51",
    OPERATION_NAME: "开始登记",
    OPERATION_KIND: 0,
    IS_IN_USE: false,
    IS_AUTO_BUILD: true,
  },
  {
    STEP_ID: "3a0bac9a-8e32-0a04-2a34-2c3bf0ca2be5",
    STEP_NAME: "结束",
    ACTION_NAME: "结束",
    CREATE_TIME: "2023-06-08 17:54:21",
    FINISH_TIME: "2023-06-08 17:54:21",
    IS_HANDLE: true,
    USED_MINS: 0,
    WFNODE_ID: "e5227ee4548945569e9a3fc6cdb3ec29",
    OPERATION_NAME: "开始登记",
    OPERATION_KIND: 0,
    IS_IN_USE: false,
    IS_AUTO_BUILD: true,
  },
]);

const repeatActionList = ref([
  { id: "Notify", label: "Notify", value: "Notify" },
  { id: "Send Email", label: "Send Email", value: "Send Email" },
  { id: "Stop Eqp", label: "Stop Eqp", value: "Stop Eqp" },
  { id: "Hold Lot", label: "Hold Lot", value: "Hold Lot" },
]);
const repeatUnitList = ref([
  { id: "Shift", label: "Shift", value: "Shift" },
  { id: "Min", label: "Min", value: "Min" },
  { id: "Hour", label: "Hour", value: "Hour" },
]);

const searchForm = ref({
  EQP_TYPE: "",
  MODEL_ID: "",
  approveType: "",
  FAC_ID: "",
  RECIPE_ID: "",
  PROD_TYPE: "",
  RECIPE_VER: "",
  UPLOAD_EQP_ID: "",
  VENDER_ID: "",
  WAFER_TYPE: "",
  DIE_TYPE: "",
  ROWCT: "",
  COLCT: "",
  FNLOC: "",
  EWI_ID: "",
  EWI_STATE: "",
  EWI_VER: "",
  ALARM_ID: "",
  ALARM_VER: "",
  ALARM_LEVEL: "",
  ALARM_TEXT: "",
  ALARM_CLEAR_CODE: "",
  REPEAT_TIME: "",
  REPEAT_COUNT: "",
  REPEAT_ACTION: "",
  REPEAT_UNIT: "",
});

// 属性定义
const props = defineProps({
  processId: {
    type: String,
    default: () => "3a0c320a-35d1-4228-20ba-3c5a2feaf86d",
  },
});
// 注册组件
const {
  scopedData,
  methods,
  Expr: { evaluateScopedData },
} = WidgetRegister.registCommon(Definition, props);
const eqpModel = ref("");
const eqpType = ref("");
const timelinesteps = ref("");
// let processId = evaluateScopedData(props.processId);
let processId = Expression.evaluate(props.processId, scopedData.value);

onMounted(() => {
  getProcessTraceInfo(processId);
});

const getProcessTraceInfo = (processId) => {
  request({
    method: "get",
    url: GetProcessTraceInfo,
    reqData: {
      processId: processId, //route.query.BPM_PROC_ID,
    },
  }).then((res) => {
    if (!res.data.IsOk) {
      CNotification.openWarning(res.data.Msg);
      return;
    }
    let ress = JSON.parse(res.data.Dict);
    let description;
    try {
      description = JSON.parse(ress.PROC_DATA.DESCRIPTION);
    } catch (e) {
      description = {};
    }
    Object.assign(searchForm.value, description);
    //接入trace组件之后在解除注释,目前会导致报错
    PROC_MAIN.value = ress.PROC_TEMPALTE["PROC_MAIN"];
    PROC_STEPS.value = ress.PROC_STEPS;
  });
};
</script>

<style lang="scss" scoped>
$background-color: color-mix(in srgb, #8a8080 20%, var(--el-bg-color) 80%);
$border-color: var(--el-text-color-secondary);
$text-color: var(--el-text-color-secondary);
$border-shadow: var(--el-box-shadow-light);
$border-radius: var(--el-input-border-radius, var(--el-border-radius-base));

:deep(.center) {
  float: left;
  overflow: auto;
  background-color: #7f7f7f;
  box-sizing: border-box;
  padding: 10px;
  border-style: solid;
  border-width: 1px;
  border-color: #000;
  width: auto !important;
  height: auto !important;
  min-width: 800px;
  min-height: 350px;
}
:deep(.fixed-btn) {
  float: right;
  color: var(--el-text-color-regular);
  z-index: 999;
}
:deep(.fixed-timeline) {
  float: right;
  z-index: 999;
  box-sizing: border-box;
  border: 1px solid var(--el-border-color);
  margin: 8px;
  border-radius: 0 0 6px 6px;
  box-shadow: 2px 2px 10px 3px var(--el-fill-color-lighter);
}
:deep(.konvajs-content) {
  height: min-content;
}
.details-form {
  min-height: 450px;
  background-color: $background-color !important;
  :deep(.vxe-form--item) {
    padding-left: 0.8em;
  }

  /*表单标题的字体颜色*/
  :deep(.vxe-form--item-title) {
    color: $text-color;
  }

  /*下拉菜单的背景色*/
  :deep(.vxe-select-option--wrapper),
  /*按钮的背景色*/
  :deep(.vxe-button--content),
  /*文本域的背景色*/
  :deep(.vxe-textarea--inner),
  /*文本域的计数背景色*/
  :deep(.vxe-textarea--count),
  /*输入框的背景色*/
  :deep(.vxe-input--inner),
  :deep(.el-input__wrapper) {
    background-color: $background-color;
    color: $text-color;
    border: 1px solid $border-color;
    box-shadow: $border-shadow;
    border-radius: $border-radius;
  }

  /*输入框的后缀图标*/
  :deep(.vxe-input--suffix) {
    display: none;
  }
}
</style>
