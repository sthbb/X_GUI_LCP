<template>
  <div
    style="
      margin: 0 0px 0 10px;
      min-height: 620px;
      height: 620px;
      text-align: center;
      display: flex;
    "
  >
    <!--    <vxe-modal v-model="recipeApproveConfirmIsShow" id="myModal6" width="1680" height="720" min-width="1680"-->
    <!--      min-height="720" size="medium" resize storage transfer>-->
    <el-row v-model="recipeApproveConfirmIsShow">
      <template #title>
        <span v-text="recipeDraftData.RECIPE_ID"></span>
      </template>
      <template v-slot>
        <el-container class="recipe-approve-confirm-container">
          <el-aside class="recipe-approve-confirm-aside">
            <el-scrollbar class="recipe-approve-confirm-scrollbar">
              <el-tabs
                v-model="activeName1"
                type="border-card"
                class="recipe-approve-confirm-tabs"
              >
                <el-tab-pane :label="t('frm_item_recipe_info')" name="first">
                  <vxe-form
                    class="recipe-approve-confirm-frm"
                    :data="recipeDraftData"
                    title-align="center"
                    title-width="108"
                  >
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_upload_modelId')"
                    >
                      <el-tooltip
                        class="item"
                        effect="light"
                        :content="recipeDraftData.MODEL_ID"
                        placement="right"
                      >
                        <vxe-input
                          v-model="recipeDraftData.MODEL_ID"
                          :placeholder="
                            t('frm_item_recipe_approve_placeholder_txt')
                          "
                          disabled
                        ></vxe-input>
                      </el-tooltip>
                    </vxe-form-item>
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_upload_eqpId')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.EQP_ID"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_download_prodType')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.PROD_TYPE"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_download_recipeIds')"
                    >
                      <el-tooltip
                        class="item"
                        effect="light"
                        :content="recipeDraftData.RECIPE_ID"
                        placement="right"
                      >
                        <vxe-input
                          v-model="recipeDraftData.RECIPE_ID"
                          :placeholder="
                            t('frm_item_recipe_approve_placeholder_txt')
                          "
                          disabled
                        ></vxe-input>
                      </el-tooltip>
                    </vxe-form-item>
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_download_recipeState')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.RECIPE_STATE"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_download_recipeVer')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.RECIPE_VER"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>
                    <!--                    <vxe-form-item v-show="approveButtonIsShow" class="vxe-frm-item-narrow"-->
                    <!--                                   :title="t('frm_item_recipe_approve_btn_approve_info')">-->
                    <!--                      <vxe-input v-model="recipeDraftData.REMARK"></vxe-input>-->
                    <!--                    </vxe-form-item>-->
                    <!--                    <vxe-form-item v-show="approveButtonIsShow" class="vxe-frm-item-narrow"-->
                    <!--                                   :title="t('frm_item_recipe_approve_btn_approve')">-->
                    <!--                      <vxe-button class="recipe-approve-confirm-btn" status="primary" :content="approveButtonStatus"-->
                    <!--                                  @click="approveAction"></vxe-button>-->
                    <!--                    </vxe-form-item>-->
                    <!--                    <vxe-form-item v-show="approveButtonIsShow" class="vxe-frm-item-narrow"-->
                    <!--                                   :title="t('frm_item_recipe_approve_btn_approve')">-->
                    <!--                      <vxe-button class="recipe-approve-confirm-btn" status="danger" content="拒绝"-->
                    <!--                                  @click="rejectApproveAction"></vxe-button>-->
                    <!--                    </vxe-form-item>-->
                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeByoffUser')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.BYOFF_APPROVE_USER"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeByoffTime')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.BYOFF_APPROVE_TIME"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeFirstUser')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.F_APPROVE_USER"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeFirstTime')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.F_APPROVE_TIME"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeFirstRemark')"
                    >
                      <el-tooltip
                        class="item"
                        effect="light"
                        :content="recipeDraftData.F_APPROVE_DESC"
                        placement="right"
                      >
                        <vxe-input
                          v-model="recipeDraftData.F_APPROVE_DESC"
                          :placeholder="
                            t('frm_item_recipe_approve_placeholder_txt')
                          "
                          disabled
                        ></vxe-input>
                      </el-tooltip>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeSecondUser')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.S_APPROVE_USER"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeSecondTime')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.S_APPROVE_TIME"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeSecondRemark')"
                    >
                      <el-tooltip
                        class="item"
                        effect="light"
                        :content="recipeDraftData.S_APPROVE_DESC"
                        placement="right"
                      >
                        <vxe-input
                          v-model="recipeDraftData.S_APPROVE_DESC"
                          :placeholder="
                            t('frm_item_recipe_approve_placeholder_txt')
                          "
                          disabled
                        ></vxe-input>
                      </el-tooltip>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeThirdUser')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.T_APPROVE_USER"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeThirdTime')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.T_APPROVE_TIME"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_approve_recipeThirdRemark')"
                    >
                      <el-tooltip
                        class="item"
                        effect="light"
                        :content="recipeDraftData.T_APPROVE_DESC"
                        placement="right"
                      >
                        <vxe-input
                          v-model="recipeDraftData.T_APPROVE_DESC"
                          :placeholder="
                            t('frm_item_recipe_approve_placeholder_txt')
                          "
                          disabled
                        ></vxe-input>
                      </el-tooltip>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_download_updateUser')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.UPDATE_USER"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>

                    <vxe-form-item
                      class="vxe-frm-item-narrow"
                      :title="t('frm_item_recipe_download_updateTime')"
                    >
                      <vxe-input
                        v-model="recipeDraftData.UPDATE_TIME"
                        :placeholder="
                          t('frm_item_recipe_approve_placeholder_txt')
                        "
                        disabled
                      ></vxe-input>
                    </vxe-form-item>
                  </vxe-form>
                </el-tab-pane>
              </el-tabs>
            </el-scrollbar>
          </el-aside>

          <el-container class="recipe-approve-confirm-container-main">
            <el-scrollbar class="recipe-approve-confirm-scrollbar">
              <el-header class="recipe-approve-confirm-container-header">
                <el-tabs
                  v-model="activeName2"
                  type="border-card"
                  @tab-click="handleClick"
                >
                  <el-tab-pane
                    :label="t('frm_item_recipe_para_info')"
                    name="first"
                  >
                    <div class="box1">
                      <param-card
                        class="param-card"
                        v-for="(item, itemIndex) in paramCardList"
                        :key="itemIndex"
                        :info="item"
                        :spec="item"
                      >
                      </param-card>
                    </div>
                  </el-tab-pane>
                  <!--                  <el-tab-pane label="BuyOff信息" name="second">-->
                  <!--                    <div class="box"></div>-->
                  <!--                  </el-tab-pane>-->
                </el-tabs>
              </el-header>
            </el-scrollbar>
          </el-container>
        </el-container>
      </template>
    </el-row>
    <!--    </vxe-modal>-->
  </div>
