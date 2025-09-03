<template>
  <el-container class="recipe-upload-container">
    <!-- 配方上传 -->
    <el-container class="recipe-upload-container">
      <el-aside class="recipe-upload-aside">
        <vxe-form
          class="recipe-upload-frm"
          :data="formDataRecipeUpload"
          title-align="center"
          title-width="108"
        >
          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('tb_eqp_type_kind')"
            :span="24"
          >
            <vxe-select
              class="content-input"
              v-model="formDataRecipeUpload.EqpType"
              :placeholder="t('please_choose')"
              @change="eqpTypeChangedEvent"
            >
              <vxe-option
                v-for="eqpType in eqpTypeList"
                :key="eqpType.value"
                :value="eqpType.value"
                :label="eqpType.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('tb_model_id')"
            :span="24"
          >
            <vxe-select
              class="content-input"
              v-model="formDataRecipeUpload.ModelId"
              :placeholder="t('please_choose')"
              @change="modelIdChangedEvent"
            >
              <vxe-option
                v-for="modelId in modelIdList"
                :key="modelId.value"
                :value="modelId.value"
                :label="modelId.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('tb_wafer_history_eqpId')"
            :span="24"
          >
            <vxe-select
              class="content-input"
              v-model="formDataRecipeUpload.EqpId"
              :placeholder="t('please_choose')"
            >
              <vxe-option
                v-for="eqpId in eqpIdList"
                :key="eqpId.value"
                :value="eqpId.value"
                :label="eqpId.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('frm_item_recipe_upload_recipeType')"
            :span="24"
          >
            <vxe-select
              class="content-input"
              v-model="formDataRecipeUpload.RecipeType"
              :placeholder="t('please_choose')"
              @change="recipeTypeChangedEvent"
            >
              <vxe-option
                v-for="recipeType in recipeTypeList"
                :key="recipeType.value"
                :value="recipeType.value"
                :label="recipeType.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>

          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('tb_recipealias_defaultFlag')"
            field="MacRecipe"
            :span="24"
          >
            <vxe-pulldown ref="xDown4" transfer>
              <template #default>
                <vxe-textarea
                  suffix-icon="fa fa-search"
                  size="mini"
                  style="width: 145px"
                  @keyup="keyupEvent2"
                  v-model="formDataRecipeUpload.MacRecipe"
                  :placeholder="t('tb_menu_pe_macrecipe')"
                  @focus="focusEvent4"
                ></vxe-textarea>
              </template>
              <template #dropdown>
                <div class="my-dropdown4">
                  <vxe-grid
                    border
                    highlight-hover-row
                    auto-resize
                    height="auto"
                    :loading="loading4"
                    :pager-config="tablePage4"
                    :data="tableList"
                    :columns="tableColumn4"
                    @cell-click="cellClickEvent4"
                    @page-change="pageChangeEvent4"
                  >
                  </vxe-grid>
                </div>
              </template>
            </vxe-pulldown>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('tb_recipealias_enumVal')"
            field="MesRecipe"
          >
            <template v-slot>
              <vxe-textarea
                class="content-input"
                v-model="formDataRecipeUpload.MesRecipe"
                :placeholder="t('tb_recipealias_enumVal')"
                :disabled="!mesRecipeAlias"
              ></vxe-textarea>
            </template>
          </vxe-form-item>

          <vxe-form-item
            class="vxe-frm-item-narrow"
            :title="t('frm_item_recipe_upload_subOrSup')"
            field="SubOrSup"
          >
            <template v-slot>
              <vxe-radio-group
                v-model="formDataRecipeUpload.SubOrSup"
                :disabled="!modelOnly"
              >
                <vxe-radio-button
                  label="Sub"
                  :content="t('tb_menu_subroutine1')"
                ></vxe-radio-button>
                <vxe-radio-button
                  label="Sup"
                  :content="t('tb_menu_parentprogram')"
                ></vxe-radio-button>
              </vxe-radio-group>
            </template>
          </vxe-form-item>
        </vxe-form>
        <!--DB专属-->
        <!--          <vxe-form-item class="vxe-frm-item">-->
        <!--            <template v-slot>-->
        <!--              <vxe-button class="recipe-upload-btn" type="button" status="primary"-->
        <!--                          :content="$t('frm_item_btn_view_recipe')" :hidden="!btnViewRecipe"-->
        <!--                          @click="viewRecipeIds"></vxe-button>-->
        <!--            </template>-->
        <!--          </vxe-form-item>-->
        <vxe-form
          class="demo-shadow"
          style="
            box-shadow: rgba(0, 0, 0, 0.12) 10px 0px 4px,
              rgba(0, 0, 0, 0.04) -10px 0px 6px;
          "
        >
          <div>
            <vxe-form-item
              class="vxe-frm-item-narrow"
              :title="t('frm_DBOnly')"
            ></vxe-form-item>
            <vxe-form-item
              class="vxe-frm-item-narrow"
              :title="t('tb_strip_sum_lotId')"
              field="LotId"
              :span="24"
            >
              <template v-slot>
                <vxe-input
                  class="content-input"
                  v-model="formDataRecipeUpload.lotId"
                  :placeholder="t('tb_strip_sum_lotId')"
                  :disabled="!dieBondOnly"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-frm-item-narrow"
              :title="t('frm_item_recipe_upload_renewSpec')"
              field="RenewSpec"
              :span="24"
            >
              <vxe-select
                class="content-input"
                v-model="formDataRecipeUpload.RenewSpec"
                placeholder="ALL"
                :disabled="!dieBondOnly"
              >
                <vxe-option
                  v-for="renewSpec in renewSpecList"
                  :key="renewSpec.value"
                  :value="renewSpec.value"
                  :label="renewSpec.label"
                ></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-frm-item-narrow"
              :title="t('frm_item_recipe_upload_fnloc')"
              field="FnLoc"
              :span="24"
            >
              <vxe-select
                class="content-input"
                v-model="formDataRecipeUpload.FnLoc"
                placeholder="ALL"
                :disabled="!dieBondOnly"
              >
                <vxe-option
                  v-for="fnLoc in fnlocList"
                  :key="fnLoc.value"
                  :value="fnLoc.value"
                  :label="fnLoc.label"
                ></vxe-option>
              </vxe-select>
            </vxe-form-item>
          </div>
        </vxe-form>
        <!--上传-->

        <vxe-form>
          <vxe-form-item class="vxe-frm-item">
            <template v-slot>
              <vxe-button
                class="recipe-upload-btn"
                type="button"
                status="primary"
                :content="'上传'"
                @click="uploadRecipe"
              ></vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-aside>
      <el-main class="recipe-upload-main">
        <div class="box">
          <template v-if="ParamCardList && ParamCardList.length">
            <param-card
              class="item"
              v-for="(item, index) in ParamCardList"
              :info="item"
              :spec="item"
              :key="index"
            >
            </param-card>
          </template>
          <template v-else>
            <param-card class="item"> </param-card>
          </template>
        </div>
      </el-main>
    </el-container>
  </el-container>
