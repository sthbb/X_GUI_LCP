<script setup>
import { components } from "@lcp/xwidgets";

const { CWafer } = { ...components };
import { ref } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import CNotification from "@/widgets/__notification";
import { QueryWaferMapLotLinkWafer, QueryWaferMapWaferMapView } from "./api";

const { I18n } = Hooks;
const { request } = Utils;

const { t } = I18n.useTranslate();

const disabled = ref(false);
const activeName = ref("first");
const loading = ref(false);
const formData = ref({
  LotId: "LSN2112M037.011-08",
});
const rowData = ref({
  WAFER_ID: "",
  CUST_ID: "",
  EQP_ID: "",
  DEVICE_ID: "",
  LOT_ID: "",
  FNLOC: "",
  ROWCT: "",
  COLCT: "",
  PRDCT: "",
  EVENT_TIME: "",
  BIN_LIST: "",
});
const interactive = ref(false);
const isTrace = ref(false);
const todayStr = ref("");
const todayStrEnd = ref("");
const tableData = ref([]);
const tablePage = ref({
  currentPage: 1,
  pageSize: 15,
  totalResult: 0,
});
const submitLoading = ref(false);
const selectRow = ref(null);
const showEdit = ref(false);
const tableHeight = ref(window.innerHeight - 400);
const waferData = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
  badColor: null,
  goodColor: null,
  borderWidth: null,
});

const queryWaferMapLotLinkWafer = () => {
  if (formData.value.LotId == "") {
    CNotification.openWarning(t("alert_wafer_map_lotLinkWafer_001")); //"请输入查询的批次号"
    return;
  }
  activeName.value = "first";
  let currPage = tablePage.value.currentPage;
  let start = 0;
  if (currPage === 1) {
    start = 0;
  }
  if (currPage > 1) {
    start = (tablePage.value.currentPage - 1) * tablePage.value.pageSize;
  }

  tableData.value = [];
  loading.value = true;

  request({
    method: "get",
    url: QueryWaferMapLotLinkWafer,
    reqData: {
      lotId: formData.value.LotId,
      start: start,
      pageSize: tablePage.value.pageSize,
    },
  })
    .then((result) => {
      if (result && result.data.list.length > 0) {
        CNotification.openSuccess(t("alert_querySuccess"));
        tableData.value = result.data.list;
        tablePage.value.totalResult = result.data.recordsTotal;
      } else if (result.data.list.length == 0) {
        tableData.value = [];
        tablePage.value.totalResult = 0;
        CNotification.openWarning(t("tb_no_data_lotId"));
      }
      waferData.value = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
      };
      loading.value = false;
    })
    .catch(function (error) {
      CNotification.openWarning(error);
    });
};

const handlePageChange = ({ currentPage, pageSize }) => {
  tablePage.value.currentPage = currentPage;
  tablePage.value.pageSize = pageSize;
  queryWaferMapLotLinkWafer();
};

const currentChangeEvent = ({ row }) => {
  requestWaferData(row);
  Object.assign(rowData.value, row);
};

const requestWaferData = (row) => {
  request({
    method: "get",
    url: QueryWaferMapWaferMapView,
    reqData: {
      waferId: row.WAFER_ID,
      custId: row.CUST_ID,
    },
  })
    .then((result) => {
      let newdata = {
        waferid: result.data.waferdata.WAFER_ID,
        row: result.data.waferdata.ROWCT,
        column: result.data.waferdata.COLCT,
        sourceText: result.data.waferdata.BIN_LIST,
        goodBin: result.data.waferGoodCode.split(""),
      };
      waferData.value = newdata;
    })
    .catch(function (error) {
      CNotification.openWarning(error);
      loading.value = false;
    });
};
</script>

