<script setup>
import { Hooks, Utils } from "@lcp/xrenderer";
import CNotification from "@/widgets/__notification";

import { ref, reactive, nextTick, defineProps } from "vue";
import threeAuditSelect from "../../threeAuditSelect";
import CBpmTrace from "@/widgets/bpm/bpmTrace";
import { ElMessageBox } from "element-plus";

const { I18n } = Hooks;
const { request } = Utils;
const { t } = I18n.useTranslate();

//流程编号
const processId = ref(null);

//任务类别集合
const bpmTaskTypeList = [
  { label: "待办任务", value: "TODO" },
  { label: "个人申请", value: "APPLY" },
  { label: "所有任务", value: "ALL" },
];
//任务类别
const bpmTaskType = ref("TODO");
//流程名称
const processName = ref("");
//发起人
const ownerName = ref("");
//起止时间
const dateRange = ref(["2020-12-20 00:00:00", "2023-12-20 00:00:00"]);
//
const tableData = ref([]);

//分页参数
const currentPage = ref(1);
const pageSize = ref(10);
const pageSizes = ref([10, 20, 30, 40, 50, 100]);
const totalResult = ref(0);

//
const dialogVisible = ref(false);

//
const procSteps = ref(null);
//
const isprocessEnd = ref(false);
//
const procMain = ref(null);

//查询
const serchEvent = () => {
  request({
    method: "get",
    url: "/api/Bpm/GetProcessTaskList",
    reqData: {
      bpmTaskType: bpmTaskType.value ?? "TODO",
      processName: processName.value,
      ownerName: ownerName.value,
      startTime: dateRange.value[0],
      endTime: dateRange.value[1],
      Page: currentPage.value,
      Size: pageSize.value,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (data.IsOk) {
        CNotification.execSuccess();
        tableData.value = JSON.parse(data.List);
        totalResult.value = data.RecordsTotal;
      } else {
        CNotification.openFailed(data.Msg);
      }
    })
    .catch(() => {});
};

//查看详情
const showDetail = (val) => {
  processId.value = val;
  nextTick(() => {
    request({
      method: "get",
      url: "/api/Bpm/GetProcessTraceInfo",
      reqData: {
        processId: val,
      },
    })
      .then((res) => {
        const { data } = { ...res };
        if (data.IsOk) {
          CNotification.execSuccess();
          let result = JSON.parse(data.Dict);
          let description = result.PROC_DATA["DESCRIPTION"];
          procSteps.value = result.PROC_STEPS;
          procMain.value = result.PROC_TEMPALTE["PROC_MAIN"];
          dialogVisible.value = true;
        } else {
          CNotification.openFailed(data.Msg);
        }
      })
      .catch(() => {});
  });
};

const handleCurrentChange = (value) => {
  currentPage.value = value;
  serchEvent();
};
const handleSizeChange = (value) => {
  currentPage.value = 1;
  pageSize.value = value;
  serchEvent();
};
//
const executeEvent = (processId, flag) => {
  let url = `/api/Bpm/${
    flag ? "ExecuteBpmProcessApprove" : "ExecuteBpmProcessRefuse"
  }`;
  ElMessageBox.prompt(t("bpm_execute_confirm"), t("btn_configm"), {
    inputPlaceholder: t("msg_input_remark"),
  })
    .then(({ value }) => {
      request({
        method: "post",
        url: url,
        reqData: {
          processId: processId,
          executeRemark: value,
        },
      })
        .then((res) => {
          const { data } = { ...res };
          if (data.IsOk) {
            CNotification.execSuccess();
            serchEvent();
          } else {
            CNotification.openFailed(data.Msg);
          }
        })
        .catch(() => {});
    })
    .catch(() => {});
};
</script>

<template>
  <el-container style="background-color: white">
    <el-header height="auto">
      <el-form :inline="true" label-width="80px" label-position="right">
        <el-form-item :label="t('mu_task_search')">
          <el-select v-model="bpmTaskType">
            <el-option
              v-for="(item, index) in bpmTaskTypeList"
              :key="index"
              :label="item.label"
              :value="item.value"
            ></el-option>
          </el-select>
        </el-form-item>

        <el-form-item :label="t('process_name')">
          <el-input v-model="processName" :input-style="{ width: '120px' }">
          </el-input>
        </el-form-item>
        <el-form-item :label="t('lbl_owner')">
          <el-input v-model="ownerName" :input-style="{ width: '120px' }">
          </el-input>
        </el-form-item>

        <el-form-item :label="t('tb_menu_startandendtime')">
          <el-date-picker
            v-model="dateRange"
            type="datetimerange"
            :range-separator="t('tg_till')"
            :start-placeholder="t('tb_menu_startdate')"
            :end-placeholder="t('tb_menu_enddate')"
          />
        </el-form-item>
        <el-form-item>
          <el-button @click="serchEvent">{{ t("btn_query") }}</el-button>
          <el-button>{{ t("btn_reset") }}</el-button>
        </el-form-item>
      </el-form>
    </el-header>
    <el-main>
      <el-table border :data="tableData">
        <el-table-column
          type="index"
          width="55"
          :label="t('tb_menu_index')"
        ></el-table-column>
        <el-table-column
          prop="TL_NAME"
          :label="t('process_name')"
        ></el-table-column>
        <el-table-column
          prop="BPM_PROC_ID"
          :label="t('process_instance')"
        ></el-table-column>
        <el-table-column
          prop="OWNER_NAME"
          :label="t('lbl_owner')"
        ></el-table-column>
        <el-table-column
          prop="CREATE_TIME"
          :label="t('tb_menu_startdate')"
        ></el-table-column>
        <el-table-column
          prop="STATUS"
          :label="t('bpm_process_status')"
        ></el-table-column>
        <el-table-column prop="" :label="t('tb_col_action')">
          <template #default="{ row }">
            <el-button @click="showDetail(row.BPM_PROC_ID)">{{
              t("tb_check_details")
            }}</el-button>
            <template v-if="row.STATUS == 1">
              <el-button @click="executeEvent(row.BPM_PROC_ID, true)">{{
                t("btn_bpm_approve")
              }}</el-button>
              <el-button @click="executeEvent(row.BPM_PROC_ID, false)">{{
                t("btn_bpm_refuse")
              }}</el-button>
            </template>
            <template v-else>
              <el-button disabled>{{ t("btn_bpm_approve") }}</el-button>
              <el-button disabled>{{ t("btn_bpm_refuse") }}</el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        background
        layout="prev, pager, next,sizes,total"
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="pageSizes"
        :total="totalResult"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </el-main>

    <div class="c-pagination"></div>
    <el-dialog
      v-model="dialogVisible"
      :title="t('btn_trace_proc')"
      destroy-on-close
    >
      <div style="overflow: auto">
        <!-- <threeAuditSelect :processId="processId"></threeAuditSelect> -->
        <CBpmTrace
          id="bpmTrace1"
          :procSteps="procSteps"
          :isprocessEnd="isprocessEnd"
          :procMain="procMain"
        ></CBpmTrace>
      </div>
    </el-dialog>
  </el-container>
</template>

<style lang="scss" scoped>
.el-container {
  height: 100%;
  padding-top: 8px;
}
.el-header {
  padding: 8px 0 0 8px;
}
.el-container,
.el-main {
  padding: 0;
}
</style>