</template>

<script>
import paramCard from "../component/select/ParamCard.vue";
import CNotification from "@/widgets/__notification/index.js";
import { Hooks, Utils } from "@lcp/xrenderer";
import { ElMessageBox } from "element-plus";
import {
  GetAllEqpModel,
  GetEnumDefValFull,
  GetEQPListByModel,
  GetEQPTypeList,
  GetRecipeAliasInfo,
  GetRecipeDraftList,
  GetRecipeListAction,
  InitComboProdType,
  SaveMdmRecipeIdAlias,
  UploadRecipeAction,
} from "@/pages/api.js";

const { I18n } = Hooks;
const { request, Auth } = Utils;
export default {
  name: "recipeUpload",
  components: {
    paramCard,
  },
  data() {
    return {
      tableColumn4: [{ field: "PPID", title: "PPID" }],
      tableData4: [],
      tableList: [],
      loading4: false,
      tablePage4: {
        total: 0,
        currentPage: 1,
        pageSize: 10,
      },
      showMdmRecipeIdLias: false,
      eqpTypeList: [],
      modelIdList: [],
      eqpIdList: [],
      recipeTypeList: [], // [{value:'P',label:'P'},{value:'E',label:'E'}],
      renewSpecList: [
        { value: "True", label: this.t("update") },
        { value: "False", label: this.t("tb_menu_noupdate") },
      ],
      fnlocList: [
        { value: "P", label: this.t("tb_menu_plane") },
        { value: "D", label: this.t("tb_menu_stack") },
        { value: "O", label: this.t("tb_menu_Epitaxy") },
      ],
      formDataRecipeUpload: {
        EqpType: "",
        ModelId: "",
        EqpId: "", // EqpId: 'D1500-0470',
        RecipeType: "",
        lotId: "", // lotId: 'BVE2020M001.001',
        StripId: "", // StripId: 'BVE2020M001.001-02',
        Rows: "11",
        Columns: "33",
        Block: "1",
        // ???
        // MarkType:'',
        MacRecipe: "",
        MesRecipe: "",
        SubOrSup: "Sub",
        RenewSpec: "False",
        FnLoc: "P",
      },
      radioALL: false,
      btnViewRecipe: false,
      mesRecipeAlias: false,
      modelOnly: false,
      dieBondOnly: false,
      modelList: [], //"AD8312PLUS","AD830","AD838","HX2100TRI","HX2100TW","HX3100SP2","HX3600A"
      ParamFormData: {
        PARA_NAME: "DefaultName",
        CURR_VAL: 19,
        PARA_MODE: "Exact",
        LOWER_LIMIT: 17,
        UPPER_LIMIT: 23,
        UNIT_PROPORTION: 0.01,
        PARA_UNITS: "mm",
        TARGET: 20,
        IS_RESULT: "",
        PARA_ID: "",
        MODEL_ID: "",
        RECIPE_ID: "",
      },
      ParamCardList: [],
      mdmRecipeIdLiasData: [],
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      aliasTableHeight: window.innerHeight - 588,
      modalHeight: 600,
    };
  },
  created() {
    this.$nextTick(() => {
      this.initComboModelList();
      this.getProdTypeList();
      this.getEQPTypeList();
    });
  },
  methods: {
    initComboModelList() {
      request({
        method: "get",
        url: GetEnumDefValFull,
        reqData: {
          enumId: "MODEL_LIST",
          start: 0,
          slen: 100,
        },
      }).then((res) => {
        if (!res.data.IsOk) {
          CNotification.openWarning(res.data.Msg);
          return;
        }
        this.modelList = res.data.list.map((item) => {
          return item.ENUM_VAL;
        });
      });
    },
    keyupEvent2({ value, $event }) {
      this.tableList = value
        ? this.tableData4.filter((item) => item.PPID.indexOf(value) > -1)
        : this.tableData4;
    },
    getProdTypeList() {
      this.recipeTypeList = [];
      request({
        method: "get",
        url: InitComboProdType,
      })
        .then((result) => {
          if (result) {
            if (result.data.IsOk === true) {
              result.data.records.forEach((item) => {
                this.recipeTypeList.push({
                  value: item.ENUM_VAL,
                  label: item.ENUM_VAL,
                });
              });
            }
          }
        })
        .catch(function (error) {
          CNotification.openFailed(error);
        });
    },
    getEQPTypeList() {
      this.eqpTypeList = [];
      //this.eqpTypeList.push({value:'',label:'ALL'})
      request({
        method: "get",
        url: GetEQPTypeList,
      }).then((res) => {
        if (res.code == "2000" && res.msg == "success.") {
          //排除非SECS设备
          const nonSecsArr = ["OVEN(SMT)", "DB_Plasma", "PMC", "OVEN"];
          const newArr = res.data.filter((item) => {
            return !nonSecsArr.includes(item.EQP_TYPE);
          });
          this.eqpTypeList = newArr.map((item) => {
            return { value: item.EQP_TYPE, label: item.EQP_TYPE };
          });
        }
      });
    },
    getEqpModelID() {
      this.modelIdList = [];
      //this.modelIdList.push({value:'',label:'ALL'})
      request({
        method: "get",
        url: GetAllEqpModel,
        reqData: {
          eqpType: this.formDataRecipeUpload.EqpType,
        },
      })
        .then((result) => {
          if (result) {
            result.data.records.forEach((item) => {
              this.modelIdList.push({
                value: item.MODEL_ID,
                label: item.MODEL_ID,
              });
            });
          }
        })
        .catch(function (error) {
          CNotification.openFailed(error);
        });
    },
    getEQPListByModel() {
      this.eqpIdList = [];
      //this.eqpIdList.push({value:'',label:'ALL'})
      request({
        method: "get",
        url: GetEQPListByModel,
        reqData: {
          eqpType: this.formDataRecipeUpload.EqpType,
          modelId: this.formDataRecipeUpload.ModelId,
        },
      })
        .then((result) => {
          if (result) {
            result.data.forEach((item) => {
              this.eqpIdList.push({ value: item.EQP_ID, label: item.EQP_ID });
            });
          }
        })
        .catch(function (error) {
          CNotification.openFailed(error);
        });
    },
    eqpTypeChangedEvent() {
      this.getEqpModelID();
      this.formDataRecipeUpload.ModelId = "";
      this.formDataRecipeUpload.EqpId = "";
    },
    modelIdChangedEvent() {
      this.getEQPListByModel();
      this.formDataRecipeUpload.EqpId = "";
      this.formDataRecipeUpload.RecipeType = "";
      this.formDataRecipeUpload.MacRecipe = "";
      if (
        !(
          this.formDataRecipeUpload.ModelId === undefined ||
          this.formDataRecipeUpload.ModelId == null ||
          this.formDataRecipeUpload.ModelId === ""
        )
      ) {
        let modelIdStr = this.formDataRecipeUpload.ModelId;

        if ("DFD6362" === modelIdStr) {
          this.formDataRecipeUpload.MesRecipe = "";
          this.mesRecipeAlias = true;
          this.btnViewRecipe = true;
        } else {
          this.formDataRecipeUpload.MesRecipe = this.t("tb_menu_machine");
          this.mesRecipeAlias = false;
          this.btnViewRecipe = false;
        }
        if (this.modelList.indexOf(modelIdStr) > -1) {
          this.modelOnly = true;
          this.formDataRecipeUpload.SubOrSup = "Sub";
        } else {
          this.formDataRecipeUpload.SubOrSup = "Sup";
        }

        if (
          this.formDataRecipeUpload.RecipeType === "P" &&
          ("ESEC2100" === modelIdStr || "AD8312PLUS" === modelIdStr)
        ) {
          this.dieBondOnly = true;
        } else {
          this.dieBondOnly = false;
          this.formDataRecipeUpload.lotId = "";
          this.formDataRecipeUpload.RenewSpec = "False";
          this.formDataRecipeUpload.FnLoc = "O";
        }
      }
    },
    recipeTypeChangedEvent() {
      if (
        !(
          this.formDataRecipeUpload.ModelId === undefined ||
          this.formDataRecipeUpload.ModelId == null ||
          this.formDataRecipeUpload.ModelId === ""
        )
      ) {
        let modelIdStr = this.formDataRecipeUpload.ModelId;
        if (
          this.formDataRecipeUpload.RecipeType === "P" &&
          ("ESEC2100" === modelIdStr || "AD8312PLUS" === modelIdStr)
        ) {
          this.dieBondOnly = true;
        } else {
          this.dieBondOnly = false;
          this.formDataRecipeUpload.lotId = "";
          this.formDataRecipeUpload.RenewSpec = "False";
          this.formDataRecipeUpload.FnLoc = "O";
        }
      }
    },
    viewRecipeIds() {
      this.showMdmRecipeIdLias = true;
    },
    uploadRecipe() {
      if (
        this.formDataRecipeUpload.EqpType === undefined ||
        this.formDataRecipeUpload.EqpType == null ||
        this.formDataRecipeUpload.EqpType === ""
      ) {
        CNotification.openWarning(this.t("alert_recipe_upload_001")); //"请选择查询的设备类型"
        return;
      }
      if (
        this.formDataRecipeUpload.ModelId === undefined ||
        this.formDataRecipeUpload.ModelId == null ||
        this.formDataRecipeUpload.ModelId === ""
      ) {
        CNotification.openWarning(this.t("alert_recipe_download_002")); //"请选择查询的设备型号"
        return;
      }
      if (
        this.formDataRecipeUpload.EqpId === undefined ||
        this.formDataRecipeUpload.EqpId == null ||
        this.formDataRecipeUpload.EqpId === ""
      ) {
        CNotification.openWarning(this.t("alert_recipe_download_003")); //"请选择查询的设备名称"
        return;
      }
      if (
        this.formDataRecipeUpload.RecipeType === undefined ||
        this.formDataRecipeUpload.RecipeType == null ||
        this.formDataRecipeUpload.RecipeType === ""
      ) {
        CNotification.openWarning(this.t("alert_recipe_upload_004")); //"请选择查询的配方型号"
        return;
      }
      if (
        this.formDataRecipeUpload.MacRecipe === undefined ||
        this.formDataRecipeUpload.MacRecipe == null ||
        this.formDataRecipeUpload.MacRecipe === ""
      ) {
        CNotification.openWarning(this.t("alert_recipe_upload_005")); //"请输入要上传的机台配方编号"
        return;
      }
      if (
        "DFD6362" === this.formDataRecipeUpload.ModelId &&
        (this.formDataRecipeUpload.MesRecipe === undefined ||
          this.formDataRecipeUpload.MacRecipe == null ||
          this.formDataRecipeUpload.MacRecipe === "")
      ) {
        CNotification.openWarning(this.t("alert_recipe_upload_006")); //"请输入要上传的MES配方编号"
        return;
      }
      //关于recipe名称
      new Promise((resolve, reject) => {
        if ("DFD6362" === this.formDataRecipeUpload.ModelId) {
          request({
            method: "get",
            url: GetRecipeAliasInfo,
            reqData: {
              enumVal: this.formDataRecipeUpload.MesRecipe,
            },
          })
            .then((result) => {
              if (this.$utils.toArray(result.data.list).length > 0) {
                let recipeInDB;
                if (this.formDataRecipeUpload.MacRecipe.indexOf("\\") > -1) {
                  recipeInDB =
                    this.formDataRecipeUpload.MacRecipe.substring(
                      0,
                      this.formDataRecipeUpload.MacRecipe.indexOf("\\") + 1
                    ) + this.formDataRecipeUpload.MesRecipe;
                } else {
                  recipeInDB = this.formDataRecipeUpload.MacRecipe;
                }
                if (
                  this.$utils.toArray(result.data.list)[0].ENUM_VAL_DESC !=
                  recipeInDB
                ) {
                  reject("fail");
                } else {
                  resolve("success");
                }
              } else {
                resolve("success");
              }
            })
            .catch(function (error) {
              reject(error);
            });
        } else {
          resolve("success");
        }
      }).then(
        (resolve) => {
          if (this.modelList.indexOf(this.formDataRecipeUpload.ModelId) > -1) {
            this.uploadRecipeByEqp();
          } else {
            this.uploadRecipeByModel();
          }
        },
        (reject) => {
          CNotification.openWarning(this.t("alert_recipe_upload_007")); //"之前维护的Mes程序名对应机台名称与本次不同!\r\n上传维护的机台名称是：" + macRecipeId"
        }
      );
    },
    uploadRecipeByEqp() {
      request({
        method: "post",
        url: GetRecipeDraftList,
        reqData: {
          EQP_ID: "ALL",
          MODEL_ID: this.formDataRecipeUpload.ModelId,
          PROD_TYPE: this.formDataRecipeUpload.RecipeType,
          RECIPE_ID:
            this.formDataRecipeUpload.ModelId === "DFD6362"
              ? this.formDataRecipeUpload.MesRecipe.trim()
              : this.formDataRecipeUpload.MacRecipe.trim(),
        },
      })
        .then((result) => {
          if (result) {
            if (result.data.IsOk === true) {
              //1.判断是否有母程序为审核状态
              if (result.data.list.length > 0) {
                let recipeDraft = result.data.list[0];
                let recipeState = recipeDraft.RECIPE_STATE;
                if (
                  recipeState != "Y" &&
                  this.formDataRecipeUpload.SubOrSup === "Sub"
                ) {
                  CNotification.openWarning(this.t("alert_recipe_upload_009")); //"最新版本的母程序审核未通过,不可上传子程序!\r\n如需上传,需将此程序审核通过,母程序状态：" + recipeDraft.RECIPE_STATE+",版本："+recipeDraft.RECIPE_VER
                  return;
                }
                if (
                  recipeState != "N" &&
                  recipeState != "Y" &&
                  this.formDataRecipeUpload.SubOrSup === "Sup"
                ) {
                  CNotification.openWarning(this.t("alert_recipe_upload_010")); //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
                  return;
                }
                if (this.formDataRecipeUpload.SubOrSup === "Sup") {
                  ElMessageBox.confirm(this.t("alert_recipe_upload_011")).then(
                    (type) => {
                      //'母程序已审核通过，继续上传，可能会影响其它机台正常改机，确定上传吗？'
                      if (type === "confirm") {
                        ElMessageBox.confirm(
                          this.t("alert_recipe_upload_012")
                        ).then((type) => {
                          //'再次警告：继续上传，可能会影响其它机台正常改机，确定上传吗？'
                          if (type === "confirm") {
                            ElMessageBox.confirm(
                              this.t("alert_recipe_upload_013")
                            ).then((type) => {
                              //'最终警告：确定上传吗？'
                              if (type === "confirm") {
                                this.uploadRecipeAction();
                              }
                            });
                          }
                        });
                      }
                    }
                  );
                } else {
                  ElMessageBox.confirm(this.t("alert_recipe_upload_017")).then(
                    (type) => {
                      //'确认上传程序操作'
                      if (type === "confirm") {
                        this.uploadRecipeAction();
                      }
                    }
                  );
                }
              }
            } else {
              if (this.formDataRecipeUpload.SubOrSup === "Sub") {
                CNotification.openWarning(this.t("alert_recipe_upload_008")); //"母程序未上传过,不可上传子程序!\r\n请先上传母程序"
              } else {
                ElMessageBox.confirm(this.t("alert_recipe_upload_017")).then(
                  (type) => {
                    //'确认上传程序操作'
                    if (type === "confirm") {
                      this.uploadRecipeAction();
                    }
                  }
                );
              }
            }
          }
        })
        .catch((error) => {
          CNotification.openFailed(error);
          return;
        });
    },
    uploadRecipeByModel() {
      request({
        method: "post",
        url: GetRecipeDraftList,
        reqData: {
          EQP_ID: "ALL",
          MODEL_ID: this.formDataRecipeUpload.ModelId,
          PROD_TYPE: this.formDataRecipeUpload.RecipeType,
          RECIPE_ID:
            this.formDataRecipeUpload.ModelId == "DFD6362"
              ? this.formDataRecipeUpload.MesRecipe.trim()
              : this.formDataRecipeUpload.MacRecipe.trim(),
        },
      })
        .then((result) => {
          let recipeDraftList = result.data.list;
          if (recipeDraftList && recipeDraftList.length > 0) {
            let recipeDraft = recipeDraftList[0];
            let recipeState = recipeDraft.RECIPE_STATE;
            if (recipeState != "N" && recipeState != "Y") {
              CNotification.openWarning(this.t("alert_recipe_upload_010")); //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
            } else {
              ElMessageBox.confirm(this.t("alert_recipe_upload_017")).then(
                (type) => {
                  //'确认上传程序操作'
                  if (type === "confirm") {
                    this.uploadRecipeAction();
                  }
                }
              );
            }
          } else {
            ElMessageBox.confirm(this.t("alert_recipe_upload_017")).then(
              (type) => {
                //'确认上传程序操作'
                if (type === "confirm") {
                  this.uploadRecipeAction();
                }
              }
            );
          }
        })
        .catch((error) => {
          CNotification.openWarning(error);
        });
    },
    //上传测试用
    uploadRecipeAction() {
      request({
        method: "post",
        url: UploadRecipeAction,
        reqData: {
          EQP_ID: this.formDataRecipeUpload.EqpId,
          RECIPE_ID: this.formDataRecipeUpload.MacRecipe,
          PROD_TYPE: this.formDataRecipeUpload.RecipeType,
          UPDATE_SPEC: this.formDataRecipeUpload.RenewSpec,
          DIE_STYLE: this.formDataRecipeUpload.FnLoc,
          RECIPE_ID_MES: this.formDataRecipeUpload.MesRecipe,
          UPLOAD_MOTHER_RECIPE:
            this.formDataRecipeUpload.SubOrSup === "Sup" ? "true" : "false",
          MODEL_ID: this.formDataRecipeUpload.ModelId,
        },
      })
        .then((result) => {
          if (!result.data.IsOk) {
            let errorMsg = result.data.Msg || "配方上传失败";
            CNotification.openWarning(errorMsg);
            return;
          }
          this.ParamCardList = Array.from(
            result.data.ParaMap?.listInfo?.ParaList || []
          );
          this.$notify({
            type: "success",
            message: "配方上传成功",
          });
        })
        .catch(function (error) {
          console.log(error);
          return;
        });
    },
    //上传测试用
    saveRecipeParaSpec() {
      // alert('003')
      // Todo 保存操作  20210106
    },
    mdmRecipeIdAliasQuery() {
      request({
        method: "get",
        url: GetRecipeAliasInfo,
        reqData: {
          enumVal: "",
        },
      })
        .then((result) => {
          if (!result.data.IsOk) {
            CNotification.openWarning(result.data.Msg);
            return;
          }
          this.mdmRecipeIdLiasData = result.data.list;
        })
        .catch(function (error) {
          CNotification.openFailed(error);
          return;
        });
    },
    editRowEvent(row) {
      this.$refs.xTable.setActiveRow(row);
    },
    saveRowEvent(row) {
      new Promise((resolve, reject) => {
        if (row.ENUM_VAL.length > 0 && row.ENUM_VAL_DESC.length > 0) {
          if (row.ENUM_VAL_DESC.indexOf("\\") > -1) {
            if (
              row.ENUM_VAL_DESC.substring(
                row.ENUM_VAL_DESC.indexOf("\\") + 1
              ) == row.ENUM_VAL
            ) {
              resolve("Y");
            } else {
              CNotification.openWarning(this.t("alert_recipe_upload_019")); //"MES配方与配方路径不匹配，请检查后修改！"
              reject("N");
            }
          } else {
            if (row.ENUM_VAL_DESC == row.ENUM_VAL) {
              resolve("Y");
            } else {
              CNotification.openWarning(this.t("alert_recipe_upload_019")); //"MES配方与配方路径不匹配，请检查后修改！"
              reject("N");
            }
          }
        } else {
          CNotification.openWarning(this.t("alert_recipe_upload_018")); //"MES配方或配方路径，不能为空"
          reject("N");
        }
      }).then((resolve) => {
        this.$refs.xTable.clearActived().then(() => {
          this.loading = true;
          request({
            method: "post",
            url: SaveMdmRecipeIdAlias,
            reqData: {
              eapEnumdef: row,
            },
          })
            .then((result) => {
              if (result) {
                if (result.data.IsOk == true) {
                  CNotification.execSuccess();
                  this.mdmRecipeIdAliasQuery();
                } else if (result.data.IsOk == false) {
                  CNotification.openFailed(result.data.Msg);
                }
                this.loading = false;
              }
            })
            .catch(function (error) {
              CNotification.openFailed(error);
              this.loading = false;
            });
        });
      });
    },
    cancelRowEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        // 还原行数据
        xTable.revertData(row);
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.mdmRecipeIdAliasQuery();
    },
    focusEvent4() {
      if (
        this.formDataRecipeUpload.EqpId == "" ||
        this.formDataRecipeUpload.EqpId == null
      ) {
        CNotification.openWarning(this.t("please_choose_epq_id"));
      }

      if (
        this.formDataRecipeUpload.ModelId != "HX3100SP2" &&
        this.formDataRecipeUpload.ModelId != "EAGLE_AERO"
      ) {
        console.log(this.formDataRecipeUpload.ModelId);
      } else {
        let currentPage = this.tablePage4.currentPage;
        let pageSize = this.tablePage4.pageSize;
        let pageStart = (currentPage - 1) * pageSize;
        let pageEnd = pageStart + pageSize;
        request({
          method: "post",
          url: GetRecipeListAction,
          reqData: {
            EQP_ID: this.formDataRecipeUpload.EqpId,
            PROD_TYPE: this.formDataRecipeUpload.RecipeType,
            DOWN_EQP_ID: this.formDataRecipeUpload.EqpId,
          },
        }).then((res) => {
          if (!res.data.IsOk) {
            CNotification.openWarning(res.data.Msg);
            return;
          }
          this.tableData4 = res.data.Msg;
          this.tableList = this.tableData4.slice(pageStart, pageEnd);
          this.tablePage4.total = res.data.Msg.length;
        });
        this.$refs.xDown4.showPanel();
      }
    },
    cellClickEvent4({ row }) {
      this.formDataRecipeUpload.MacRecipe = row["PPID"];
      this.$refs.xDown4.hidePanel();
    },
    pageChangeEvent4({ currentPage, pageSize }) {
      this.tablePage4.currentPage = currentPage;
      this.tablePage4.pageSize = pageSize;
      this.focusEvent4();
    },
  },
  setup() {
    const { t } = I18n.useTranslate();
    // let a=t("Location")
    return { t };
  },
  mounted() {
    const that = this;
    window.onresize = () => {
      return (() => {
        window.screenHeight = document.body.clientHeight;
        that.screenHeight = window.screenHeight;
        this.aliasTableHeight = window.innerHeight - 588;
      })();
    };
  },
};
</script>