<template>
  <!-- 清单查询 -->
  <el-container class="content">
    <el-header height="auto">
      <vxe-form :data="formData">
        <vxe-form-item :title="t('tb_wafer_lotLinkWafer_lotId')" field="LotId">
          <vxe-input
            v-model="formData.LotId"
            :placeholder="t('tb_wafer_lotLinkWafer_lotId')"
            style="width: 180px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item style="float: right">
          <vxe-button
            :content="t('frm_item_query')"
            @click="queryWaferMapLotLinkWafer"
          ></vxe-button>
        </vxe-form-item>
      </vxe-form>

      <vxe-form :data="rowData">
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_waferId')"
          field="WAFER_ID"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.WAFER_ID }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.CUST_ID }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_eqpId')"
          field="EQP_ID"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.EQP_ID }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_wafer_rows')" field="ROWCT">
          <el-tag type="info" class="tag" style="min-width: 150px">{{
            rowData.ROWCT
          }}</el-tag>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_wafer_colct')" field="COLCT">
          <el-tag type="info" class="tag" style="min-width: 150px">{{
            rowData.COLCT
          }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_lotId')"
          field="LOT_ID"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.LOT_ID }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_devuceId')"
          field="DEVICE_ID"
        >
          <template v-slot>
            <el-tooltip
              :disabled="disabled"
              :content="rowData.DEVICE_ID"
              placement="bottom"
              effect="light"
              v-if="rowData.DEVICE_ID != undefined"
            >
              <el-tag type="info" class="tag">{{ rowData.DEVICE_ID }}</el-tag>
            </el-tooltip>
            <el-tag type="info" class="tag" v-else>{{
              rowData.DEVICE_ID
            }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_fnLoc')"
          field="FNLOC"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.FNLOC }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_prdCt')"
          field="PRDCT"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.PRDCT }}</el-tag>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_eventTime')"
          field="EVENT_TIME"
        >
          <template v-slot>
            <el-tag type="info" class="tag">{{ rowData.EVENT_TIME }}</el-tag>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-main>
      <el-tabs
        v-model="activeName"
        style="padding: 0 5px; height: 100%; overflow: auto"
        class="WaferMapTab"
      >
        <el-tab-pane label="CWafer" name="first">
          <vxe-table
            border
            show-overflow
            highlight-hover-row
            highlight-current-row
            resizable
            keep-source
            ref="xTable"
            :auto-resize="true"
            :height="tableHeight"
            :loading="loading"
            :data="tableData"
            :scroll-y="{ gt: -1 }"
            :edit-config="{
              trigger: 'manual',
              mode: 'row',
              showStatus: true,
              autoClear: false,
            }"
            @current-change="currentChangeEvent"
          >
            <vxe-table-column
              type="seq"
              :title="t('tb_menu_index')"
              width="100"
              fixed="left"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="WAFER_ID"
              :title="t('tb_wafer_lotLinkWafer_waferId')"
              width="200"
              fixed="left"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="CUST_ID"
              :title="t('tb_wafer_lotLinkWafer_custId')"
              width="200"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="FNLOC"
              :title="t('tb_wafer_lotLinkWafer_fnLoc')"
              width="180"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="ROWCT"
              :title="t('tb_wafer_lotLinkWafer_rowCt')"
              width="180"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="COLCT"
              :title="t('tb_wafer_lotLinkWafer_colCt')"
              width="180"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="PRDCT"
              :title="t('tb_wafer_lotLinkWafer_prdCt')"
              width="180"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="LOT_ID"
              :title="t('tb_wafer_lotLinkWafer_lotId')"
              width="200"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="DEVICE_ID"
              :title="t('tb_wafer_lotLinkWafer_devuceId')"
              width="300"
              align="center"
            ></vxe-table-column>
            <vxe-table-column
              field="MAPFILE_ID"
              :title="t('tb_wafer_lotLinkWafer_mapFileId')"
              min-width="200"
            ></vxe-table-column>
          </vxe-table>

          <vxe-pager
            class="waferMapTab"
            border
            :loading="loading"
            :current-page="tablePage.currentPage"
            :page-size="tablePage.pageSize"
            :total="tablePage.totalResult"
            :layouts="[
              'PrevPage',
              'JumpNumber',
              'NextPage',
              'FullJump',
              'Sizes',
              'Total',
            ]"
            @page-change="handlePageChange"
          >
          </vxe-pager>
        </el-tab-pane>
        <el-tab-pane :label="t('mu_wafer_map_view')" name="second">
          <div style="width: 100%; height: 100%">
            <CWafer
              ref="waferMapView"
              id="waferMapView"
              :isCross="true"
              :waferMapData="waferData"
              :isTrace="true"
              :interactive="true"
            />
          </div>
        </el-tab-pane>
      </el-tabs>
    </el-main>
  </el-container>
</template>

<style lang="scss" scoped>
.tag {
  width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.waferMapTab {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.wafer-map-lotLinkWafer-container .wafer-map-lotLinkWafer-header {
  height: auto !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.wafer-map-lotLinkWafer-container .wafer-map-lotLinkWafer-header .count-input {
  width: 120px !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.wafer-map-lotLinkWafer-container
  .wafer-map-lotLinkWafer-header
  .content-input {
  width: 300px !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.wafer-map-lotLinkWafer-container {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.wafer-map-lotLinkWafer-container
  .wafer-map-lotLinkWafer-header
  .content-input {
  width: 220px !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.wafer-map-lotLinkWafer-container .wafer-map-lotLinkWafer-header .rowRowHeight {
  height: 45px !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.wafer-map-lotLinkWafer-container
  .wafer-map-lotLinkWafer-main
  .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}

.content {
  height: 100%;
}
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