</template>

<script setup>
import ParamCard from "../../recipeUpload/component/select/ParamCard.vue";
import { defineProps, onMounted, ref, watch } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";

import CNotification from "@/widgets/__notification/index.js";
import {
  ApproveRecipe,
  DelByOffFile,
  DownLoadByOffFile,
  GetParamSpecList,
  QueryRecipeListApprove,
} from "@/pages/api.js";
//import { MethodExecutor } from "@lcp/xrenderer/hooks/action/handlers/MethodExecutor.js";
const { t } = I18n.useTranslate();
import { useRoute } from "vue-router";
import { Definition } from "../Definition.js";
import { Registers } from "@lcp/xwidgets";
const { WidgetRegister } = Registers;

const { I18n } = Hooks;
const { request, Auth } = Utils;

// 属性定义
const props = defineProps({
  MODEL_ID: String,
  EQP_ID: String,
  RECIPE_ID: String,
  RECIPE_VER: String,
  PROD_TYPE: String,
  BYOFF_APPROVE_TIME: String,
  BYOFF_APPROVE_USER: String,
  F_APPROVE_TIME: String,
  F_APPROVE_USER: String,
  S_APPROVE_TIME: String,
  S_APPROVE_USER: String,
  T_APPROVE_TIME: String,
  T_APPROVE_USER: String,
  UPDATE_TIME: String,
  UPDATE_USER: String,
  UPLOAD_EQP_ID: String,
  RECIPE_STATE: String,
});
// 注册组件
const {
  scopedData,
  methods,
  Expr: { evaluateScopedData },
} = WidgetRegister.registCommon(Definition, props);
const paramCard = ref("");
const recipeDraftData = ref({
  RECIPE_ID: String,
  RECIPE_VER: String,
  RECIPE_STATE: String,
  UPLOAD_EQP_ID: String,
  MODEL_ID: String,
  EQP_ID: String,
  //设备编号
  PROD_ID: String,
  //产品编号
  PROD_TYPE: String,
  //产品型号
  BYOFF_APPROVE_USER: String,
  //ByOff维护人员
  BYOFF_APPROVE_TIME: String,
  //ByOff维护时间
  REMARK: String,
  //ByOff维护描述
  F_APPROVE_USER: String,
  //一级审核人员
  F_APPROVE_TIME: String,
  //一级审核时间
  F_APPROVE_DESC: String,
  //一级审核描述
  S_APPROVE_USER: String,
  //二级审核人员
  S_APPROVE_TIME: String,
  //二级审核时间
  S_APPROVE_DESC: String,
  //二级审核描述
  T_APPROVE_USER: String,
  //三级审核人员
  T_APPROVE_TIME: String,
  //三级审核时间
  T_APPROVE_DESC: String,
  //三级审核描述
  UPDATE_USER: String,
  //更新用户
  UPDATE_TIME: String,
});
//
// const queryRecipeApprove = ref({
//   type: Function,
//   default: null
// });

