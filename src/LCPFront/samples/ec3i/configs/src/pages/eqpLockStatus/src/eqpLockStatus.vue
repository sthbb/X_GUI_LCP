<template>
  <div class="dashboard-container">
    <div class="dashboard-container">
      <el-row :gutter="10">
        <el-col :span="24">
          <div class="dashboard-container">
            <div
              style="
                min-width: 150px;
                display: inline-block;
                margin-bottom: 5px;
              "
            >
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                t("tb_menu_eqpfactory1")
              }}</el-link>
              <fac v-model="facId" clearable :placeholder="t('please_choose')">
              </fac>
            </div>
            <div
              style="
                min-width: 150px;
                display: inline-block;
                margin-bottom: 5px;
              "
            >
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                t("tb_eqp_type_kind")
              }}</el-link>
              <eqp-type
                v-model="eqpType"
                :placeholder="t('please_choose')"
                @change="initComboEqpModel"
                clearable
              >
              </eqp-type>
            </div>
            <div
              style="
                min-width: 150px;
                display: inline-block;
                margin-bottom: 5px;
              "
            >
              <el-link :underline="false" style="margin: 0 10px 0 20px">{{
                t("tb_addeqp_modelid")
              }}</el-link>
              <eqp-model
                ref="eqpModel"
                v-model="modelId"
                :placeholder="t('please_choose')"
                clearable
              >
              </eqp-model>
            </div>
            <div
              style="
                min-width: 150px;
                display: inline-block;
                margin-bottom: 5px;
              "
            >
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                t("tb_wafer_history_eqpId")
              }}</el-link>
              <!--            <eqp-id-->
              <!--                ref="eqp"-->
              <!--                v-model="eqpId"-->
              <!--                placeholder="请选择"-->
              <!--                clearable-->
              <!--            >-->
              <!--            </eqp-id>-->

              <el-select
                ref="eqp"
                v-model="eqpId"
                :placeholder="t('please_choose')"
                clearable
              >
                <el-option
                  v-for="(item, index) in eqpIdList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></el-option>
              </el-select>
            </div>
            <div
              style="
                min-width: 150px;
                display: inline-block;
                margin-bottom: 5px;
              "
            >
              <vxe-button
                status="success"
                size="small"
                :style="self_vxeBtn"
                style="margin: 0 5px"
                v-on:click="SearchModelLockInfo()"
                >{{ t("frm_item_query") }}</vxe-button
              >
              <vxe-button
                status="danger"
                size="small"
                :style="self_vxeBtn"
                style="margin: 0 5px"
                v-on:click="setVisiableToTrue()"
                >{{ t("tb_menu_modifydocpermission") }}</vxe-button
              >
              <vxe-button
                status="warning"
                size="small"
                :style="self_vxeBtn"
                style="margin: 0 5px"
                v-on:click="insertLockInfo()"
                >{{ t("tb_menu_adddevice") }}</vxe-button
              >
            </div>
          </div>
        </el-col>
      </el-row>
    </div>
    <div class="dashboard-container">
      <el-header class="header">{{
        t("tb_menu_Locking status query")
      }}</el-header>
      <edc_table
        :data="modelTableData"
        ref="el_table"
        :header="modelHeader"
        @cell-click="SearchEqpLockInfo($event)"
      >
      </edc_table>
      <vxe-table
        border
        stripe
        resizable
        :height="tableHeight"
        keep-source
        auto-resize
        sync-resize
        :filter-config="{ remote: true, filterMethod: filterEqpLockInfo }"
        ref="xTable"
        show-overflow
        highlight-hover-row
        highlight-current-row
        :cell-style="cellStyle"
        :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }"
        :data="
          eqpTableData.slice(
            (pager.currentPage - 1) * pager.pageSize,
            pager.currentPage * pager.pageSize
          )
        "
      >
        <vxe-table-column
          align="center"
          v-for="(item, index) in eqpHeader"
          :field="item.p"
          :title="item.l"
          :width="item.w"
          :fixed="item.fx"
          :key="index"
          show-overflow
        >
        </vxe-table-column>

        <vxe-table-column
          :title="t('a_action')"
          width="100"
          align="center"
          show-overflow
          fixed="right"
        >
          <template v-slot="{ row }">
            <vxe-button
              type="text"
              icon="vxe-icon-edit"
              @click="editEqpLockInfo(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              icon="vxe-icon-delete"
              @click="removeEqpLockInfo(row)"
            ></vxe-button>
          </template>
        </vxe-table-column>
      </vxe-table>
      <vxe-pager
        :current-page.sync="pager.currentPage"
        :page-size="pager.pageSize"
        :total="eqpTableData.length"
        :layouts="[
          'Sizes',
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Total',
        ]"
        @page-change="handlePageChange"
      >
      </vxe-pager>
      <vxe-modal
        v-model="showEdit"
        :title="
          selectRow ? t('modal_addhostconfig_right') : t('tb_menu_addsave')
        "
        width="800"
        min-width="600"
        height="500"
        :loading="submitLoading"
        resize
        destroy-on-close
      >
        <template v-slot>
          <vxe-form
            :data="editLockInfo"
            :rules="formRules"
            title-align="right"
            title-width="130"
            @submit="submitLockInfo"
          >
            <vxe-form-item
              :title="t('tb_basic_info')"
              field="name"
              span="24"
            ></vxe-form-item>
            <vxe-form-item :title="t('tb_eqp_type_kind')" field="eqpType">
              <template #default="{ data }">
                <vxe-input v-model="data.eqpType" readonly></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="t('tb_model_id')" field="eqpModel">
              <template #default="{ data }">
                <vxe-input v-model="data.eqpModel" readonly></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="t('tb_wafer_history_eqpId')"
              field="eqpId"
              span="20"
            >
              <template #default="{ data }">
                <vxe-input v-model="data.eqpId"></vxe-input>
              </template>
            </vxe-form-item>
            <!--          <el-header style="margin-bottom: 10px">Other information</el-header>-->
            <vxe-form-item
              :title="t('tg_addeqp_otherinfo')"
              field="name"
              span="24"
            ></vxe-form-item>
            <vxe-form-item
              v-for="(item, index) in switchOptions"
              :key="item.value"
              :title="item.label"
              :field="eqpId"
            >
              <template #default="{ data }">
                <vxe-select v-model="data.switchSettings[index].switchValue">
                  <vxe-option
                    value="0"
                    :label="t('tb_menu_Nodemand')"
                  ></vxe-option>
                  <vxe-option value="1" :label="t('btn_close')"></vxe-option>
                  <vxe-option value="2" :label="t('tb_menu_open')"></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item align="center" :span="24">
              <template #default>
                <vxe-button
                  type="submit"
                  status="primary"
                  :content="t('tg_submit')"
                ></vxe-button>
              </template>
            </vxe-form-item>
          </vxe-form>
        </template>
      </vxe-modal>
    </div>
  </div>
  <vxe-modal
    v-model="dialogFormVisible"
    :title="t('tb_menu_Statusdetails')"
    show-zoom
    width="850px"
    resize
    position="center"
    @show="openDetailDialog"
    :fullscreen="false"
    destroy-on-close
  >
    <div class="dashboard-container">
      <el-header style="margin-bottom: 1px" align="center">{{
        t("tb_menu_querycriteria")
      }}</el-header>
      <el-row :gutter="20" style="margin-bottom: 20px">
        <el-col :span="10">
          <div class="dashboard-container">
            <el-link :underline="false" style="margin: 0 10px 0 20px"
              >{{ t("switch_name") }}：</el-link
            >
            <el-select
              v-model="batchSaveData.switchId"
              :placeholder="t('please_choose')"
              style="min-width: 100px"
              @change="clearBatchData()"
            >
              <el-option
                v-for="item in switchOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </div>
        </el-col>
        <el-col :span="14">
          <div>
            <el-link :underline="false" style="margin: 0 10px 0 20px"
              >{{ t("tb_menu_eqpfactory1") }}：</el-link
            >
            <fac
              v-model="batchSaveData.facId"
              clearable
              :placeholder="t('please_choose')"
            >
            </fac>
          </div>
        </el-col>
      </el-row>

      <el-row :gutter="20" style="margin-bottom: 20px">
        <el-col :span="10">
          <div>
            <el-link :underline="false" style="margin: 0 10px 0 20px"
              >{{ t("tb_eqp_type_kind") }}：</el-link
            >
            <eqp-type
              v-model="batchSaveData.eqpType"
              :placeholder="t('please_choose')"
              clearable
            >
            </eqp-type>
          </div>
        </el-col>
        <el-col :span="14">
          <div>
            <el-link :underline="false" style="margin: 0 10px 0 20px"
              >{{ t("tb_addeqp_modelid") }}：</el-link
            >
            <eqp-model
              ref="eqpModelDialog"
              v-model="batchSaveData.eqpModel"
              :placeholder="t('please_choose')"
              clearable
            >
            </eqp-model>
          </div>
        </el-col>
      </el-row>

      <el-row :gutter="20" style="margin-bottom: 20px">
        <el-col :span="10">
          <div>
            <el-link :underline="false" style="margin: 0 10px 0 20px">{{
              t("tb_menu_permissionswitching")
            }}</el-link>
            <el-select
              v-model="batchSaveData.switchValue"
              clearable
              :placeholder="t('please_choose')"
            >
              <el-option
                v-for="item in all_fun_state"
                :key="item.label"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </div>
        </el-col>
        <el-col :span="14">
          <div>
            <el-button
              type="primary"
              style="margin-left: 20px"
              v-on:click="getSwitchAndEqp()"
              >{{ t("frm_item_query") }}</el-button
            >
          </div>
        </el-col>
      </el-row>
    </div>

    <div style="height: 500px; min-width: 700px !important; text-align: center">
      <el-header style="margin-bottom: 1px" align="center">{{
        t("tb_menu_Functionpermissionsettings")
      }}</el-header>
      <el-transfer
        filterable
        :titles="[t('tb_menu_Allequipment'), t('specify_device')]"
        :filter-method="filterMethod"
        filter-placeholder="请输入筛选内容"
        v-model="batchSaveData.eqpIds"
        :data="allEqpInfo"
      >
      </el-transfer>

      <el-button @click="dialogFormVisible = false">{{
        t("btn_close")
      }}</el-button>
      <el-button type="primary" v-on:click="saveBatchEqpLockInfo()">{{
        t("btn_save_sfm")
      }}</el-button>
    </div>
    <!--      <div slot="footer">-->
    <!--        <el-button @click="dialogFormVisible = false">{{t('btn_close')}}</el-button>-->
    <!--        <el-button type="primary" v-on:click="saveBatchEqpLockInfo()">{{t('btn_save_sfm')}}</el-button>-->
    <!--      </div>-->
  </vxe-modal>

  <!--    <el-dialog :title="'状态详情'"-->
  <!--               :visible.sync="dialogFormVisible"-->
  <!--               width="850px"-->
  <!--               @opened="openDetailDialog"-->
  <!--    >-->

  <!--      <div style="height: 500px;min-width: 800px!important;">-->
  <!--        <el-header style="margin-bottom: 10px">{{'功能权限设置'}}</el-header>-->
  <!--        <el-transfer-->
  <!--            filterable-->
  <!--            :titles="['全部设备', '指定设备']"-->
  <!--            :filter-method="filterMethod"-->
  <!--            filter-placeholder="请输入筛选内容"-->
  <!--            v-model="batchSaveData.eqpIds"-->
  <!--            :data="allEqpInfo">-->
  <!--        </el-transfer>-->
  <!--      </div>-->
  <!--      <div slot="footer" class="dialog-footer">-->
  <!--        <el-button @click="dialogFormVisible = false">{{'关闭'}}</el-button>-->
  <!--        <el-button type="primary" v-on:click="saveBatchEqpLockInfo()">{{'保存'}}</el-button>-->
  <!--      </div>-->
  <!--    </el-dialog>-->
