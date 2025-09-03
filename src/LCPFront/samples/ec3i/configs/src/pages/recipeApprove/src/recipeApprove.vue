<template>
  <el-container>
    <el-main>
      <vxe-table-column
        fixed="right"
        :title="t('tb_action')"
        align="center"
        width="200"
      >
        <template v-slot="{ row }">
          <template
            v-if="
              (row.RECIPE_STATE == 'A' && !row.BPM_PROC_ID) ||
              row.RECIPE_STATE == 'N'
            "
          >
            <vxe-button
              icon="fa fa-play-circle-o"
              title="发起审批"
              type="text"
              status="primary"
              @click="createBpmProcess(row)"
            >
            </vxe-button>
          </template>
          <template v-else>
            <vxe-button
              icon="fa fa-play-circle-o"
              title="发起审批"
              type="text"
              disabled
            ></vxe-button>
          </template>
          <vxe-button
            icon="fa fa-cloud-upload"
            :title="t('byoff_manage')"
            type="text"
            status="primary"
            @click="dialogByOff(row)"
          ></vxe-button>
          <vxe-button
            icon="fa fa-cogs "
            :title="t('btn_approveRecipe')"
            type="text"
            status="primary"
            @click="dialogRecipeApproveConfirm(row)"
          ></vxe-button>
          <!-- 一键审核 -->
          <!--      <vxe-button v-if="row.RECIPE_STATE !== 'Y' && row.RECIPE_STATE !== 'N'" :label="'审核配方信息'"-->
          <!--                  :title="'一级审批'" icon="fa fa-check" type="text" status="success"-->
          <!--                  @click="approveRecipe(row)"></vxe-button>-->
          <!-- 审核流程查看 -->
          <el-popover
            v-if="approveConfigs && approveConfigs.length > 0"
            placement="top-start"
            trigger="hover"
            @show="toView(row)"
          >
            <BaseApproval
              :approvalUsers="approvalUsers"
              :approvalConfig="approveConfigs || []"
              approvalType="see"
              :showState="true"
            />
            <vxe-button
              icon="fa fa-eye"
              :title="t('btn_recipe_setting_view')"
              :label="t('btn_recipe_setting_view')"
              type="text"
              status="primary"
              slot="reference"
            ></vxe-button>
          </el-popover>
          <recipe-approve-confirm
            :ref="
              row.RECIPE_ID + row.PROD_TYPE + tableDataRecipeDraft.indexOf(row)
            "
            :recipe-draft-data="row"
            :queryRecipeApprove="queryRecipeApproveAction"
          ></recipe-approve-confirm>
          <by-off-file
            :ref="
              'byOffFile' +
              row.RECIPE_ID +
              row.RECIPE_VER +
              row.PROD_TYPE +
              tableDataRecipeDraft.indexOf(row)
            "
            :recipeInfo="row"
          ></by-off-file>
        </template>
      </vxe-table-column>
    </el-main>
  </el-container>
</template>

<script setup>
import { DeleteEqpFuncManager, QueryRecipeListApprove } from "@/pages/api.js";
import { Hooks, Utils } from "@lcp/xrenderer";
import { ref } from "vue";
import CNotification from "@/widgets/__notification/index.js";

const { I18n } = Hooks;
const { request, Auth } = Utils;
const { t } = I18n.useTranslate();

const loading = ref(false);
const isShow = ref(false);
const tablePage1 = ref({
  currentPage: 1,
  pageSize: 15,
  totalResult: 0,
});
const formDataRecipeApprove = ref({
  FAC_ID: "",
  EqpType: "",
  ModelId: "",
  EqpId: "",
  RecipeId: "",
  ProdType: "",
  RecipeState: "",
  RecipeVer: "",
  RecipeType: "1",
  UnitRecipeState: "",
});
const eqpTypeList = ref([]);
const modelIdList = ref([]);
const eqpIdList = ref([]);
const recipeIdList = ref([]);
const prodTypeList = ref([
  { label: "P", value: "P" },
  { label: "E", value: "E" },
]);
const recipeVers = ref([]);
const tableHeight = ref("100%");
const tableDataRecipeDraft = ref([]);
const needHighLightRowIndex = ref([]);
const needHighLightBtnIndex = ref([]);
const approveConfigs = ref([]);
const approvalUsers = ref([]);

const queryRecipeApproveAction = () => {
  tablePage1.value.currentPage = 1;
  queryRecipeApprove();
};

