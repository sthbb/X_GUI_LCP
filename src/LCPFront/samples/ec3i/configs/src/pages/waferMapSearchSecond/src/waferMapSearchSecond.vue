<script setup>
import { ref } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import { QueryWaferMapWaferMapView, GetWaferinfo, Insert } from "./api";
import CNotification from "@/widgets/__notification";

import { components } from "@lcp/xwidgets";

const { I18n } = Hooks;
const { request } = Utils;

const { CWafer } = { ...components };
const { t } = I18n.useTranslate();
console.log(CWafer, "waferMapDatawaferMapDatawaferMapDatawaferMapData");
//#region 页面数据
//主表
const tableData = ref([]);
//#endregion
//#region 表单数据
//搜索的表单
const SearchFormData = ref({
  WAFER_ID: "1",
  CUST_ID: "1",
  VERSION: "",
  LOT_ID: "",
});
const searchFormDataRules = ref({
  WAFER_ID: [{ required: true, message: t("waferid_must") }],
});
//添加数据的表单
// 同时还用这个属性做了上传文件的 key值验证
const addFormData = ref({
  WAFER_ID: "",
  // VERSION: "",
  //数据库用这个
  CUST_ID: "",
  //文件用这个
  "Customer Code": "",
  GoodBinCode: null,
  EQP_ID: "",
  IDTYP: "",
  MAPFT: "",
  FNLOC: 0,
  FFROT: "",
  ORLOC: "",
  PRAXI: "",
  BCEQU: "",
  NULBC: "",
  RPSEL: "",
  REFP1_X: "",
  REFP1_Y: "",
  REFP2_X: "",
  REFP2_Y: "",
  //数据库用这个做行
  ROWCT: "",
  //文件用这个做行
  Row: "",
  //数据库用这个做列
  COLCT: "",
  //文件用的是这个做列
  Column: "",
  PRDCT: "",
  STRP_X: "",
  STRP_Y: "",
  BIN_LIST: "",
  LOT_ID: "",
  DEVICE_ID: "",
  MAPFILE_ID: "",
  EVENT_KEY: "",
  EVENT_USER: "",
  EVENT_NAME: "",
  EVENT_TIME: "",
  EQ_BCEQU: "",
  EQ_NULBC: "",
  ORIGIN_BINLIST: "",
  TIME: "",
});
//里面的上传文件列表
const addFormData_FileList = ref([]);
const preViewFormData = ref({
  WAFER_ID: "",
  CUST_ID: "",
  EQP_ID: "",
  DEVICE_ID: "",
  LOT_ID: "",
  FNLOC: "",
  PRDCT: "",
  DEFECT: "",
  ROWCT: "",
  COLCT: "",
  // VERSION: "",
  newbin_list: [],
});
//#endregion
const WaferMapData = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
});
//预览功能里面的Wafer
const WaferMapDataPreView = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
});
const addFormRules = ref({
  WAFER_ID: [{ required: true, message: t("waferid_tip") }],
  CUST_ID: [{ required: true, message: t("custid_tip") }],
  ROWCT: [{ required: true, message: t("rowct_tip") }],
  COLCT: [{ required: true, message: t("column_must") }],
});
//#region 状态控制
const addModalFlg = ref(false); //是否显示导入对话框
const preViewModalFlg = ref(false);
const loading = ref(false); //表格的loading
const tablePage = ref({
  Page: 1,
  Size: 10,
  totalResult: 0,
});
//#endregion