const recipeApproveConfirmIsShow = ref(true);
const activeName1 = ref("first");
const activeName2 = ref("first");
const paramCardList = ref([]);
const approveButtonStatus = ref("");
const approveButtonIsShow = ref(false);
const paraPanName = ref(t("frm_item_recipe_para_info"));
const infoPanName = ref(t("frm_item_recipe_info"));
const handleClick = (tab, event) => {
  console.log(tab, event);
};

let MODEL_ID = evaluateScopedData(props.MODEL_ID);
let EQP_ID = evaluateScopedData(props.EQP_ID);
let RECIPE_ID = evaluateScopedData(props.RECIPE_ID);
let RECIPE_VER = evaluateScopedData(props.RECIPE_VER);
let PROD_TYPE = evaluateScopedData(props.PROD_TYPE);
let RECIPE_STATE = evaluateScopedData(props.RECIPE_STATE);
let BYOFF_APPROVE_TIME = evaluateScopedData(props.BYOFF_APPROVE_TIME);
let BYOFF_APPROVE_USER = evaluateScopedData(props.BYOFF_APPROVE_USER);
let F_APPROVE_TIME = evaluateScopedData(props.F_APPROVE_TIME);
let F_APPROVE_USER = evaluateScopedData(props.F_APPROVE_USER);
let F_APPROVE_DESC = evaluateScopedData(props.F_APPROVE_DESC);
let S_APPROVE_TIME = evaluateScopedData(props.S_APPROVE_TIME);
let S_APPROVE_USER = evaluateScopedData(props.S_APPROVE_USER);
let S_APPROVE_DESC = evaluateScopedData(props.S_APPROVE_DESC);
let T_APPROVE_TIME = evaluateScopedData(props.T_APPROVE_TIME);
let T_APPROVE_USER = evaluateScopedData(props.T_APPROVE_USER);
let T_APPROVE_DESC = evaluateScopedData(props.T_APPROVE_DESC);
let UPDATE_TIME = evaluateScopedData(props.UPDATE_TIME);
let UPDATE_USER = evaluateScopedData(props.UPDATE_USER);
let UPLOAD_EQP_ID = evaluateScopedData(props.UPLOAD_EQP_ID);

