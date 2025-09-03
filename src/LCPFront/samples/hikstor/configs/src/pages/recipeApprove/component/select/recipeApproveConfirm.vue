<template>

  <vxe-modal v-model="recipeApproveConfirmIsShow" id="myModal6" width="1680" height="720" min-width="1680"
    min-height="720" size="medium" resize storage transfer>

    <template #title>
      <span v-text="recipeDraftData.RECIPE_ID"></span>
    </template>
    <template v-slot>
      <el-container class="recipe-approve-confirm-container">
        <el-aside class="recipe-approve-confirm-aside">
          <el-scrollbar class="recipe-approve-confirm-scrollbar">
            <template>
              <el-tabs v-model="activeName1" type="border-card" class="recipe-approve-confirm-tabs">
                <el-tab-pane :label="$t('frm_item_recipe_info')" name="first">
                  <template v-slot>
                    <vxe-form class="recipe-approve-confirm-frm" :data="recipeDraftData" title-align="center"
                      title-width="108">
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_modelId')">
                        <el-tooltip class="item" effect="light" :content="recipeDraftData.MODEL_ID" placement="right">
                          <vxe-input v-model="recipeDraftData.MODEL_ID"
                            :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                        </el-tooltip>
                      </vxe-form-item>
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_eqpId')">
                        <vxe-input v-model="recipeDraftData.EQP_ID"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_prodType')">
                        <vxe-input v-model="recipeDraftData.PROD_TYPE"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_recipeIds')">
                        <el-tooltip class="item" effect="light" :content="recipeDraftData.RECIPE_ID" placement="right">
                          <vxe-input v-model="recipeDraftData.RECIPE_ID"
                            :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                        </el-tooltip>
                      </vxe-form-item>
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_recipeState')">
                        <vxe-input v-model="recipeDraftData.RECIPE_STATE"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_recipeVer')">
                        <vxe-input v-model="recipeDraftData.RECIPE_VER"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>
                      <vxe-form-item v-show="approveButtonIsShow" class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_btn_approve_info')">
                        <vxe-input v-model="recipeDraftData.REMARK"></vxe-input>
                      </vxe-form-item>
                      <vxe-form-item v-show="approveButtonIsShow" class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_btn_approve')">
                        <vxe-button class="recipe-approve-confirm-btn" status="primary" :content="approveButtonStatus"
                          @click="approveAction"></vxe-button>
                      </vxe-form-item>
                      <vxe-form-item v-show="approveButtonIsShow" class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_btn_approve')">
                        <vxe-button class="recipe-approve-confirm-btn" status="danger" content="拒绝"
                          @click="rejectApproveAction"></vxe-button>
                      </vxe-form-item>
                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_recipeByoffUser')">
                        <vxe-input v-model="recipeDraftData.BYOFF_APPROVE_USER"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_recipeByoffTime')">
                        <vxe-input v-model="recipeDraftData.BYOFF_APPROVE_TIME"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_recipeFirstUser')">
                        <vxe-input v-model="recipeDraftData.F_APPROVE_USER"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_recipeFirstTime')">
                        <vxe-input v-model="recipeDraftData.F_APPROVE_TIME"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_recipeFirstRemark')">
                        <el-tooltip class="item" effect="light" :content="recipeDraftData.F_APPROVE_DESC"
                          placement="right">
                          <vxe-input v-model="recipeDraftData.F_APPROVE_DESC"
                            :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                        </el-tooltip>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_recipeSecondUser')">
                        <vxe-input v-model="recipeDraftData.S_APPROVE_USER"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_recipeSecondTime')">
                        <vxe-input v-model="recipeDraftData.S_APPROVE_TIME"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_recipeSecondRemark')">
                        <el-tooltip class="item" effect="light" :content="recipeDraftData.S_APPROVE_DESC"
                          placement="right">
                          <vxe-input v-model="recipeDraftData.S_APPROVE_DESC"
                            :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                        </el-tooltip>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_recipeThirdUser')">
                        <vxe-input v-model="recipeDraftData.T_APPROVE_USER"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_recipeThirdTime')">
                        <vxe-input v-model="recipeDraftData.T_APPROVE_TIME"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow"
                        :title="$t('frm_item_recipe_approve_recipeThirdRemark')">
                        <el-tooltip class="item" effect="light" :content="recipeDraftData.T_APPROVE_DESC"
                          placement="right">
                          <vxe-input v-model="recipeDraftData.T_APPROVE_DESC"
                            :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                        </el-tooltip>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_updateUser')">
                        <vxe-input v-model="recipeDraftData.UPDATE_USER"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                      <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_updateTime')">
                        <vxe-input v-model="recipeDraftData.UPDATE_TIME"
                          :placeholder="$t('frm_item_recipe_approve_placeholder_txt')" disabled></vxe-input>
                      </vxe-form-item>

                    </vxe-form>
                  </template>
                </el-tab-pane>
              </el-tabs>
            </template>
          </el-scrollbar>
        </el-aside>

        <el-container class="recipe-approve-confirm-container-main">
          <el-scrollbar class="recipe-approve-confirm-scrollbar">
            <template>
              <el-header class="recipe-approve-confirm-container-header">
                <el-tabs v-model="activeName2" type="border-card" @tab-click="handleClick">
                  <el-tab-pane :label="$t('frm_item_recipe_para_info')" name="first">
                    <div class="box1">
                      <param-card class="param-card" v-for="(item, itemIndex) in paramCardList" :key="itemIndex"
                        :info="item" :spec="item">
                      </param-card>
                    </div>
                  </el-tab-pane>
                  <!--                  <el-tab-pane label="BuyOff信息" name="second">-->
                  <!--                    <div class="box"></div>-->
                  <!--                  </el-tab-pane>-->
                </el-tabs>
              </el-header>
              <el-main class="recipe-approve-confirm-main">
                <div class="box">
                </div>
              </el-main>
            </template>
          </el-scrollbar>
        </el-container>

      </el-container>
    </template>


  </vxe-modal>
