<script setup>
  import { ref } from "vue";
  import WaferMap from "../../waferMapPage/component/Wafer.vue";
  import CNotification from "@/widgets/__notification";
  import { request } from "@lcp/xrenderer/utils/index.js";
  import { QueryWaferMapWaferMapView } from "./api";
  import { I18n } from "@lcp/xrenderer/hooks/index.js";
  const { t } = I18n.useTranslate();

  //Map图数据
  const WaferMapData = ref({
    waferid: "",
    row: 0,
    column: 0,
    sourceText: "",
    goodBin: [],
    badColor: null,
    goodColor: null,
    borderWidth: null,
  });
  //展示数据
  const MyFormData = ref({});
  //查询表单
  const SearchFormData = ref({
    WAFER_ID: "FUB193-03",
    CUST_ID: "LSN",
  });
  // 查询条件空值校验
  const searchFormDataRules = ref({
    WAFER_ID: [{ required: true, message: t("waferid_must") }],
    CUST_ID: [{ required: true, message: t("custid_must") }],
  })
  const selectedBCEQU = ref([])
  // 好品编码下拉框
  const bcequList = ref([]);

  const getData = () => {
    clearWafer()
    request({
      method: "get",
      url: QueryWaferMapWaferMapView,
      reqData: { 
        waferId: SearchFormData.value.WAFER_ID,
        custId: SearchFormData.value.CUST_ID
      },
    }).then((res) => {
      console.log(res)
      if (res.data.waferdata === null) {
        clearWafer();
        CNotification.openWarning(t('tb_no_data'))
        return;
      }
      CNotification.openSuccess(t('alert_querySuccess'))
      WaferMapData.value = {
        waferid: res.data.waferdata.WAFER_ID,
        row: res.data.waferdata.ROWCT,
        column: res.data.waferdata.COLCT,
        sourceText: res.data.waferdata.BIN_LIST,
        goodBin: res.data.waferGoodCode.split(""),
        isShowLoacation: true, //显示坐标
        badColor: null,
        goodColor: null,
        borderWidth: 1,
      };
      bcequList.value = res.data.lstCodes
      selectedBCEQU.value = ["1"]
      console.log(bcequList.value)
      //去掉过大的数据
      // delete res.list[0].BIN_LIST;
      MyFormData.value = res.data.waferdata;
    })
  };
  const clearWafer = () => {
    WaferMapData.value = {
      waferid: "",
      row: 0,
      column: 0,
      sourceText: "",
      goodBin: [],
      badColor: null,
      goodColor: null,
      borderWidth: null,
    };
    MyFormData.value = {};
    selectedBCEQU.value = ""
  };
  const goodQtyChange = () => {
    let p = selectedBCEQU.value;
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
    WaferMapData.value.goodBin = p;
  };

</script>


<template>
  <!-- WaferMap预览  -->
    <vxe-form
      ref="SearchFomrRef"
      style="padding: 0 5px; width: 100%"
      @submit="getData"
      :data="SearchFormData"
      class="vxeForm"
      :rules="searchFormDataRules"
    >
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_waferId')"
          field="WAFER_ID"
          reset-value=""
        >
          <vxe-input v-model="SearchFormData.WAFER_ID"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="t('tb_wafer_lotLinkWafer_custId')"
          field="CUST_ID"
          reset-value=""
        >
          <vxe-input
            v-model="SearchFormData.CUST_ID"
            style="width: 150px; min-width: 80px"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button type="submit">{{ t('frm_item_query') }}</vxe-button>
        </vxe-form-item>
    </vxe-form>

    <vxe-form :data="MyFormData" class="vxeForm" style="padding: 0 0 0 5px; width: 100%">
      <vxe-form-item
        :title="t('tb_wafer_lotLinkWafer_waferId')"
        field="WAFER_ID"
      >
        <el-tag type="info" class="tag">{{ MyFormData.WAFER_ID }}</el-tag>
      </vxe-form-item>
      <vxe-form-item
        :title="t('tb_wafer_lotLinkWafer_custId')"
        field="CUST_ID"
      >
        <el-tag type="info" class="tag">{{ MyFormData.CUST_ID }}</el-tag>
      </vxe-form-item>
      <vxe-form-item
        :title="t('tb_eqp_id')"
        field="EQP_ID"
      >
        <el-tag type="info" class="tag">{{ MyFormData.EQP_ID }}</el-tag>
      </vxe-form-item>
      <vxe-form-item :title="t('tb_wafer_rows')" field="ROWCT">
        <el-tag type="info" class="tag" style="min-width: 150px">{{ MyFormData.ROWCT }}</el-tag>
      </vxe-form-item>
      <vxe-form-item :title="t('tb_wafer_colct')" field="COLCT" >
        <el-tag type="info" class="tag" style="min-width: 150px">{{ MyFormData.COLCT }}</el-tag>
      </vxe-form-item>
      <vxe-form-item
        :title="t('tb_wafer_lotLinkWafer_lotId')"
        field="LOT_ID"
      >
        <el-tag type="info" class="tag">{{ MyFormData.LOT_ID }}</el-tag>
      </vxe-form-item>
      <vxe-form-item
        :title="t('frm_item__devuceId')"
        field="DEVICE_ID"
      >
        <el-tooltip
          :disabled="false"
          :content="MyFormData.DEVICE_ID"
          placement="bottom"
          effect="light"
          v-if="MyFormData.DEVICE_ID != undefined"
        >
          <el-tag type="info" class="tag">{{ MyFormData.DEVICE_ID }}</el-tag>
        </el-tooltip>
        <el-tag type="info" class="tag" v-else>{{ MyFormData.DEVICE_ID }}</el-tag>
      </vxe-form-item>

      <vxe-form-item
        :title="t('tb_wafer_event_time')"
        field="EVENT_TIME"
      >
        <el-tag type="info" class="tag">{{ MyFormData.EVENT_TIME }}</el-tag>
      </vxe-form-item>
      <vxe-form-item
        :title="t('tb_wafer_lotLinkWafer_prdCt')"
        field="PRDCT"
      >
        <el-tag type="info" class="tag">{{ MyFormData.PRDCT }}</el-tag>
      </vxe-form-item>
      <vxe-form-item
        :title="t('tb_version')"
        field="VERSION"
        
      >
        <el-tag type="info" class="tag">{{ MyFormData.VERSION }}</el-tag>
      </vxe-form-item>
      <vxe-form-item :title="t('tb_good_bc')" field="cmbBCEQUlstCodes">
        <vxe-select
          style="width: 150px; height: 30px"
          multiple
          v-model="selectedBCEQU"
          @change="goodQtyChange"
        >
          <vxe-option
            v-for="(item, index) in bcequList"
            :key="index"
            :value="item"
            :label="item"
          ></vxe-option
        ></vxe-select>
      </vxe-form-item>
    </vxe-form>

    <WaferMap
      :isCross="true"
      :wafermapdata="WaferMapData"
      :isTrace="true"
      :interactive="true"
      :isShowLocation="true"
    />
</template>

<style type="scss" scoped>
.tag {
  width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
}
</style>