const queryRecipeApprove = () => {
  debugger;
  if (
    formDataRecipeApprove.value.EqpType === undefined ||
    formDataRecipeApprove.value.EqpType == null ||
    formDataRecipeApprove.value.EqpType === ""
  ) {
    CNotification.openFailed(t("alert_recipe_approve_0001")); //请选择查询的设备类型
    return;
  }
  if (
    formDataRecipeApprove.value.ModelId === undefined ||
    formDataRecipeApprove.value.ModelId == null ||
    formDataRecipeApprove.value.ModelId === ""
  ) {
    CNotification.openFailed(t("alert_recipe_upload_002")); //请选择查询的设备型号
    return;
  }
  if (
    (formDataRecipeApprove.value.RecipeState === undefined ||
      formDataRecipeApprove.value.RecipeState == null ||
      formDataRecipeApprove.value.RecipeState === "") &&
    (formDataRecipeApprove.value.RecipeId === undefined ||
      formDataRecipeApprove.value.RecipeId == null ||
      formDataRecipeApprove.value.RecipeId === "")
  ) {
    CNotification.openFailed(t("alert_recipe_approve_0003")); //请选择查询的程序状态
    return;
  }
  if (
    formDataRecipeApprove.value.RecipeType == "2" &&
    (formDataRecipeApprove.value.RecipeId === undefined ||
      formDataRecipeApprove.value.RecipeId == null ||
      formDataRecipeApprove.value.RecipeId === "")
  ) {
    //子母程序
    CNotification.openFailed(t("alert_recipe_approve_0004")); //查看子母程序需先选择母程序名称
    return;
  }
  if (
    formDataRecipeApprove.value.RecipeType == "2" &&
    (formDataRecipeApprove.value.RecipeVer === undefined ||
      formDataRecipeApprove.value.RecipeVer == null ||
      formDataRecipeApprove.value.RecipeVer === "") &&
    !(
      formDataRecipeApprove.value.RecipeId === undefined ||
      formDataRecipeApprove.value.RecipeId == null ||
      formDataRecipeApprove.value.RecipeId === ""
    )
  ) {
    //子母程序
    CNotification.openFailed(t("alert_recipe_approve_0005")); //查看子母程序需先选择母程序版本
    return;
  }

  let param = {
    EQP_TYPE: formDataRecipeApprove.value.EqpType,
    MODEL_ID: formDataRecipeApprove.value.ModelId,
    RECIPE_ID: formDataRecipeApprove.value.RecipeId || "NULL",
    RECIPE_VER: formDataRecipeApprove.value.RecipeVer || "NULL",
    EQP_ID:
      formDataRecipeApprove.value.RecipeType == "3"
        ? formDataRecipeApprove.value.EqpId
        : "ALL",
    PROD_TYPE: formDataRecipeApprove.value.ProdType,
    RECIPE_TYPE: formDataRecipeApprove.value.RecipeType,
    RECIPE_STATE:
      "%" +
      (formDataRecipeApprove.value.RecipeState.indexOf("O") > 0
        ? "O"
        : formDataRecipeApprove.value.RecipeState) +
      "%",
    UNIT_RECIPE_STATE:
      "%" +
      (formDataRecipeApprove.value.UnitRecipeState.indexOf("O") > 0
        ? "O"
        : formDataRecipeApprove.value.UnitRecipeState) +
      "%",
    PAGE_SIZE: tablePage1.value.pageSize,
    CURR_PAGE: tablePage1.value.currentPage,
  };
  tableDataRecipeDraft.value = [];
  request({
    method: "post",
    url: QueryRecipeListApprove,
    reqData: { param: param },
  })
    .then((result) => {
      if (result) {
        if (result.data.IsOk) {
          if (result.data.list.length > 0) {
            CNotification.openSuccess(t("tb_menu_datasuccess"));
            tableDataRecipeDraft.value = result.data.list;
            tablePage1.value.totalResult = result.data.totalRecords;
          } else if (result.data.list.length == 0) {
            CNotification.not_find_data();
          } else {
            tableDataRecipeDraft.value = [];
            tablePage1.value.totalResult = 0;
            CNotification.openFailed(t("tb_menu_datafail"));
          }
        }
      }
    })
    .then(() => {
      //高亮展示当前用户需要审批的RECIPE
      //this.changeApproverSettingByUser(param);
    })
    .then(() => {
      //el-table用到此处注释
      // this.$nextTick(() => {
      //   this.$refs.xTableRecipeDraft.doLayout();//解决错位问题
      // });
    });
};