const route = useRoute();
const getRecipeParamData = (recipeDraftData) => {
  recipeDraftData.value.MODEL_ID = MODEL_ID;
  recipeDraftData.value.EQP_ID = EQP_ID;
  recipeDraftData.value.RECIPE_ID = RECIPE_ID;
  recipeDraftData.value.RECIPE_VER = RECIPE_VER;
  recipeDraftData.value.PROD_TYPE = PROD_TYPE;
  recipeDraftData.value.RECIPE_STATE = RECIPE_STATE;
  recipeDraftData.value.BYOFF_APPROVE_TIME = BYOFF_APPROVE_TIME;
  recipeDraftData.value.BYOFF_APPROVE_USER = BYOFF_APPROVE_USER;
  recipeDraftData.value.F_APPROVE_TIME = F_APPROVE_TIME;
  recipeDraftData.value.F_APPROVE_USER = F_APPROVE_USER;
  recipeDraftData.value.F_APPROVE_DESC = F_APPROVE_DESC;
  recipeDraftData.value.S_APPROVE_TIME = S_APPROVE_TIME;
  recipeDraftData.value.S_APPROVE_USER = S_APPROVE_USER;
  recipeDraftData.value.S_APPROVE_DESC = S_APPROVE_DESC;
  recipeDraftData.value.T_APPROVE_TIME = T_APPROVE_TIME;
  recipeDraftData.value.T_APPROVE_USER = T_APPROVE_USER;
  recipeDraftData.value.T_APPROVE_DESC = T_APPROVE_DESC;
  recipeDraftData.value.UPDATE_TIME = UPDATE_TIME;
  recipeDraftData.value.UPDATE_USER = UPDATE_USER;
  recipeDraftData.value.UPLOAD_EQP_ID = UPLOAD_EQP_ID;

  // let param = {RECIPE_ID : route.query.RECIPE_ID,
  //   RECIPE_STATE : route.query.RECIPE_STATE,
  //   EQP_ID : route.query.EQP_ID,
  //   MODEL_ID : route.query.MODEL_ID,
  //   PROD_TYPE : route.query.PROD_TYPE,
  //   RECIPE_VER : route.query.RECIPE_VER};

  // request({
  //   method: "post",
  //   url: QueryRecipeListApprove,
  //   "reqData": {
  //     RECIPE_ID : route.query.RECIPE_ID,
  //     RECIPE_STATE : route.query.RECIPE_STATE,
  //     EQP_ID : route.query.EQP_ID,
  //     MODEL_ID : route.query.MODEL_ID,
  //     PROD_TYPE : route.query.PROD_TYPE,
  //     RECIPE_VER : route.query.RECIPE_VER
  //   },
  // }).then((result) => {
  //   if (result) {
  //     if (result.data.IsOk) {
  //       if (result.data.list.length > 0) {
  //         CNotification.openSuccess(t('tb_menu_datasuccess'));
  //         recipeDraftData.value = result.data.list;
  //       } else if (result.data.list.length == 0) {
  //
  //       } else {
  //         recipeDraftData.value = [];
  //         CNotification.openFailed(t('tb_menu_datafail'));
  //       }
  //     }
  //   }
  // })

  request({
    method: "get",
    url: GetParamSpecList,
    reqData: {
      modelId: MODEL_ID,
      eqpId: EQP_ID,
      recipeId: RECIPE_ID,
      prodType: PROD_TYPE,
      recipeVer: RECIPE_VER,
    },
  }).then((result) => {
    console.log(result);
    if (result) {
      console.log(result.data.ParaList);
      if (result.data.ParaList.length == 0) {
        CNotification.openWarning(result.data.Msg);
      } else {
        paramCardList.value = result.data.ParaList;
      }
    }
  });
};

/*刷新数据*/
getRecipeParamData(recipeDraftData);