//#region 获取数据
const getData = () => {
  const Page = tablePage.value.Page;
  const Size = tablePage.value.Size;
  let pageStart = (Page - 1) * Size;
  request({
    method: "get",
    url: GetWaferinfo,
    reqData: {
      waferId: SearchFormData.value.WAFER_ID,
      custId: SearchFormData.value.CUST_ID,
      lotId: SearchFormData.value.LOT_ID,
      version: SearchFormData.value.VERSION,
      start: pageStart,
      pageSize: Size,
    },
  }).then((result) => {
    tableData.value = result.data.list;
    tablePage.value.totalResult = result.data.total;
    CNotification.openSuccess(t("alert_querySuccess"));
  });
};
//#endregion
//#region 事件处理
//#region 主表相关事件
//查询
const handleSearch = () => {
  tablePage.value.Page = 1;
  tablePage.value.Size = 10;
  getData();
};
const handleReset = () => {
  SearchFormData.value.WAFER_ID = "";
  SearchFormData.value.VERSION = "";
  SearchFormData.value.CUST_ID = "";
  SearchFormData.value.LOT_ID = "";
  tableData.value = [];
  tablePage.value.totalResult = 0;
};
//处理分页
const handlePageChange = ({ currentPage, pageSize }) => {
  tablePage.value.Page = currentPage;
  tablePage.value.Size = pageSize;
  getData();
};
//显示导入对话框
const handleImportantShow = () => {
  addModalFlg.value = true;
};
//显示预览的对话框
const handlePreViewShow = (row) => {
  getDataone(row);
};

const getDataone = (row) => {
  console.log(WaferMapDataPreView.value, "old");
  request({
    method: "get",
    url: QueryWaferMapWaferMapView,
    reqData: {
      waferId: row.WAFER_ID,
      custId: row.CUST_ID,
      lotId: row.LOT_ID,
    },
  }).then((result) => {
    preViewFormData.value.newbin_list =
      result.data.waferdata.BIN_LIST.split("");
    preViewModalFlg.value = true;
    preViewFormData.value = { ...row };
    WaferMapDataPreView.value = {
      waferid: result.data.waferdata.WAFER_ID,
      row: result.data.waferdata.ROWCT,
      column: result.data.waferdata.COLCT,
      sourceText: result.data.waferdata.BIN_LIST,
      goodBin: result.data.waferGoodCode.split(""),
    };
    console.log(WaferMapDataPreView, "new");
  });
};

