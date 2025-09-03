<script setup>
import { ref } from "vue";
import CNotification from "@/widgets/__notification";
import { components } from "@lcp/xwidgets";

const { CWafer } = { ...components };
import { Hooks, Utils } from "@lcp/xrenderer";
import {
  WaferMapWaferMapViewEdit,
  GetWaferMapTopnew,
  GetBinColorbyroule_id,
  GetAllBinColorInfo,
} from "./api";

const { I18n } = Hooks;
const { request } = Utils;
const { t } = I18n.useTranslate();

const waferMapEdit = ref(null);
const SearchFomrRef = ref(null);
const picDiePos = ref(null);

//是否处于编辑状态
const editing = ref(false);
const disabled = ref(false);
//#region 1.页面数据
const colorList = ref([]); //颜色规则的List
const colorRule = ref({
  //当前的颜色规则
  rightColor: 0x00cc00,
  faultColor: 0xff0000,
  defaultColor: 0xffffff,
});
//展示数据
const MyFormData = ref({});

//Map图数据
const WaferMapData = ref({
  waferid: "",
  row: 0,
  column: 0,
  sourceText: "",
  goodBin: [],
  isShowLoacation: true, //显示坐标
  goodColor: null,
  badColor: null,
});
//操作步骤
const OptRecord = ref([]);
//#endregion

//#region 表单
const SearchFormData = ref({
  WAFER_ID: "WGRYN011ESE3",
  CUST_ID: "S0001",
});
//#endregion

//#region 规则
const SearchRules = ref({
  WAFER_ID: [{ required: true, message: t("waferid_must") }],
  CUST_ID: [{ required: true, message: t("custid_must") }],
});
//#endregion
const modifyCode = ref(undefined);
const targetCode = ref(undefined);
const goodCodes = ref(undefined);
const nullBinCode = ref(undefined);
//追溯坐标输入
const selectedBin = ref({
  x: "",
  y: "",
});
const ToolsFormData = ref({
  ROULE_ID: "", //颜色的规则
});
const wafer = ref({
  x: null,
  y: null,
});

const initList = () => {
  request({
    method: "get",
    url: GetAllBinColorInfo,
    reqData: {
      roule_id: "",
      bin_key: "",
    },
  }).then((res) => {
    console.log(res);
    colorList.value = res.data.records.map((item) => {
      return {
        id: item.ROULE_ID,
        value: item.ROULE_ID,
        label: item.ROULE_ID,
      };
    });
    console.log(colorList.value);
  });
};
initList();

const getData = () => {
  // waferID custID 空值校验

  request({
    method: "get",
    url: GetWaferMapTopnew,
    reqData: {
      waferId: SearchFormData.value.WAFER_ID,
      custId: SearchFormData.value.CUST_ID,
    },
  }).then((res) => {
    if (res.data.list.length === 0) {
      clearWafer();
      MyFormData.value = {};
      CNotification.openWarning(t("tb_no_data"));
      return;
    }
    WaferMapData.value = {
      waferid: res.data.list[0].WAFER_ID,
      row: res.data.list[0].ROWCT,
      column: res.data.list[0].COLCT,
      sourceText: res.data.list[0].BIN_LIST,
      goodBin: res.data.waferGoodCode.split(""),
      isShowLoacation: true, //显示坐标
      goodColor: null,
      badColor: null,
    };
    modifyCode.value = res.data.lstCodes.map((item) => {
      return { id: item, value: item, label: item };
    });
    console.log(modifyCode.value);
    nullBinCode.value = ".";
    (goodCodes.value = res.data.waferGoodCode),
      //去掉过大的数据
      delete res.data.list[0].BIN_LIST;
    MyFormData.value = res.data.list[0];
    OptRecord.value = [];
  });
};

const handleSearch = () => {
  getData();
};

//重置表单
const handleReset = () => {
  editing.value = false;
  MyFormData.value = {};
  OptRecord.value = [];
  clearWafer();
  SearchFormData.value = {};
};