const dialogRecipeApproveConfirm = (row) => {
  this.$refs[getConfirmRefId(row)].recipeApproveConfirmIsShow = true;
};
const dialogByOff = (row) => {
  this.$refs[getByOffId(row)].isShow = true;
};

const getByOffId = (row) => {
  return (
    "byOffFile" +
    row.RECIPE_ID +
    row.RECIPE_VER +
    row.PROD_TYPE +
    tableDataRecipeDraft.value.indexOf(row)
  );
};

const getConfirmRefId = (row) => {
  return (
    row.RECIPE_ID + row.PROD_TYPE + tableDataRecipeDraft.value.indexOf(row)
  );
};

//高亮显示人员待审核的
const tableRowClassName = ({ row, rowIndex }) => {
  console.log("tableRowClassName=" + row.RECIPE_ID);
  // console.log(row);
  if (needHighLightRowIndex.value.indexOf(getConfirmRefId(row)) > -1) {
    console.log("tableRowClassName=" + true);
    return "warning-row";
  } else {
    return "success-row";
  }
};

const createBpmProcess = (row) => {
  let facId = formDataRecipeApprove.value.FAC_ID ?? "";
  let eqpType = formDataRecipeApprove.value.EqpType ?? "";
  let modelId = formDataRecipeApprove.value.ModelId ?? "";
  if (!facId) {
    CNotification.openWarning(t("alert_fac_id_error"));
    return;
  }
  if (!modelId || row["MODEL_ID"] != modelId) {
    CNotification.openWarning(t("tb_validator_model_id"));
    return;
  }
  return new Promise((resolve) => {
    this.$api.bpm
      .getProcessBindList("Recipe", "", facId, eqpType, modelId)
      .then((res) => {
        if (!res.data.IsOk) {
          CNotification.openWarning(res.data.Msg);
          return;
        }
        const bpmConfig = res.data.List[0];
        if (!bpmConfig) {
          CNotification.openWarning("请先绑定流程！");
          return;
        }
        this.$api.bpm.createBpmProcess(row, bpmConfig, "Recipe").then((res) => {
          if (!res.data.IsOk) {
            CNotification.openWarning(res.data.Msg);
            return;
          }
          CNotification.execSuccess();
          queryRecipeApprove();
        });
        resolve();
      });
  });
};

const clearStatus = () => {
  //清楚之前的高亮状态
  needHighLightRowIndex.value = [];
};

//   // 查看审核
//   async toView(data) {
//     if(!this.approveConfigs)
//     {
//       return;
//     }
//     if(data.RECIPE_STATE=='Y')
//     {
//       this.approveConfigs.forEach(c=>{
//         this.$set(c,"IS_APPROVE",true);
//         this.$set(c,"FiNANL_APPROVE_USER",data.F_APPROVE_USER);
//       });
//       return;
//     }
//     let firstApproveCfg=this.approveConfigs[0]
//     if(data.F_APPROVE_USER&&firstApproveCfg)
//     {
//       this.$set(firstApproveCfg,"IS_APPROVE",true);
//       this.$set(firstApproveCfg,"FiNANL_APPROVE_USER",data.F_APPROVE_USER);
//     }
//     let secondApproveCfg=this.approveConfigs[1];
//     if(data.S_APPROVE_USER&&secondApproveCfg)
//     {
//       this.$set(secondApproveCfg,"IS_APPROVE",true);
//       this.$set(secondApproveCfg,"FiNANL_APPROVE_USER",data.S_APPROVE_USER);
//     }
//     let thirdApproveCfg=this.approveConfigs[2];
//     if(data.T_APPROVE_USER&&thirdApproveCfg)
//     {
//       this.$set(thirdApproveCfg,"IS_APPROVE",true);
//       this.$set(thirdApproveCfg,"FiNANL_APPROVE_USER",data.T_APPROVE_USER);
//     }
//
//   },
//   //审核人员
//   async getAllApprover() {
//     const { GetAllApprover } = this.$api.eqpManagement;
//     const { data: { list = [] } = {} } = (await GetAllApprover()) || {};
//     this.approvalUsers = list;
//   },
//
//
// created() {
//   //this.getAllApprover();
//   this.$nextTick(() => {
//     this.$refs.xTable.connect(this.$refs.toolbar)
//   })
// }
</script>
<style>
.warning-row {
  background: #fff0f5;
}

.success-row {
  background: #ffffff;
}

.warning-btn {
  background: #fff0f5;
  border: #fff0f5;
}
</style>