</template>
<script>
import fac from "../../select/facID/index.vue";
import eqpType from "../../select/eqpType/index.vue";
import eqpModel from "../../select/eqpModel/index.vue";
import eqp from "../../select/eqpId/index.vue";
import Edc_table from "../component/edc_table.vue";
import { Hooks, Utils } from "@lcp/xrenderer";

import CNotification from "../../../widgets/__notification/index.js";

const { I18n } = Hooks;
const { request, Auth } = Utils;
import {
  DeleteEqpFuncManager,
  GetAllEqpInfo,
  GetEqpFunManager,
  GetEqpFunManagerSummary,
  GetModelFunManagerSummary,
  GetSetEqpIds,
  GetSwitchConfigOptions,
  SaveBatchEqpLockInfo,
  SaveEqpLockInfo,
} from "@/pages/api.js";
export default {
  name: "EptLockStatus",
  components: { Edc_table, fac, eqpType, eqpModel, eqp },
  data() {
    return {
      tableHeight: window.innerHeight - 360,
      switchOptions: [],
      facId: undefined, //'',
      eqpType: undefined, //'',
      modelId: undefined, //'',
      eqpId: undefined, //'',
      eqpIdList: [],
      batchSaveData: {
        facId: undefined,
        eqpType: undefined,
        eqpModel: undefined,
        switchId: undefined,
        switchValue: "0",
        eqpIds: [],
      },
      modelTableData: [],
      eqpTableData: [],
      dialogFormVisible: false,
      modelRow: null,
      defaultModelHeader: [
        {
          p: "eqpType",
          l: this.t("frm_item_recipe_upload_eqpType"),
          w: "100px",
          fx: "left",
        },
        {
          p: "modelId",
          l: this.t("tb_addeqp_modelid"),
          w: "120px",
          fx: "left",
        },
        {
          p: "eqpCount",
          l: this.t("tb_menu_Numberofequipment"),
          w: "120px",
          fx: "left",
        },
        {
          p: "allFunc",
          l: this.t("tb_menu_Allfunctions"),
          w: "120px",
          fx: "left",
        },
      ],
      modelHeader: [],
      defaultEqpHeader: [
        {
          p: "eqpType",
          l: this.t("frm_item_recipe_upload_eqpType"),
          w: "100px",
          fx: "left",
        },
        {
          p: "modelId",
          l: this.t("tb_addeqp_modelid"),
          w: "120px",
          fx: "left",
        },
        {
          p: "eqpId",
          l: this.t("tb_strip_trace_eqpId"),
          w: "120px",
          fx: "left",
        },
        {
          p: "allFunc",
          l: this.t("tb_menu_Allfunctions"),
          w: "120px",
          fx: "left",
        },
      ],
      eqpHeader: [],
      pager: {
        currentPage: 1,
        pageSize: 50,
      },
      submitLoading: false,
      tableData: [],
      selectRow: null,
      showEdit: false,
      editLockInfo: {
        facId: "",
        eqpType: "",
        eqpModel: "",
        eqpId: "",
        switchSettings: [],
      },
      formRules: {
        eqpId: [{ required: true, message: this.t("tb_menu_pe_eqpid") }],
      },
      fun_state: "0",
      all_fun_state: [
        { label: this.t("tb_menu_Nodemand"), value: "0" },
        { label: this.t("a_close"), value: "1" },
        { label: this.t("tb_menu_open"), value: "2" },
      ],
      self_vxeBtn: {
        height: "33px",
      },
      date_range: [],
      allEqpInfo: [],
      filterMethod(query, item) {
        return item.label.indexOf(query) > -1;
      },
    };
  },
  computed: {},
  setup() {
    const { t } = I18n.useTranslate();
    // let a=t("Location")
    return { t };
  },
  methods: {
    cmbEqpType_RowSelected(key1, key2) {},
    cmbModelId_RowSelected(key1, key2) {},
    setVisiableToTrue() {
      this.dialogFormVisible = true;
    },
    //获取开关配置
    getSwitchConfigData() {
      request({
        method: "get",
        url: GetSwitchConfigOptions,
      }).then((res) => {
        this.switchOptions = res.data.records;
        if (!this.switchOptions) {
          return;
        }
        //初始化标题头以及开关选项
        this.editLockInfo.switchSettings = [];
        this.modelHeader = [];
        this.defaultModelHeader.forEach((mh) => {
          this.modelHeader.push(mh);
        });
        this.eqpHeader = [];
        this.defaultEqpHeader.forEach((eh) => {
          this.eqpHeader.push(eh);
        });
        this.batchSaveData.switchId = this.switchOptions[0].value;
        res.data.records.forEach((d) => {
          //设置开挂选项值默认为开启
          this.editLockInfo.switchSettings.push({
            switchId: d.value,
            switchValue: "2",
          });
          //设置表格显示列
          this.modelHeader.push({
            p: d.value,
            l: this.t(d.label),
            fx: "left",
          });
          this.eqpHeader.push({
            p: d.value,
            l: this.t(d.label),
            fx: "left",
          });
        });
      });
    },
    //获取型号对应的锁机状态汇总
    SearchModelLockInfo() {
      if (!this.DataValid()) {
        return;
      }
      request({
        method: "get",
        url: GetModelFunManagerSummary,
        reqData: {
          eqpType: this.eqpType,
          modelId: this.modelId,
          facId: this.facId,
        },
      }).then((res) => {
        this.modelTableData = res.data;
      });
    },
    DataValid() {
      if (this.facId == null || this.facId == "") {
        this.$notify({
          type: "warning",
          message: "设备厂别不能为空",
        });
        return false;
      }
      if (this.eqpType == null || this.eqpType == "") {
        this.$notify({
          type: "warning",
          message: "设备工站不能为空",
        });
        return false;
      }
      return true;
    },
    //获取设备对应的锁机状态汇总
    SearchEqpLockInfo(value) {
      this.modelRow = value;
      request({
        method: "get",
        url: GetEqpFunManagerSummary,
        reqData: {
          eqpType: this.eqpType,
          modelId: this.modelId,
          eqpId: this.eqpId,
          facId: this.facId,
        },
      }).then((res) => {
        this.eqpTableData = res.data;
        this.eqpTableData.forEach((d) => {
          //如果是开关属性，值要处理成中文
          this.switchOptions.forEach((sc) => {
            var switchVal = d[sc.value];
            if (switchVal == "0") {
              d[sc.value] = this.t("tb_menu_Nodemand");
            } else if (switchVal == "1") {
              d[sc.value] = this.t("a_close");
            } else if (switchVal == "2") {
              d[sc.value] = this.t("tb_menu_open");
            } else {
              d[sc.value] = this.t("tb_lock_unconfigured");
            }
          });
        });
      });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.pager.currentPage = currentPage;
      this.pager.pageSize = pageSize;
    },
    openDetailDialog() {
      this.batchSaveData.facId = this.facId;
      this.batchSaveData.eqpType = this.eqpType;
      this.batchSaveData.eqpModel = this.modelId;
    },
    filterEqpLockInfo({ value, row, column }) {
      CNotification.openSuccess("111");
      return true;
    },
    saveBatchEqpLockInfo() {
      if (this.batchSaveData.eqpIds.length == 0) {
        CNotification.openWarning(this.t("no_device_specified"));
        return;
      }
      this.$confirm(
        this.t("tb_menu_Confirmmodifypermission?"),
        this.t("notice"),
        {
          confirmButtonText: this.t("login_button_confirm"),
          cancelButtonText: this.t("a_cancel"),
          type: "warning",
        }
      ).then(() => {
        request({
          method: "post",
          url: SaveBatchEqpLockInfo,
          reqData: { batchSaveData: this.batchSaveData },
        }).then((res) => {
          CNotification.execSuccess();
          this.dialogFormVisible = false;
          this.clearBatchData();
        });
      });
    },
    cellStyle(row, column, rowIndex, columnIndex) {
      //根据报警级别显示颜色
      if (row.row[row.column.property] === this.t("tb_menu_Notopen")) {
        return "background-color:#ff0000;color:#fff";
      } else if (row.row[row.column.property] === this.t("tb_menu_Nodemand")) {
        return "background-color:#FFF800;";
      }
    },
    insertLockInfo() {
      if (this.modelId == null || this.modelId == "") {
        CNotification.openWarning(this.t("tb_menu_pc_modelfirst"));
        return;
      }
      this.editLockInfo.facId = this.facId;
      this.editLockInfo.eqpType = this.eqpType;
      this.editLockInfo.eqpModel = this.modelId;
      this.editLockInfo.eqpId = "";
      this.selectRow = null;
      this.showEdit = true;
    },
    removeEqpLockInfo(row) {
      let _this = this;
      this.$confirm(
        this.t("tb_menu_Confirmmodifypermission?"),
        this.t("notice"),
        {
          confirmButtonText: this.t("login_button_confirm"),
          cancelButtonText: this.t("a_cancel"),
          type: "warning",
        }
      ).then(() => {
        request({
          method: "get",
          url: DeleteEqpFuncManager,
          reqData: { eqpId: row.eqpId },
        }).then((res) => {
          CNotification.execSuccess();
          this.SearchModelLockInfo();
          this.SearchEqpLockInfo(this.modelRow);
        });
      });
    },
    editEqpLockInfo(row) {
      //获取最新开关配置项
      this.getSwitchConfigData();
      request({
        method: "get",
        url: GetEqpFunManager,
        reqData: {
          eqpType: this.eqpType,
          modelId: this.modelId,
          facId: this.facId,
        },
      }).then((res) => {
        if (res.data || res.data.length > 0) {
          this.editLockInfo.eqpType = row.eqpType;
          this.editLockInfo.eqpModel = row.modelId;
          this.editLockInfo.eqpId = row.eqpId;
          this.editLockInfo.facId = this.facId;
          this.editLockInfo.switchSettings.forEach((s) => {
            let eapFuncData = res.data.find((f) => f.SwitchId == s.switchId);
            if (eapFuncData) {
              s.switchValue = eapFuncData.SwitchValue;
            }
          });
          this.showEdit = true;
          return;
        }
        CNotification.openWarning(this.t("record_not_exists"));
      });
    },
    submitLockInfo() {
      let _this = this;
      this.$confirm(
        this.t("tb_menu_Confirmmodifypermission?"),
        this.t("notice"),
        {
          confirmButtonText: this.t("login_button_confirm"),
          cancelButtonText: this.t("a_cancel"),
          type: "warning",
        }
      ).then(() => {
        _this.submitLoading = true;
        request({
          method: "post",
          url: SaveEqpLockInfo,
          reqData: { saveData: this.editLockInfo },
        })
          .then((res) => {
            CNotification.openSuccess(this.t("tb_menu_Updatesuccessful"));
            _this.submitLoading = false;
            _this.showEdit = false;
            if (this.modelRow) {
              this.SearchEqpLockInfo(this.modelRow);
            }
          })
          .catch((e) => {
            _this.submitLoading = false;
          });
      });
    },
    //获取已设置指定开关的设备
    getSetEqpIds() {
      request({
        method: "get",
        url: GetSetEqpIds,
        reqData: { switchId: this.batchSaveData.switchId },
      }).then((res) => {
        this.batchSaveData.eqpIds = res.data;
      });
    },
    //查询设备和开关状态
    getSwitchAndEqp() {
      this.getAllEapInfo();
      this.getSetEqpIds();
    },
    //清空数据
    clearBatchData() {
      this.allEqpInfo = [];
      this.batchSaveData.eqpIds = [];
    },
    initComboEqpId(eqpType, eqpModel) {
      if (eqpModel) {
        let reqData = {
          eqpType: eqpType,
          eqpModel: eqpModel,
        };
        request({
          method: "get",
          url: GetAllEqpInfo,
          reqData,
        }).then((res) => {
          this.eqpIdList = res.data.records.map((m) => {
            return {
              id: m.EQP_ID,
              value: m.EQP_ID,
              label: m.EQP_ID,
            };
          });
        });
      } else {
        this.eqpIdList = [];
      }
    },
    //获取所有设备
    getAllEapInfo() {
      request({
        method: "get",
        url: GetAllEqpInfo,
        reqData: { eqpType: this.eqpType, eqpModel: this.modelId },
      }).then((res) => {
        res.data.records.forEach((item) => {
          this.allEqpInfo = res.data.records.map((m) => {
            return { label: m.EQP_ID, key: m.EQP_ID, value: m.EQP_ID };
          });
        });
      });
    },
  },
  mounted() {
    this.getSwitchConfigData();
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 360;
    };
  },
  watch: {
    eqpType: function () {
      this.$refs.eqpModel.initComboEqpModel(this.eqpType);
    },
    "batchSaveData.eqpType": function () {
      this.$refs.eqpModelDialog.initComboEqpModel(this.batchSaveData.eqpType);
    },
    modelId: function () {
      this.initComboEqpId(this.eqpType, this.modelId);
    },
  },
};
</script>

<style lang="scss" scoped>
.dashboard-container {
  color: var(--el-text-color-regular);
  background: var(--el-bg-color);
  .header {
    background: var(--el-border-color);
    font-size: 17px;
    text-align: center;
    height: 40px;
    line-height: 40px;
    border-radius: 8px 8px 0 0;
    margin-bottom: -4px;
  }
}
.vxe-table {
  color: var(--el-text-color-regular);
  background-color: var(--el-bg-color);
}
.vxe-table--header-wrapper,
.vxe-header--row,
.vxe-table--header {
  background-color: var(--el-bg-color);
}
.vxe-table .vxe-body--column:not(.col--ellipsis),
.vxe-table .vxe-footer--column:not(.col--ellipsis),
.vxe-table .vxe-header--column:not(.col--ellipsis) {
  padding: var(--table-column-padding);
}
.vxe-table .vxe-table--body-wrapper,
.vxe-table .vxe-table--footer-wrapper {
  background-color: var(--theme-table-header-bg);
}
.vxe-table .vxe-body--column,
.vxe-table .vxe-footer--column,
.vxe-table .vxe-header--column {
  color: var(--theme-table-header-color);
}
</style>