//#endregion
//#region 导入Wafer相关的事件
//关闭导入的窗口
const handleAddModalHide = () => {
  clearAddFormData();
  addModalFlg.value = false;
  console.log(addFormData_FileList.value[0]);
  if (addFormData_FileList.value.length != 0) {
    addFormData_FileList.value[0].fileName = "";
  }
  WaferMapData.value = {
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
  };
};
const resetting = () => {
  if (addFormData_FileList.value.length != 0) {
    addFormData_FileList.value[0].fileName = "";
  }
  clearAddFormData();
  WaferMapData.value = {
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
  };
};
const clearAddFormData = () => {
  addFormData.value = {
    WAFER_ID: "",
    VERSION: "",
    //数据库用这个
    CUST_ID: "",
    //文件用这个
    "Customer Code": "",
    GoodBinCode: null,
    EQP_ID: "",
    IDTYP: "",
    MAPFT: "",
    FNLOC: 0,
    FFROT: "",
    ORLOC: "",
    PRAXI: "",
    BCEQU: "",
    NULBC: "",
    RPSEL: "",
    REFP1_X: "",
    REFP1_Y: "",
    REFP2_X: "",
    REFP2_Y: "",
    //数据库用这个做行
    ROWCT: "",
    //文件用这个做行
    Row: "",
    //数据库用这个做列
    COLCT: "",
    //文件用的是这个做列
    Column: "",
    PRDCT: "",
    STRP_X: "",
    STRP_Y: "",
    BIN_LIST: "",
    LOT_ID: "",
    DEVICE_ID: "",
    MAPFILE_ID: "",
    EVENT_KEY: "",
    EVENT_USER: "",
    EVENT_NAME: "",
    EVENT_TIME: "",
    EQ_BCEQU: "",
    EQ_NULBC: "",
    ORIGIN_BINLIST: "",
    TIME: "",
  };
};
//导入文件
const handleAddFormImportant = (file) => {
  //text/plain
  if (file.type !== "text/plain") {
    CNotification.openWarning(t("tb_file_txt"));
    resetting();
    return false;
  }
  var reader = new FileReader();
  reader.readAsText(file);
  //file.name
  reader.onload = function () {
    let newTarget = {};
    //这里排除文件可能使用\r\n做换行的
    let strs = reader.result.replaceAll("\r", "").split("\n");
    let firstReadTextLine = -1;
    let result = 0;
    //#region 逐行读取属性 并且验证
    for (let i = 0; i < strs.length; i++, firstReadTextLine++) {
      let Element = strs[i];
      if (Element !== "") {
        result = firstReadTextLine * 1 + 2;
        //做的是读属性操作
        Element = Element.replaceAll("\t", ""); //这里排除掉
        //排除掉用 中文状态的 ：
        if (Element.indexOf("：").length >= 0) {
          CNotification.openWarning(
            t("tb_check_fileNo") + result + t("tb_symbol_en")
          );
          resetting();
          return;
        }
        //排除掉 : 分隔后 不存在值的
        Element = Element.split(":");
        if (Element.length < 2) {
          CNotification.openWarning(
            t("tb_check_fileNo") + result + t("tb_file_line_valid")
          );
          resetting();
          return;
        }
        let ObjKey = Element[0];
        let ObjVal = Element[1];
        //排除掉没有出现过的属性
        if (!addFormData.value.hasOwnProperty(ObjKey)) {
          CNotification.openWarning(
            t("tb_check_fileNo") +
              result +
              t("tb_file_line_valid") +
              "【" +
              ObjKey +
              "】"
          );
          resetting();
          return;
        }
        newTarget[ObjKey] = ObjVal;
      } else {
        break; //这里找到第一个空格行的位置
      }
    }
    //#endregion

    let lastReadTextLine = firstReadTextLine + 1;
    //#region 其他错误排除
    //这里排除掉属性和底下的矩阵可能出现多个回车行的问题
    for (let i = firstReadTextLine; i < strs.length; i++, lastReadTextLine++) {
      const Element = strs[i];
      if (Element !== "") {
        //这里找到最后一个空格行的位置
        break;
      }
    }
    lastReadTextLine += 1; //移动到矩阵的那一行
    //判断一下接下来的必要属性row col是否存在
    if (newTarget.hasOwnProperty("ROWCT") === false) {
      CNotification.openWarning(t("tb_file_error3"));
      resetting();
      return;
    }
    if (newTarget.hasOwnProperty("COLCT") === false) {
      CNotification.openWarning(t("tb_file_error2"));
      resetting();
      return;
    }
    if (!newTarget.hasOwnProperty("ROWCT")) {
      newTarget.ROWCT = newTarget["ROWCT"] * 1;
    }
    if (!newTarget.hasOwnProperty("COLCT")) {
      newTarget.COLCT = newTarget["COLCT"] * 1;
    }
    if (!newTarget.hasOwnProperty("CUST_ID")) {
      newTarget.CUST_ID = newTarget["CUST_ID"];
    }
    if (!newTarget.hasOwnProperty("goodBin")) {
      newTarget.goodBin = newTarget["GoodBinCode"];
    }
    if (!newTarget.hasOwnProperty("PRDCT")) {
      newTarget.PRDCT = newTarget["PRDCT"];
    }
    if (!newTarget.hasOwnProperty("DEVICE_ID")) {
      newTarget.DEVICE_ID = newTarget["DEVICE_ID"];
    }
    //判断一下 文件用哪个去做行和列
    let Row = newTarget.ROWCT;
    let Col = newTarget.COLCT;

    //#endregion
    let newBIN_LIST = []; //矩阵数据放这里
    //从第1行读到最后一行 然后验证数据的合法性 是否出现Row，Col和文件里面的不同
    let MapRowNow = 0; //当前在Map图的第几行
    for (let j = lastReadTextLine; j < strs.length; j++, MapRowNow++) {
      const Elements = strs[j];
      if (Elements === "") {
        break;
      }
      if (Elements.length != Col) {
        CNotification.openWarning(
          t("tb_menu_wafer_txt1") +
            (j + 1) +
            t("tb_menu_wafer_txt2") +
            MapRowNow +
            t("tb_menu_wafer_txt3")
        );
        resetting();
        return;
      }
      newBIN_LIST += Elements;
    }
    if (MapRowNow != Number(Row)) {
      CNotification.openWarning(t("tb_file_error1"));
      resetting();
    }
    newTarget.VERSION = 1;
    newTarget.BIN_LIST = newBIN_LIST;
    newTarget.ORIGIN_BINLIST = newBIN_LIST;

    let p = newTarget.goodBin;
    let badQty = 0;
    for (let index = 0; index < newBIN_LIST.length; index++) {
      if (
        !p.includes(newTarget.BIN_LIST[index]) &&
        newTarget.BIN_LIST[index] != "."
      ) {
        badQty++;
      }
    }
    // newTarget.PRDCT = goodQty;
    newTarget.DEFECT = badQty;

    addFormData.value = newTarget;
    WaferMapData.value = {
      waferid: "",
      row: Number(Row),
      column: Number(Col),
      sourceText: newBIN_LIST,
      goodBin: newTarget.goodBin,
      isShowLoacation: true, //显示坐标
    };
    addFormData_FileList.value = [{ fileName: file.name }];
    //BIN_LIST
  };
  return false;
};
//将当前的图提交
const handleAddFormSubmit = () => {
  // this.addFormData.EVENT_USER = JSON.parse(sessionStorage.User).user_id;
  request({
    method: "post",
    url: Insert,
    reqData: {
      ...addFormData.value,
    },
  }).then((res) => {
    if (!res.data.IsOk) {
      CNotification.openWarning(res.data.Msg);
      console.log(res.msg);
    } else {
      addModalFlg.value = false;
      CNotification.openSuccess(t("colorset_add_ok"));
      console.log(res.data.Msg);
      addFormData.value = {};
      WaferMapData.value = {};
      addFormData_FileList.value = "";
      reloadPage();
    }
  });
};