//提交修改
const handleSubmitEdit = () => {
  //取消编辑状态
  editing.value = false;
  if (OptRecord.value.length === 0) {
    CNotification.openWarning(t("no_changes")); //"没有做任何更改"
    return;
  }
  let new_BIN_LIST = WaferMapData.value.sourceText.split("");
  OptRecord.value.forEach((item) => {
    new_BIN_LIST[item.index * 1] = item.targetCode;
  });
  //计算良品颗数
  let p = WaferMapData.value.goodBin;
  let goodQty = 0;
  for (let index = 0; index < WaferMapData.value.sourceText.length; index++) {
    if (
      p.includes(WaferMapData.value.sourceText[index]) &&
      WaferMapData.value.sourceText[index] != "."
    ) {
      goodQty++;
    }
  }
  MyFormData.value.PRDCT = goodQty;
  const submitData = {
    ...MyFormData.value,
    BIN_LIST: new_BIN_LIST.join(""),
  };
  request({
    method: "post",
    url: WaferMapWaferMapViewEdit,
    reqData: {
      ...submitData,
    },
  }).then((res) => {
    if (res.data.IsOk) {
      CNotification.openSuccess(t("alert_strip_edit_07"));
      OptRecord.value = [];
      clearWafer();
      getData();
    } else {
      CNotification.openWarning(t("Edit_failed"));
    }
    //重置targetCode
    targetCode.value = undefined;
  });
};

//重置修改
const handleResetEdit = () => {
  OptRecord.value = [];
  clearWafer();
  getData();
  //重置targetCode
  targetCode.value = undefined;
};

//配置开始改编为修改状态
const ConfigUpdate = () => {
  if ((WaferMapData.value.sourceText ?? "").trim() === "") {
    CNotification.openWarning(t("tb_query_wafer")); //"请查询出需要修改的wafer"
    return;
  }
  editing.value = true;
  //重置targetCode
  targetCode.value = undefined;
};

//#region 与子组件的交互
const PointClick = (picDiePos) => {
  wafer.value = {
    x: picDiePos.relativeOriginDie.dieX,
    y: picDiePos.relativeOriginDie.dieY,
  };
  editDie([
    {
      dieX: picDiePos.dieOriginPos.dieX,
      dieY: picDiePos.dieOriginPos.dieY,
      index: picDiePos.index,
    },
  ]);
};

//选中Die
const editDie = (dies = []) => {
  if (!editing.value || !targetCode.value) {
    return;
  }
  if (targetCode.value === WaferMapData.value.sourceText[picDiePos.index]) {
    CNotification.openWarning(t("tb_data_wafer_same"));
    return;
  }
  let targetColor = null;
  if (WaferMapData.value.goodBin.indexOf(targetCode.value) > -1) {
    targetColor = WaferMapData.value.goodColor ?? "#00cc00";
  } else if (nullBinCode.value === targetCode.value) {
    targetColor = "#ffffff";
  } else {
    targetColor = WaferMapData.value.badColor ?? "#ff0000";
  }
  dies.forEach((die) => {
    die.targetCode = targetCode.value;
    waferMapEdit.value.setDieColor(die.dieX, die.dieY, targetColor, "#000000");
    OptRecord.value.push(die);
  });
};