const approveAction = () => {
  let row = recipeDraftData.value;
  if (row.EQP_ID != "ALL") {
    CNotification.openInfo(t("alert_recipe_approve_0006")); //子程序自动审核，不需要手动审核
    return;
  }
  this.$XModal.confirm(t("alert_recipe_approve_0008")).then((type) => {
    //'确认审核该程序？'
    if (type === "confirm") {
      let username = this.$storage.user.get().userId;
      let param = {
        RECIPE_ID: recipeDraftData.value.RECIPE_ID,
        RECIPE_STATE: recipeDraftData.value.RECIPE_STATE,
        PROD_ID: recipeDraftData.value.PROD_ID,
        RECIPE_VER: recipeDraftData.value.RECIPE_VER,
        EQP_ID: recipeDraftData.value.EQP_ID,
        MODEL_ID: recipeDraftData.value.MODEL_ID,
        PROD_TYPE: recipeDraftData.value.PROD_TYPE,
        NEW_RECIPE_STATE: "Y",
        EVENT_NAME: "ApproveRecipe",
        UPLOAD_EQP_ID: recipeDraftData.value.UPLOAD_EQP_ID,
        BYOFF_APPROVE_USER: recipeDraftData.value.BYOFF_APPROVE_USER
          ? recipeDraftData.value.BYOFF_APPROVE_USER
          : "",
        BYOFF_APPROVE_TIME: recipeDraftData.value.BYOFF_APPROVE_TIME
          ? recipeDraftData.value.BYOFF_APPROVE_TIME
          : "",
        REMARK: "",
        F_APPROVE_USER: recipeDraftData.value.F_APPROVE_USER
          ? recipeDraftData.value.F_APPROVE_USER
          : "",
        F_APPROVE_TIME: recipeDraftData.value.F_APPROVE_TIME
          ? recipeDraftData.value.F_APPROVE_TIME
          : "",
        F_APPROVE_DESC: recipeDraftData.value.F_APPROVE_DESC
          ? recipeDraftData.value.F_APPROVE_DESC
          : "",
        S_APPROVE_USER: recipeDraftData.value.S_APPROVE_USER
          ? recipeDraftData.value.S_APPROVE_USER
          : "",
        S_APPROVE_TIME: recipeDraftData.value.S_APPROVE_TIME
          ? recipeDraftData.value.S_APPROVE_TIME
          : "",
        S_APPROVE_DESC: recipeDraftData.value.S_APPROVE_DESC
          ? recipeDraftData.value.S_APPROVE_DESC
          : "",
        T_APPROVE_USER: recipeDraftData.value.T_APPROVE_USER
          ? recipeDraftData.value.T_APPROVE_USER
          : "",
        T_APPROVE_TIME: recipeDraftData.value.T_APPROVE_TIME
          ? recipeDraftData.value.T_APPROVE_TIME
          : "",
        T_APPROVE_DESC: recipeDraftData.value.T_APPROVE_DESC
          ? recipeDraftData.value.T_APPROVE_DESC
          : "",
        UPDATE_USER: recipeDraftData.value.UPDATE_USER
          ? recipeDraftData.value.UPDATE_USER
          : "",
        UPDATE_TIME: recipeDraftData.value.UPDATE_TIME
          ? recipeDraftData.value.UPDATE_TIME
          : "",
      };
      //Todo 三级审核
      // if (param.BYOFF_APPROVE_USER == '') {
      //   param.BYOFF_APPROVE_USER = username;
      //   param.NEW_RECIPE_STATE = 'O,O1,O2';
      // } else
      if (param.F_APPROVE_USER == "") {
        param.F_APPROVE_USER = username;
        recipeDraftData.value.REMARK
          ? (param.F_APPROVE_DESC = recipeDraftData.value.REMARK)
          : "";
        param.NEW_RECIPE_STATE = "O1";
      } else if (param.S_APPROVE_USER == "") {
        param.S_APPROVE_USER = username;
        recipeDraftData.value.REMARK
          ? (param.S_APPROVE_DESC = recipeDraftData.value.REMARK)
          : "";
        param.NEW_RECIPE_STATE = "O2";
      } else if (param.T_APPROVE_USER == "") {
        param.T_APPROVE_USER = username;
        recipeDraftData.value.REMARK
          ? (param.T_APPROVE_DESC = recipeDraftData.value.REMARK)
          : "";
        param.NEW_RECIPE_STATE = "Y";
      }

      //直接审核
      request({
        method: "get",
        url: ApproveRecipe,
        reqData: {
          param: param,
        },
      }).then((result) => {
        if (result) {
          if (result.data.IsOk) {
            CNotification.execSuccess();
            //清空数据
            clearStatus();
            //刷新界面数据
            //queryRecipeApprove();
          } else {
            CNotification.openFailed(result.data.Msg);
          }
        }
      });
    }
  });
};