</template>

<script>
import ParamCard from "../../../recipeUpload/component/select/ParamCard.vue";

export default {
  name: "recipeApproveConfirm",
  components: { ParamCard },
  props: {
    recipeDraftData: {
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
      T_APPROVE_TIME: Date,
      //三级审核时间
      T_APPROVE_DESC: String,
      //三级审核描述
      UPDATE_USER: String,
      //更新用户
      UPDATE_TIME: String
    },
    queryRecipeApprove: {
      type: Function,
      default: null
    }
  },
  data() {
    return {
      recipeApproveConfirmIsShow: false,
      activeName1: 'first',
      activeName2: 'first',
      paramCardList: [],
      approveButtonStatus: "",
      approveButtonIsShow: false,
      paraPanName: this.$t("frm_item_recipe_para_info"),
      infoPanName: this.$t("frm_item_recipe_info"),
    }
  },
  created() {
    console.log(this.recipeDraftData);
  },
  methods: {
    handleClick(tab, event) {
      console.log(tab, event);
    },
    getRecipeParamData(recipeDraftData) {
      // console.log(recipeDraftData.RECIPE_ID)
      // this.$api.Recipe.GetParamSpecList(recipeDraftData.MODEL_ID, recipeDraftData.EQP_ID,recipeDraftData.UPLOAD_EQP_ID, recipeDraftData.RECIPE_ID, recipeDraftData.PROD_TYPE,recipeDraftData.RECIPE_VER)
      this.$api.Recipe.GetParamSpecList(recipeDraftData.MODEL_ID, recipeDraftData.EQP_ID, recipeDraftData.RECIPE_ID, recipeDraftData.PROD_TYPE, recipeDraftData.RECIPE_VER)
        .then(result => {
          console.log(result);
          if (result) {
            console.log(result.data.ParaList);
            if (result.data.ParaList.length == 0) {
              this.$message.warning(result.data.Msg);
            } else {
              this.paramCardList = result.data.ParaList;
            }
            // Object.entries(result.data).forEach(para1 => {
            //   console.log(para1[1])
            //   if (result.data.list.length>0)
            //   if (para1[0] == "list") {
            //     if (this.$utils.toArray(para1[1])){
            //
            //     }
            //     this.paramCardList = this.$utils.toArray(para1[1]);
            //   }
            // });
            // console.log(this.paramCardList);
          }
        })
    },
    approveAction() {
      let row = this.recipeDraftData;
      if (row.EQP_ID != 'ALL') {
        this.$show.openInfo(this.$t('alert_recipe_approve_0006'));    //子程序自动审核，不需要手动审核
        return;
      }
      this.$XModal.confirm(this.$t('alert_recipe_approve_0008')).then(type => {  //'确认审核该程序？'
        if (type === 'confirm') {
          let username = this.$storage.user.get().userId;
          let param = {
            RECIPE_ID: this.recipeDraftData.RECIPE_ID,
            RECIPE_STATE: this.recipeDraftData.RECIPE_STATE,
            PROD_ID: this.recipeDraftData.PROD_ID,
            RECIPE_VER: this.recipeDraftData.RECIPE_VER,
            EQP_ID: this.recipeDraftData.EQP_ID,
            MODEL_ID: this.recipeDraftData.MODEL_ID,
            PROD_TYPE: this.recipeDraftData.PROD_TYPE,
            NEW_RECIPE_STATE: 'Y',
            EVENT_NAME: 'ApproveRecipe',
            UPLOAD_EQP_ID: this.recipeDraftData.UPLOAD_EQP_ID,
            BYOFF_APPROVE_USER: this.recipeDraftData.BYOFF_APPROVE_USER ? this.recipeDraftData.BYOFF_APPROVE_USER : '',
            BYOFF_APPROVE_TIME: this.recipeDraftData.BYOFF_APPROVE_TIME ? this.recipeDraftData.BYOFF_APPROVE_TIME : '',
            REMARK: '',
            F_APPROVE_USER: this.recipeDraftData.F_APPROVE_USER ? this.recipeDraftData.F_APPROVE_USER : '',
            F_APPROVE_TIME: this.recipeDraftData.F_APPROVE_TIME ? this.recipeDraftData.F_APPROVE_TIME : '',
            F_APPROVE_DESC: this.recipeDraftData.F_APPROVE_DESC ? this.recipeDraftData.F_APPROVE_DESC : '',
            S_APPROVE_USER: this.recipeDraftData.S_APPROVE_USER ? this.recipeDraftData.S_APPROVE_USER : '',
            S_APPROVE_TIME: this.recipeDraftData.S_APPROVE_TIME ? this.recipeDraftData.S_APPROVE_TIME : '',
            S_APPROVE_DESC: this.recipeDraftData.S_APPROVE_DESC ? this.recipeDraftData.S_APPROVE_DESC : '',
            T_APPROVE_USER: this.recipeDraftData.T_APPROVE_USER ? this.recipeDraftData.T_APPROVE_USER : '',
            T_APPROVE_TIME: this.recipeDraftData.T_APPROVE_TIME ? this.recipeDraftData.T_APPROVE_TIME : '',
            T_APPROVE_DESC: this.recipeDraftData.T_APPROVE_DESC ? this.recipeDraftData.T_APPROVE_DESC : '',
            UPDATE_USER: this.recipeDraftData.UPDATE_USER ? this.recipeDraftData.UPDATE_USER : '',
            UPDATE_TIME: this.recipeDraftData.UPDATE_TIME ? this.recipeDraftData.UPDATE_TIME : '',
          }
          //Todo 三级审核
          // if (param.BYOFF_APPROVE_USER == '') {
          //   param.BYOFF_APPROVE_USER = username;
          //   param.NEW_RECIPE_STATE = 'O,O1,O2';
          // } else
           if (param.F_APPROVE_USER == '') {
            param.F_APPROVE_USER = username;
            this.recipeDraftData.REMARK ? param.F_APPROVE_DESC = this.recipeDraftData.REMARK : "";
            param.NEW_RECIPE_STATE = 'O1';
          } else if (param.S_APPROVE_USER == '') {
            param.S_APPROVE_USER = username;
            this.recipeDraftData.REMARK ? param.S_APPROVE_DESC = this.recipeDraftData.REMARK : "";
            param.NEW_RECIPE_STATE = 'O2';
          } else if (param.T_APPROVE_USER == '') {
            param.T_APPROVE_USER = username;
            this.recipeDraftData.REMARK ? param.T_APPROVE_DESC = this.recipeDraftData.REMARK : "";
            param.NEW_RECIPE_STATE = 'Y';
          }
          // debugger
          //直接审核
          this.$api.Recipe.ApproveRecipe(param)
            .then(result => {
              if (result) {
                if (result.data.IsOk) {
                  this.$show.execSuccess();
                  //清空数据
                  this.clearStatus();
                  //刷新界面数据
                  this.queryRecipeApprove();
                } else {
                  this.$show.openFailed(result.data.Msg);
                }
              }
            }
            )
        }
      })
    },
    rejectApproveAction() {
      // console.log(new Date().Format("yyyy-MM-dd"));
      // console.log(this.$dateUtils.Format("yyyy-MM-dd"))
      let row = this.recipeDraftData;
      console.log(''.isNullOrWhiteSpace())
      console.log(row.REMARK)
      this.$XModal.confirm(this.$t('alert_recipe_approve_0009')).then(type => {  //'确认拒绝该程序？'
        if (type === 'confirm') {
          if (!row.REMARK || row.REMARK.isNullOrWhiteSpace()) {
            this.$show.openFailed(this.$t('alert_recipe_approve_0010'));    //请填入拒绝该条程序的审核信息。
            return;
          }
          this.$XModal.confirm(this.$t('alert_recipe_approve_0011')).then(type => {//'请再次确认拒绝该程序？'
            if (type === 'confirm') {
              if (!row.REMARK || row.REMARK.isNullOrWhiteSpace()) {
                this.$show.openFailed(this.$t('alert_recipe_approve_0010'));    //请填入拒绝该条程序的审核信息。
                return;
              }
            }
            let username = this.$storage.user.get().user_name;
            let param = {
              RECIPE_ID: this.recipeDraftData.RECIPE_ID,
              RECIPE_STATE: this.recipeDraftData.RECIPE_STATE,
              PROD_ID: this.recipeDraftData.PROD_ID,
              RECIPE_VER: this.recipeDraftData.RECIPE_VER,
              EQP_ID: this.recipeDraftData.EQP_ID,
              MODEL_ID: this.recipeDraftData.MODEL_ID,
              PROD_TYPE: this.recipeDraftData.PROD_TYPE,
              NEW_RECIPE_STATE: 'Y',
              EVENT_NAME: 'RejectRecipe',
              UPLOAD_EQP_ID: this.recipeDraftData.UPLOAD_EQP_ID,
              BYOFF_APPROVE_USER: this.recipeDraftData.BYOFF_APPROVE_USER ? this.recipeDraftData.BYOFF_APPROVE_USER : '',
              BYOFF_APPROVE_TIME: this.recipeDraftData.BYOFF_APPROVE_TIME ? this.recipeDraftData.BYOFF_APPROVE_TIME : '',
              REMARK: '',
              F_APPROVE_USER: this.recipeDraftData.F_APPROVE_USER ? this.recipeDraftData.F_APPROVE_USER : '',
              F_APPROVE_TIME: this.recipeDraftData.F_APPROVE_TIME ? this.recipeDraftData.F_APPROVE_TIME : '',
              F_APPROVE_DESC: this.recipeDraftData.F_APPROVE_DESC ? this.recipeDraftData.F_APPROVE_DESC : '',
              S_APPROVE_USER: this.recipeDraftData.S_APPROVE_USER ? this.recipeDraftData.S_APPROVE_USER : '',
              S_APPROVE_TIME: this.recipeDraftData.S_APPROVE_TIME ? this.recipeDraftData.S_APPROVE_TIME : '',
              S_APPROVE_DESC: this.recipeDraftData.S_APPROVE_DESC ? this.recipeDraftData.S_APPROVE_DESC : '',
              T_APPROVE_USER: this.recipeDraftData.T_APPROVE_USER ? this.recipeDraftData.T_APPROVE_USER : '',
              T_APPROVE_TIME: this.recipeDraftData.T_APPROVE_TIME ? this.recipeDraftData.T_APPROVE_TIME : '',
              T_APPROVE_DESC: this.recipeDraftData.T_APPROVE_DESC ? this.recipeDraftData.T_APPROVE_DESC : '',
              UPDATE_USER: this.recipeDraftData.UPDATE_USER ? this.recipeDraftData.UPDATE_USER : '',
              UPDATE_TIME: this.recipeDraftData.UPDATE_TIME ? this.recipeDraftData.UPDATE_TIME : '',
            }
            // debugger
            //Todo 三级审核
            if (param.BYOFF_APPROVE_USER == '') {
              param.BYOFF_APPROVE_USER = username;
              param.NEW_RECIPE_STATE = 'N';
            } else if (param.F_APPROVE_USER == '') {
              param.F_APPROVE_USER = username;
              param.F_APPROVE_TIME =
                this.recipeDraftData.REMARK ? param.F_APPROVE_DESC = this.recipeDraftData.REMARK : "";
              param.NEW_RECIPE_STATE = 'N';
            } else if (param.S_APPROVE_USER == '') {
              param.S_APPROVE_USER = username;
              this.recipeDraftData.REMARK ? param.S_APPROVE_DESC = this.recipeDraftData.REMARK : "";
              param.NEW_RECIPE_STATE = 'N';
            } else if (param.T_APPROVE_USER == '') {
              param.T_APPROVE_USER = username;
              this.recipeDraftData.REMARK ? param.T_APPROVE_DESC = this.recipeDraftData.REMARK : "";
              param.NEW_RECIPE_STATE = 'N';
            }
            // debugger
            //直接审核
            this.$api.Recipe.ApproveRecipe(param)
              .then(result => {
                if (result) {
                  if (result.data.IsOk) {
                    this.$show.execSuccess();
                    //清空数据
                    this.clearStatus();
                    //刷新界面数据
                    this.queryRecipeApprove();
                  } else {
                    this.$show.openFailed(result.data.Msg);
                  }
                }
              }
              )
          })

        }
      })

    },
    clearStatus() {
      this.recipeApproveConfirmIsShow = false;
      this.approveButtonIsShow = false;
    },
  },
  watch: {
    recipeApproveConfirmIsShow(newVal, oldVal) {
      if (newVal == true) {
        console.log("recipeApproveConfirmIsShow=" + this.recipeApproveConfirmIsShow);
        /*刷新数据*/
        this.getRecipeParamData(this.recipeDraftData);
        console.log("approveButtonIsShow=" + this.approveButtonIsShow);
        if (this.approveButtonIsShow) {
          console.log("this.recipeDraftData.BYOFF_APPROVE_USER" + this.recipeDraftData.BYOFF_APPROVE_USER)
          // if (!this.recipeDraftData.BYOFF_APPROVE_USER) {
          //   this.approveButtonStatus = this.$t("btn_buyoff");//BuyOff升级
          // } else {
            this.approveButtonStatus = this.$t("btn_approve");//"审核"
          // }
        }
      }
    }
  },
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
  padding: .5em .8em .5em .5em !important;
}

.recipe-approve-confirm-tabs {
  width: 90% !important;
  height: 100% !important;
}

.recipe-approve-confirm-container .recipe-approve-confirm-main .recipe-approve-confirm-frm {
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
  height: 90vh;
  width: auto;
}

.param-card {
  margin: 0px 5px 5px 0px;
}

.recipe-approve-confirm-btn {
  width: 180px !important;
  height: 35px !important;
}
</style>