const dbClick = (picDiePos) => {
  console.log(OptRecord.value, "jiu");
  const isSelected =
    OptRecord.value.filter((v) => v.index === picDiePos.index).length > 0;
  if (!isSelected) {
    //没有框选过
    return;
  }
  let targetColor = null;
  if (
    WaferMapData.value.goodBin.indexOf(
      WaferMapData.value.sourceText[picDiePos.index]
    ) > -1
  ) {
    targetColor = WaferMapData.value.goodColor ?? "#00cc00";
  } else if (
    nullBinCode.value === WaferMapData.value.sourceText[picDiePos.index]
  ) {
    targetColor = "#ffffff";
  } else {
    targetColor = WaferMapData.value.badColor ?? "#ff0000";
  }
  waferMapEdit.value.setRawDieColor(
    picDiePos.dieX,
    picDiePos.dieY,
    targetColor
  );
  let temData = OptRecord.value.filter((item) => item.index != picDiePos.index);
  OptRecord.value = temData;
};
//#endregion
//Die预览
const queryPosition = () => {
  if (selectedBin.value.x === "") {
    CNotification.openWarning(t("tb_enter_rows"));
    return;
  }
  if (selectedBin.value.y === "") {
    CNotification.openWarning(t("tb_entering_cols"));
    return;
  }
  let dieOriginPos = {
    dieX: selectedBin.value.x * 1 - 1,
    dieY: selectedBin.value.y * 1 - 1,
  };
  waferMapEdit.value.setPrePositionShow(dieOriginPos);
};
//清空wafer图
const clearWafer = () => {
  WaferMapData.value = {
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
    isShowLoacation: true, //显示坐标
    goodColor: null,
    badColor: null,
  };
  waferMapEdit.value.resetWafer();
};
//切换图的颜色
const handleChangeWaferMap = () => {
  request({
    method: "get",
    url: GetBinColorbyroule_id,
    reqData: {
      roule_id: ToolsFormData.value.ROULE_ID,
    },
  }).then((res) => {
    console.log(res);
    if (!res.data.IsOk) {
      CNotification.openWarning(t("color_error"));
      return;
    }
    const ALLcolorList = res.data.list;
    if (ToolsFormData.value.ROULE_ID != "") {
      ALLcolorList.forEach((item) => {
        if (
          item.BIN_KEY === "BIN1" &&
          item.ROULE_ID === ToolsFormData.value.ROULE_ID
        ) {
          WaferMapData.value.badColor = item.COLOR;
        }
        if (
          item.BIN_KEY === "BIN2" &&
          item.ROULE_ID === ToolsFormData.value.ROULE_ID
        ) {
          WaferMapData.value.goodColor = item.COLOR;
        }
      });
    }
  });
};
</script>