const rejectApproveAction = () => {
  let row = recipeDraftData.value;
  console.log("".isNullOrWhiteSpace());
  console.log(row.REMARK);
  this.$XModal.confirm(t("alert_recipe_approve_0009")).then((type) => {
    //'确认拒绝该程序？'
    if (type === "confirm") {
      if (!row.REMARK || row.REMARK.isNullOrWhiteSpace()) {
        CNotification.openFailed(t("alert_recipe_approve_0010")); //请填入拒绝该条程序的审核信息。
        return;
      }
      this.$XModal.confirm(t("alert_recipe_approve_0011")).then((type) => {
        //'请再次确认拒绝该程序？'
        if (type === "confirm") {
          if (!row.REMARK || row.REMARK.isNullOrWhiteSpace()) {
            CNotification.openFailed(t("alert_recipe_approve_0010")); //请填入拒绝该条程序的审核信息。
            return;
          }
        }
        let username = this.$storage.user.get().user_name;
        let param = {
          RECIPE_ID: recipeDraftData.value.RECIPE_ID,
          RECIPE_STATE: recipeDraftData.value.RECIPE_STATE,
          PROD_ID: recipeDraftData.value.PROD_ID,
          RECIPE_VER: recipeDraftData.value.RECIPE_VER,
          EQP_ID: recipeDraftData.value.EQP_ID,
          MODEL_ID: recipeDraftData.value.MODEL_ID,
          PROD_TYPE: recipeDraftData.value.PROD_TYPE,
          NEW_RECIPE_STATE: "Y",
          EVENT_NAME: "RejectRecipe",
          UPLOAD_EQP_ID: recipeDraftData.value.UPLOAD_EQP_ID,
          BYOFF_APPROVE_USER: recipeDraftData.value.BYOFF_APPROVE_USER
            ? recipeDraftData.value.BYOFF_APPROVE_USER
            : "",
          BYOFF_APPROVE_TIME: recipeDraftData.value.BYOFF_APPROVE_TIME
            ? recipeDraftData.value.BYOFF_APPROVE_TIME
            : "",
          REMARK: "",
          F_APPROVE_USER: recipeDraftData.value.F_APPROVE_USER
            ? recipeDraftData.value.F_APPROVE_USER
            : "",
          F_APPROVE_TIME: recipeDraftData.value.F_APPROVE_TIME
            ? recipeDraftData.value.F_APPROVE_TIME
            : "",
          F_APPROVE_DESC: recipeDraftData.value.F_APPROVE_DESC
            ? recipeDraftData.value.F_APPROVE_DESC
            : "",
          S_APPROVE_USER: recipeDraftData.value.S_APPROVE_USER
            ? recipeDraftData.value.S_APPROVE_USER
            : "",
          S_APPROVE_TIME: recipeDraftData.value.S_APPROVE_TIME
            ? recipeDraftData.value.S_APPROVE_TIME
            : "",
          S_APPROVE_DESC: recipeDraftData.value.S_APPROVE_DESC
            ? recipeDraftData.value.S_APPROVE_DESC
            : "",
          T_APPROVE_USER: recipeDraftData.value.T_APPROVE_USER
            ? recipeDraftData.value.T_APPROVE_USER
            : "",
          T_APPROVE_TIME: recipeDraftData.value.T_APPROVE_TIME
            ? recipeDraftData.value.T_APPROVE_TIME
            : "",
          T_APPROVE_DESC: recipeDraftData.value.T_APPROVE_DESC
            ? recipeDraftData.value.T_APPROVE_DESC
            : "",
          UPDATE_USER: recipeDraftData.value.UPDATE_USER
            ? recipeDraftData.value.UPDATE_USER
            : "",
          UPDATE_TIME: recipeDraftData.value.UPDATE_TIME
            ? recipeDraftData.value.UPDATE_TIME
            : "",
        };

        //Todo 三级审核
        if (param.BYOFF_APPROVE_USER == "") {
          param.BYOFF_APPROVE_USER = username;
          param.NEW_RECIPE_STATE = "N";
        } else if (param.F_APPROVE_USER == "") {
          param.F_APPROVE_USER = username;
          param.F_APPROVE_TIME = recipeDraftData.value.REMARK
            ? (param.F_APPROVE_DESC = recipeDraftData.value.REMARK)
            : "";
          param.NEW_RECIPE_STATE = "N";
        } else if (param.S_APPROVE_USER == "") {
          param.S_APPROVE_USER = username;
          recipeDraftData.value.REMARK
            ? (param.S_APPROVE_DESC = recipeDraftData.value.REMARK)
            : "";
          param.NEW_RECIPE_STATE = "N";
        } else if (param.T_APPROVE_USER == "") {
          param.T_APPROVE_USER = username;
          recipeDraftData.value.REMARK
            ? (param.T_APPROVE_DESC = recipeDraftData.value.REMARK)
            : "";
          param.NEW_RECIPE_STATE = "N";
        }

        //直接审核
        request({
          method: "get",
          url: ApproveRecipe,
          reqData: {
            param: param,
          },
        }).then((result) => {
          if (result) {
            if (result.data.IsOk) {
              CNotification.execSuccess();
              //清空数据
              clearStatus();
              //刷新界面数据
              //queryRecipeApprove();
            } else {
              CNotification.openFailed(result.data.Msg);
            }
          }
        });
      });
    }
  });
};