//#region 其他
//只负责重新获取数据 不做其他逻辑
const reloadPage = () => {
  getData();
};
//#endregion
</script>

<template>
  <div>
    <!-- WaferMap查询 -->
    <el-container style="height: 100%" class="elContainer">
      <el-header style="height: auto">
        <vxe-form
          ref="SearchFomrRef"
          :data="SearchFormData"
          @submit="handleSearch"
          class="vxeSearch"
          :rules="searchFormDataRules"
        >
          <vxe-form-item :title="t('tb_strip_trace_waferId')" field="WAFER_ID">
            <template v-slot>
              <vxe-input
                v-model="SearchFormData.WAFER_ID"
                style="width: 120px; min-width: 120px"
                :placeholder="t('tb_entet_wafer_id')"
              >
              </vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('tb_wafer_lotLinkWafer_custId')"
            field="CUST_ID"
          >
            <template v-slot>
              <vxe-input
                v-model="SearchFormData.CUST_ID"
                style="width: 120px; min-width: 120px"
                :placeholder="t('tb_enter_cust_id_0001')"
              >
              </vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('frm_item_recipe_download_lotId')"
            field="LOT_ID"
          >
            <template v-slot>
              <vxe-input
                v-model="SearchFormData.LOT_ID"
                style="width: 120px; min-width: 120px"
                :placeholder="t('Strip_Edit_Message_02')"
              >
              </vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('tb_version')"
            field="VERSION"
            reset-value=""
          >
            <template v-slot>
              <vxe-input
                type="number"
                v-model="SearchFormData.VERSION"
                min="1"
                clearable
                :placeholder="t('input_version')"
                style="width: 120px; min-width: 60px"
              >
              </vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item>
            <vxe-button type="submit">{{ t("frm_item_query") }}</vxe-button>
            <vxe-button @click="handleReset">{{ t("f_rest") }}</vxe-button>
            <vxe-button @click="handleImportantShow">{{
              t("btn_upload")
            }}</vxe-button>
          </vxe-form-item>
        </vxe-form>
      </el-header>

      <el-main style="height: auto">
        <vxe-table
          border
          show-overflow
          keep-source
          highlight-current-row
          highlight-hover-row
          ref="xTable"
          align="center"
          resizable
          auto-resize
          :data="tableData"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            showStatus: true,
            autoClear: false,
          }"
        >
          <vxe-column
            type="seq"
            :title="t('a_log_seq')"
            fixed="left"
          ></vxe-column>
          <vxe-column
            field="WAFER_ID"
            :title="t('tb_strip_trace_waferId')"
            min-width="120"
          ></vxe-column>
          <vxe-column
            field="CUST_ID"
            :title="t('tb_wafer_lotLinkWafer_custId')"
            min-width="100"
          ></vxe-column>
          <vxe-column
            field="EQP_ID"
            :title="t('frm_item_eqpId')"
            min-width="130"
          ></vxe-column>
          <vxe-column
            field="VERSION"
            :title="t('tb_version')"
            min-width="50"
          ></vxe-column>
          <vxe-column
            field="LOT_ID"
            :title="t('frm_item_recipe_download_lotId')"
            min-width="200"
          ></vxe-column>
          <vxe-column
            field="DEVICE_ID"
            :title="t('frm_item__devuceId')"
            min-width="110"
          ></vxe-column>
          <vxe-column
            field="FNLOC"
            :title="t('tb_wafer_lotLinkWafer_fnLoc')"
            min-width="100"
          ></vxe-column>
          <vxe-column
            field="PRDCT"
            :title="t('tb_wafer_lotLinkWafer_prdCt')"
            min-width="100"
          ></vxe-column>
          <vxe-column
            field="ROWCT"
            :title="t('frm_item_strip_generate_rows')"
            width="80"
          ></vxe-column>
          <vxe-column
            field="COLCT"
            :title="t('frm_item_strip_generate_columns')"
            width="80"
          ></vxe-column>
          <vxe-column field="right" :title="t('tb_col_action')" width="180">
            <template #default="{ row }">
              <vxe-button type="button" @click="handlePreViewShow(row)">{{
                t("bt_search_waferPre")
              }}</vxe-button>
            </template>
          </vxe-column>
        </vxe-table>
      </el-main>

      <el-footer>
        <vxe-pager
          class="elContainer"
          :loading="loading"
          :current-page="tablePage.Page"
          :page-size="tablePage.Size"
          :total="tablePage.totalResult"
          @page-change="handlePageChange"
        >
        </vxe-pager>
      </el-footer>
    </el-container>
    <vxe-modal
      v-model="addModalFlg"
      :title="t('import_chip')"
      show-zoom
      width="80%"
      height="90%"
      resize
      position="center"
      :fullscreen="false"
      :destroy-on-close="true"
      @close="handleAddModalHide"
    >
      <vxe-form
        class="elContainer"
        ref="AddFormRef"
        :data="addFormData"
        @submit="handleAddFormSubmit"
        :rules="addFormRules"
        title-align="right"
        aria-readonly=""
        title-colon
      >
        <div>
          <vxe-form-item :title="t('tb_strip_trace_waferId')" field="WAFER_ID">
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.WAFER_ID"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('tb_wafer_lotLinkWafer_custId')"
            field="CUST_ID"
          >
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.CUST_ID"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="t('frm_item_eqpId')" field="EQP_ID">
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.EQP_ID"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="t('frm_item__devuceId')" field="DEVICE_ID">
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.DEVICE_ID"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('frm_item_strip_generate_rows')"
            field="ROWCT"
          >
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.ROWCT"
                style="width: 80px; min-width: 80px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('frm_item_wafer_lotLinkWafer_fnLoc')"
            field="FNLOC"
            style="margin-left: 12px"
          >
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.FNLOC"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('tb_wafer_lotLinkWafer_prdCt')"
            field="PRDCT"
            style="margin-left: 12px"
          >
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.PRDCT"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="t('frm_item_DEFECT')" field="DEFECT">
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.DEFECT"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('frm_item_recipe_download_lotId')"
            field="LOT_ID"
          >
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.LOT_ID"
                style="width: 110px; min-width: 110px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('frm_item_strip_generate_columns')"
            field="COLCT"
          >
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.COLCT"
                style="width: 80px; min-width: 80px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="t('tb_version')" field="VERSION">
            <template v-slot>
              <vxe-input
                disabled
                v-model="addFormData.VERSION"
                style="width: 80px; min-width: 80px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="t('tg_sfm_filename')"
            title-colon
            style="margin-left: 13px"
          >
            <template v-if="addFormData_FileList.length > 0" #default>
              {{ addFormData_FileList[0].fileName }}
            </template>
          </vxe-form-item>
          <vxe-form-item :span="12">
            <el-upload
              action=""
              list-type="text"
              accept="text/plain"
              :show-file-list="false"
              :before-upload="handleAddFormImportant"
              :file-list="addFormData_FileList"
            >
              <vxe-button>{{ t("btn_upload") }}txt</vxe-button>
            </el-upload>
            <vxe-button type="submit" :disabled="addFormData.WAFER_ID === ''">{{
              t("confirm_import")
            }}</vxe-button>
            <vxe-button @click="resetting">{{ t("f_rest") }}</vxe-button>
          </vxe-form-item>
        </div>
      </vxe-form>
      <el-divider content-position="center">{{
        t("mu_wafer_map_view")
      }}</el-divider>
      <div>
        <CWafer
          id="waferMapView"
          :isCross="true"
          :waferMapData="WaferMapData"
          :isTrace="true"
          :interactive="true"
        />
      </div>
    </vxe-modal>

    <vxe-modal
      v-model="preViewModalFlg"
      :title="t('map_preview')"
      show-zoom
      width="60%"
      height="60%"
      resize
      position="center"
      :fullscreen="false"
      destroy-on-close
    >
      <vxe-form
        ref="preViewFormRef"
        :data="preViewFormData"
        title-align="right"
        aria-readonly=""
        title-colon
      >
        <vxe-form-item
          :title="t('tb_strip_trace_waferId')"
          field="WAFER_ID"
          :span="5"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.WAFER_ID"
            style="width: 110px; min-width: 110px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
          :span="5"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.CUST_ID"
            style="width: 80px; min-width: 80px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item_eqpId')" field="EQP_ID" :span="5">
          <vxe-input
            disabled
            v-model="preViewFormData.EQP_ID"
            style="width: 130px; min-width: 130px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item__devuceId')"
          field="DEVICE_ID"
          :span="5"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.DEVICE_ID"
            style="width: 70px; min-width: 70px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_recipe_download_lotId')"
          field="LOT_ID"
          :span="4"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.LOT_ID"
            style="width: 110px; min-width: 110px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_prdCt')"
          field="PRDCT"
          :span="4"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.PRDCT"
            style="width: 70px; min-width: 70px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_fnLoc')"
          field="FNLOC"
          :span="4"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.FNLOC"
            style="width: 80px; min-width: 80px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('frm_item_DEFECT')" field="DEFECT" :span="4">
          <vxe-input
            disabled
            v-model="preViewFormData.DEFECT"
            style="width: 70px; min-width: 70px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_strip_generate_rows')"
          field="ROWCT"
          :span="4"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.ROWCT"
            style="width: 70px; min-width: 70px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_strip_generate_columns')"
          field="COLCT"
          :span="4"
        >
          <vxe-input
            disabled
            v-model="preViewFormData.COLCT"
            style="width: 70px; min-width: 70px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_version')" field="VERSION" :span="4">
          <vxe-input
            disabled
            v-model="preViewFormData.VERSION"
            style="width: 70px; min-width: 70px"
          ></vxe-input>
        </vxe-form-item>
      </vxe-form>
      <div style="width: 100%; height: 100%">
        <CWafer
          id="waferMapShow"
          :waferMapData="WaferMapDataPreView"
          :isCross="true"
          :isTrace="true"
          :interactive="true"
        ></CWafer>
      </div>
    </vxe-modal>
  </div>
</template>

<style lang="scss" scoped>
.vxeSearch {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.elContainer {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.waferPreview {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
</style>