<template>
  <!-- WaferMap编辑图 -->
  <div>
    <div>
      <vxe-form
        ref="SearchFomrRef"
        :rules="SearchRules"
        title-align="left"
        title-width="auto"
        style="height: auto"
        :data="SearchFormData"
        @submit="handleSearch"
        class="vxeSearch"
      >
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_waferId')"
          field="WAFER_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.WAFER_ID"
            style="width: 150px; min-width: 150px"
            :placeholder="t('frm_item_strip_trace_desc')"
          ></vxe-input
        ></vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.CUST_ID"
            style="width: 150px; min-width: 150px"
            :placeholder="t('frm_item_strip_trace_desc')"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button type="submit">{{ t("btn_enum_query") }}</vxe-button>
          <vxe-button @click="handleReset">{{ t("f_rest") }}</vxe-button>
        </vxe-form-item>
      </vxe-form>
    </div>

    <div>
      <vxe-form
        :data="MyFormData"
        :custom-layout="true"
        class="vxeFormData"
        style="height: auto"
      >
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_waferId')"
          field="WAFER_ID"
        >
          <el-tag type="info" class="tag">{{ MyFormData.WAFER_ID }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
        >
          <el-tag type="info" class="tag">{{ MyFormData.CUST_ID }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_eqpId')"
          field="EQP_ID"
        >
          <el-tag type="info" class="tag">{{ MyFormData.EQP_ID }}</el-tag>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_wafer_rows')" field="ROWCT">
          <el-tag type="info" class="tag" style="min-width: 150px">{{
            MyFormData.ROWCT
          }}</el-tag>
        </vxe-form-item>
        <vxe-form-item :title="t('tb_wafer_colct')" field="COLCT">
          <el-tag type="info" class="tag" style="min-width: 150px">{{
            MyFormData.COLCT
          }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_lotId')"
          field="LOT_ID"
        >
          <el-tag type="info" class="tag">{{ MyFormData.LOT_ID }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_fnLoc')"
          field="FNLOC"
        >
          <el-tag type="info" class="tag">{{ MyFormData.FNLOC }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_devuceId')"
          field="DEVICE_ID"
        >
          <el-tooltip
            :disabled="disabled"
            :content="MyFormData.DEVICE_ID"
            placement="bottom"
            effect="light"
            v-if="MyFormData.DEVICE_ID != undefined"
          >
            <el-tag type="info" class="tag">{{ MyFormData.DEVICE_ID }}</el-tag>
          </el-tooltip>
          <el-tag type="info" class="tag" v-else>{{
            MyFormData.DEVICE_ID
          }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_prdCt')"
          field="PRDCT"
        >
          <el-tag type="info" class="tag">{{ MyFormData.PRDCT }}</el-tag>
        </vxe-form-item>
        <vxe-form-item
          :title="t('frm_item_wafer_lotLinkWafer_eventTime')"
          field="EVENT_TIME"
        >
          <el-tag type="info" class="tag">{{ MyFormData.EVENT_TIME }}</el-tag>
        </vxe-form-item>

        <div v-if="!editing">
          <vxe-form-item>
            <vxe-button
              style="width: 100px"
              status="primary"
              :content="t('tb_menu_edit')"
              @click="ConfigUpdate"
            ></vxe-button>
          </vxe-form-item>
          <vxe-form-item title="X">
            <vxe-input
              v-model="wafer.x"
              style="width: 100px"
              disabled
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="Y">
            <vxe-input
              v-model="wafer.y"
              style="width: 100px"
              disabled
            ></vxe-input>
          </vxe-form-item>
        </div>

        <div v-if="editing">
          <vxe-form-item class="vxe-frm-item" size="middle" title="DefectCode">
            <vxe-select
              v-model="targetCode"
              style="width: 100px"
              @change="
                () => $refs.waferMapEdit && $refs.waferMapEdit.clearSelectDies()
              "
            >
              <vxe-option
                v-for="item in modifyCode"
                :key="item.id"
                :value="item.value"
                :label="item.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item>
            <vxe-button
              style="width: 100px"
              status="info"
              :content="t('bt_restore')"
              @click="handleResetEdit"
            ></vxe-button>
          </vxe-form-item>
          <vxe-form-item>
            <vxe-button
              style="width: 100px"
              status="success"
              :content="t('btn_save')"
              @click="handleSubmitEdit"
            ></vxe-button>
          </vxe-form-item>
          <vxe-form-item :title="t('tb_wafer_history_rowCt')" v-if="editing">
            <vxe-input
              style="width: 80px"
              v-model="selectedBin.x"
              type="number"
              min="1"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="t('tb_wafer_lotLinkWafer_colCt')"
            v-if="editing"
          >
            <vxe-input
              style="width: 80px"
              v-model="selectedBin.y"
              type="number"
              min="1"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item>
            <vxe-button
              style="width: 100px"
              status="primary"
              :content="t('frm_item_strip_trace_preview')"
              @click="queryPosition"
            ></vxe-button>
          </vxe-form-item>
          <vxe-form-item
            field="ROULE_ID"
            :title="t('frm_item_rouleid')"
            v-if="editing"
          >
            <vxe-select
              v-model="ToolsFormData.ROULE_ID"
              style="width: 120px; min-width: 120px; margin-right: 10px"
              size="middle"
            >
              <vxe-option :label="t('colorset_default')" value=""></vxe-option>
              <vxe-option
                v-for="item in colorList"
                :key="item.id"
                :label="item.label"
                :value="item.value"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item>
            <vxe-button
              type="button"
              status="success"
              @click="handleChangeWaferMap"
              >{{ t("tg_cubmit_color") }}</vxe-button
            >
          </vxe-form-item>
          <vxe-form-item title="X">
            <vxe-input
              v-model="wafer.x"
              style="width: 100px"
              disabled
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="Y">
            <vxe-input
              v-model="wafer.y"
              style="width: 100px"
              disabled
            ></vxe-input>
          </vxe-form-item>
        </div>
      </vxe-form>
    </div>

    <div>
      <CWafer
        ref="waferMapEdit"
        id="waferMapEdit"
        :isEdit="true"
        :isCross="false"
        :waferMapData="WaferMapData"
        :isTrace="true"
        :isMultiple="!!(editing && targetCode)"
        :isFrameSelection="!!(editing && targetCode)"
        @dieclick="PointClick"
        @dbClick="dbClick"
        @frameSelect="
          (dies) => {
            editDie(dies);
          }
        "
        @rightClick="OptRecord = []"
      />
    </div>
  </div>
</template>

<style scoped>
.tag {
  min-width: 150px;
  max-width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
}
.vxeSearch {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
.vxeFormData {
  background: var(--el-bg-color);
  color: var(--el-text-color-regular);
}
</style>