const clearStatus = () => {
  recipeApproveConfirmIsShow.value = false;
  approveButtonIsShow.value = false;
};
watch(
  () => recipeApproveConfirmIsShow.value,
  (newVal, oldVal) => {
    if (newVal == true) {
      console.log(
        "recipeApproveConfirmIsShow=" + recipeApproveConfirmIsShow.value
      );
      /*刷新数据*/
      getRecipeParamData(recipeDraftData.value);
      console.log("approveButtonIsShow=" + approveButtonIsShow.value);
      if (approveButtonIsShow.value) {
        console.log(
          "this.recipeDraftData.BYOFF_APPROVE_USER" +
            recipeDraftData.value.BYOFF_APPROVE_USER
        );
        // if (!this.recipeDraftData.BYOFF_APPROVE_USER) {
        //   this.approveButtonStatus = this.$t("btn_buyoff");//BuyOff升级
        // } else {
        approveButtonStatus.value = this.t("btn_approve"); //"审核"
        // }
      }
    }
  }
);
console.log("recipeApproveConfirmIsShow=" + recipeApproveConfirmIsShow.value);

console.log("approveButtonIsShow=" + approveButtonIsShow.value);
if (approveButtonIsShow.value) {
  console.log(
    "this.recipeDraftData.BYOFF_APPROVE_USER" +
      recipeDraftData.value.BYOFF_APPROVE_USER
  );
  // if (!this.recipeDraftData.BYOFF_APPROVE_USER) {
  //   this.approveButtonStatus = this.$t("btn_buyoff");//BuyOff升级
  // } else {
  approveButtonStatus.value = this.$t("btn_approve"); //"审核"
  // }
}
</script>

<style scoped>
.recipe-approve-confirm-container {
  height: 100%;
}

.recipe-approve-confirm-container-main {
  height: 100%;
}

.recipe-approve-confirm-container-header {
  padding: 0px;
  /* height: 100%; */
  height: 90vh;
}

.recipe-approve-confirm-main {
  padding: 1px 20px 5px 20px !important;
  /*background-color: #1f2d3d;*/
  width: 1280px;
  /*background-color: #ffffff;*/
  height: 100%;
}

.recipe-approve-confirm-aside {
  width: 370px !important;
  background-color: #ffffff;
  height: 100%;
}

.recipe-approve-confirm-scrollbar {
  height: 100%;
}

.recipe-approve-confirm-container .vxe-frm-item-narrow {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-confirm-tabs {
  width: 90% !important;
  height: 100% !important;
}

.recipe-approve-confirm-container
  .recipe-approve-confirm-main
  .recipe-approve-confirm-frm {
  height: 100% !important;
}

.box {
  display: flex;
  overflow: auto;
  background-color: #ffffff;
  /*background-color:red;*/
  height: 80vh;
}

.box1 {
  display: flex;
  /* overflow: auto; */
  flex-wrap: wrap;
  background-color: #1f2d3d;
  height: 120vh;
  width: 1000px;
}

.param-card {
  margin: 0px 5px 5px 0px;
}

.recipe-approve-confirm-btn {
  width: 180px !important;
  height: 35px !important;
}
</style>