<style scoped>
.recipe-upload-container .recipe-upload-main {
  padding: 1px 20px 5px 20px !important;
  background-color: #1f2d3d;
  height: 87vh;
}

.recipe-upload-container .recipe-upload-aside {
  width: 288px !important;
  /*background-color: #99a9bf;*/
  height: 87vh;
}

.recipe-upload-container .recipe-upload-container-sub {
  height: 87vh;
}

.recipe-upload-container .recipe-upload-footer {
  height: 6vh !important;
  background-color: red;
}

.recipe-upload-container .vxe-frm-item {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-upload-container .vxe-frm-item-narrow {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-upload-container
  .recipe-upload-aside
  .vxe-frm-item-narrow
  .content-input {
  width: 143px !important;
}

.recipe-upload-container .vxe-frm-item-wide {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-upload-container
  .recipe-upload-aside
  .vxe-frm-item-wide
  .content-input {
  width: 270px !important;
}

.recipe-upload-container .vxe-frm-item-middle {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-upload-container
  .recipe-upload-aside
  .vxe-frm-item-middle
  .content-input {
  width: 220px !important;
}

.recipe-upload-container .recipe-upload-aside .rowRowHeight {
  height: 45px !important;
}

.recipe-upload-container .recipe-upload-main .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
}

.recipe-upload-container .vxe-frm-item-wide >>> .vxe-input--inner {
  /*color: #606266;*/
  /*background-color: #f3f3f3;*/
}

.recipe-upload-container .vxe-frm-item-narrow >>> .vxe-input--inner {
  /*color: #606266;*/
  /*background-color: #f3f3f3;*/
}

.recipe-upload-container .vxe-frm-item-middle >>> .vxe-input--inner {
  /*color: #606266;*/
  /*background-color: #f3f3f3;*/
}

.recipe-upload-container .recipe-upload-footer .recipe-upload-btn {
  width: 114px !important;
}

.recipe-upload-container .recipe-upload-footer .aside-btn-row .vxe-frm-item {
  padding: 0.5em 0.8em 0.5em 0.2em !important;
}

.recipe-upload-container .recipe-upload-aside .recipe-upload-frm {
  height: auto;
}

.recipe-upload-container .recipe-upload-footer {
  padding: 0px !important;
}

.recipe-upload-container .recipe-upload-footer .recipe-upload-frm {
  height: 100% !important;
}

.my-dropdown4 {
  width: 450px;
  height: 400px;
  background-color: #fff;
  box-shadow: 0 0 6px 2px rgba(0, 0, 0, 0.1);
}

.box {
  /*height: 100%;*/
  /*width:100%;*/
  /*display: flex;*/
  /*!*flex-direction: row;*!*/
  /*flex-wrap: wrap;*/
  /*justify-content: space-between;;*/
  /*align-items: center;*/
  /*align-content: center;*/
  /*background-color: transparent;*/
  /*!*margin-left: -5px;*!*/
  display: flex;
  flex-wrap: wrap;
}

.item {
  /*width: 20px;*/
  /*height: 30px;*/
  /*background-color: red;*/
  margin: 8px 4px 0px 4px;
  align-self: center;
}
</style>
