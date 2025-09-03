<script setup>
//strip生成页面的弹框内容
import { onMounted, ref, reactive, toRef, watch } from "vue";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
import { Utils } from "@lcp/xrenderer";
import { components } from "@lcp/xwidgets";
import CNotification from "../../__notification/index.js";

import { ElMessageBox } from "element-plus";
import * as XLSX from "xlsx";

const { request } = Utils;
const { WidgetRegister } = Registers;
const { CStrip } = { ...components };
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t,
  scopedData,
  methods,
  events: { rowclick: rowClickHandler, rowdbclick: rowDbClickHandler },
} = WidgetRegister.registCommon(Definition, props);

const refStripId = toRef(props, "stripId");

const tableData = ref([]);

const lotId = ref("");

const stripId = ref("");
const eqpId = ref("");
const rows = ref();
const columns = ref();
const block = ref();
//For StripMap Generate
const stripMapList = ref([]);

const stripEqpInfo = ref({
  lot_CurrPass: "",
  lot_TotalPass: "",
  lot_CurrModelId: "",
  lot_CurrEqpType: "",
  lot_LotOrderLine: "",
  lot_StripEqpId: "",
});

//基板图数据
const stripMapData = ref({});

//新生成的基板图数据
const generateStripData = ref({});
//生成新基板的colormapping
const colormapping = ref();
//生成新基板的编码
const generateCode = ref("");

const sourceText = ref("");

//根据基板编号获取基板信息
const getStripMapbyStripId = () => {
  request({
    method: "get",
    url: "/api/StripMap/GetStripMapByStripId",
    reqData: {
      stripId: stripId.value,
      lotId: lotId.value,
      eqpId: eqpId.value,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      tableData.value = data.gridList;

      rows.value = data.map && data.map.length ? data.map[0].ROWS : 0;
      columns.value = data.map && data.map.length ? data.map[0].COLUMNS : 0;
      block.value = data.map && data.map.length ? data.map[0].BLOCK : 0;
    })
    .catch(() => {});
};

//根据批次编号获取stripEqp信息
const getStripEqpInfo = () => {
  request({
    method: "post",
    url: "/api/StripMap/QueryStripGenerate",
    reqData: {
      LOT_ID: lotId.value,
      PAGE_SIZE: 10,
      START: 1,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      stripEqpInfo.value = {
        lot_CurrPass: data.lot_CurrPass,
        lot_TotalPass: data.lot_TotalPass,
        lot_CurrModelId: data.lot_CurrModelId,
        lot_CurrEqpType: data.lot_CurrEqpType,
        lot_LotOrderLine: data.lot_LotOrderLine,
        lot_StripEqpId: data.lot_StripEqpId,
      };

      stripMapList.value = data.stripMapList;

      getStripMapByStripIdGenerate();
      console.log("stripEqpInfo", stripEqpInfo);
    })
    .catch(() => {});
};

//根据基板编号获取基板图信息
const getStripMapByStripIdGenerate = () => {
  request({
    method: "post",
    url: "/api/StripMap/GetStripMapByStripIdGenerate",
    reqData: {
      CURR_PASS: stripEqpInfo.lot_CurrPass,
      EQP_TYPE: stripEqpInfo.lot_CurrEqpType,
      LOT_ORDERLINE: stripEqpInfo.lot_LotOrderLine,
      MODEL_ID: stripEqpInfo.lot_CurrModelId,
      STRIP_ID: stripId.value,
      TOTAL_PASS: stripEqpInfo.lot_TotalPass,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      stripMapData.value = {
        stripid: data.stripMapInfo.STRIP_ID,
        cellGrades: data.stripMapInfo.CELL_GRADES,
        row: data.stripMapInfo.ROWS,
        column: data.stripMapInfo.COLUMNS,
        block: data.stripMapInfo.BLOCK,
        colormapping: data.colormapping,
        goodCode: data.gooddefectcode,
        dummyCode: data.dummydefectcode,
      };
    })
    .catch(() => {});
};

//点击弹框中表格的数据触发的事件
const handleStripidSelected = (row) => {
  stripId.value = row.STRIP_ID;
  //清除基板图数据
  stripMapData.value = {};

  request({
    method: "get",
    url: "/api/StripMap/GetStripMapByStripId",
    reqData: {
      stripId: stripId.value,
      lotId: lotId.value,
      eqpId: eqpId.value,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      rows.value = data.map[0].ROWS;
      columns.value = data.map[0].COLUMNS;
      block.value = data.map[0].BLOCK;
      //更新基板图
      getStripMapByStripIdGenerate();
    })
    .catch(() => {});
};

//查询StripId 是否存在
const isExist = (source, stripId) => {
  let isExist = false;
  source.map((item) => {
    if (item.STRIP_ID == stripId) {
      return (isExist = true);
    }
  });
  return isExist;
};

//基板编号输入框失去焦点触发的事件
const blurEvent = () => {
  generateStripData.value = {};

  //判断输入的基板编号是否存在左侧的表格栏中
  if (isExist(stripMapList.value, stripId.value)) {
    stripMapList.value.forEach((item) => {
      //如果存在则右侧的基板图显示存在的基板状态图
      if (item.STRIP_ID == stripId.value) {
        stripMapData.value.cellGrades = item.CELL_GRADES;
        return;
      }
    });
    return;
  }

  //  检查输入的基板编号格式是否正确
  if (
    stripId.value.length != 18 ||
    stripId.value.indexOf("-") < 0 ||
    stripId.value.split("-")[0].length != 15 ||
    stripId.value.split("-")[1].length <= 0
  ) {
    CNotification.openWarning(t("Strip_Edit_Message_03"));
    return;
  }
  generateStripMap();
};

//获取生成待料基板的编码
const getGenerateCode = async () => {
  await request({
    method: "get",
    url: "/api/StripMap/GetGenerateCodeByEqpID",
    reqData: {
      eqpId: eqpId.value,
      lotId: lotId.value,
      lotOrderLine: stripEqpInfo.value.lot_LotOrderLine,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (!data.IsOk) {
        CNotification.openWarning(result.data.Msg); //"Code不存在"
        return;
      }
      generateCode.value = data.generateCode;
      colormapping.value = data.colorMapping;
    })
    .catch(() => {});
};

//生成新的基板图
const generateStripMap = async () => {
  await getGenerateCode();
  if (rows.value > 0 && columns.value > 0 && block.value > 0) {
    for (let y = 0; y < rows.value; y++) {
      for (let x = 0; x < columns.value; x++) {
        sourceText.value += generateCode.value + ",";
      }
    }
    sourceText.value = sourceText.value.slice(0, sourceText.value.length - 1);
  }
  stripMapData.value = {
    stripid: stripId.value,
    cellGrades: sourceText.value,
    row: rows.value,
    column: columns.value,
    block: block.value,
    goodCode: "",
    dummyCode: "",
    rejectCode: "R",
    nodieCode: "N",
    xoutCode: "9",
    colormapping: colormapping.value,
  };
};

//生成strip数据到
const createStripMapGenerate = () => {
  //  检查输入的基板编号格式是否正确
  if (
    stripId.value.length != 18 ||
    stripId.value.indexOf("-") < 0 ||
    stripId.value.split("-")[0].length != 15 ||
    stripId.value.split("-")[1].length <= 0
  ) {
    CNotification.openWarning(t("Strip_Edit_Message_03"));
    return;
  }
  //检查输入的基板号是否存在
  if (stripMapList.value.find((item) => item.STRIP_ID == stripId.value)) {
    CNotification.openWarning(t("alert_strip_map_generate_007"));
    return;
  }

  ElMessageBox.confirm(t("alert_strip_map_generate_002"), "Warning", {
    type: "warning",
  })
    .then(() => {
      request({
        method: "post",
        url: "/api/StripMap/CreateStripGenerate",
        reqData: {
          EQP_ID: eqpId.value,
          LOT_ID: lotId.value,
          STRIP_ID: stripId.value,
          ROWS: rows.value,
          COLUMNS: columns.value,
          BLOCK: block.value,
          CELL_GRADES: stripMapData.value.cellGrades,
          // EVENT_USER: this.$storage.user.get().user_id,
          CURR_PASS: stripEqpInfo.value.lot_CurrPass,
          TOTAL_PASS: stripEqpInfo.value.lot_TotalPass,
        },
      })
        .then((res) => {
          const { data } = { ...res };
          if (data.IsOk) {
            CNotification.execSuccess();
            getStripMapbyStripId();
          } else {
            CNotification.openFailed(data.Msg);
          }
        })
        .catch(() => {});
    })
    .catch(() => {});
};

//批量生成stripMap
const batchGenerateStripMap = (file) => {
  //获取上传的文件类型
  const fileSuffix = file.name.substring(file.name.lastIndexOf(".") + 1);
  //支持上传的文件类型
  let fileTypeList = ["xls", "xlsx", "txt"];
  //获取到的文件中的基板编号
  let allStripIdInFile = [];
  //已存在的基板编号
  let alreadyExistStripId = [];
  //批量生成的基板号
  let batchGenerateStripId = [];

  //读文件内容
  let reader = new FileReader();
  reader.readAsText(file);
  reader.onload = (e) => {
    let fileString = e.target.result;

    //传的是Excel文件
    if (
      fileTypeList.indexOf(fileSuffix) == 0 ||
      fileTypeList.indexOf(fileSuffix) == 1
    ) {
      let workbook = XLSX.read(fileString, { type: "binary", cellDates: true }); //解析二进制格式数据
      let worksheet = workbook.Sheets[workbook.SheetNames[0]];
      let result = XLSX.utils.sheet_to_json(worksheet);
      console.log("result:", result);
    }
    allStripIdInFile = fileString.replaceAll("\r\n", "").split(",");

    //文件有数据
    if (allStripIdInFile.length != 0) {
      allStripIdInFile.map((item) => {
        //检查的基板号是否已存在
        if (stripMapList.value.find((el) => el.STRIP_ID == item)) {
          alreadyExistStripId.push(item);
        } else {
          batchGenerateStripId.push(item);
        }
      });
    }
    //对即将要生成的基板编号的格式进行验证
    let isCorrect = true; //基板编号是否是对的
    batchGenerateStripId.map((item) => {
      if (
        item.length != 18 ||
        item.indexOf("-") < 0 ||
        item.split("-")[0].length != 15 ||
        item.split("-")[1].length != 2
      ) {
        isCorrect = false;
      }
    });
    if (!isCorrect) {
      CNotification.openWarning(t("alert_strip_map_trace_003")); //请检查基板编号是否正确
      return;
    }

    //有已存在的基板块
    if (alreadyExistStripId.length != 0 && batchGenerateStripId.length != 0) {
      ElMessageBox.confirm(
        `已存在相同的基板号:${alreadyExistStripId.join(
          ","
        )},是否继续生成基板号为:${batchGenerateStripId.join(",")}的基板`,
        "Warning",
        {
          type: "warning",
        }
      )
        .then(() => {
          //批量生成
          batchGenerateStripMapData(batchGenerateStripId);
        })
        .catch(() => {});
    } else if (
      alreadyExistStripId.length != 0 &&
      batchGenerateStripId.length == 0
    ) {
      CNotification.openWarning(
        `已存在相同的基板号:${alreadyExistStripId.join(",")},且没有新的基板生成`
      );
      return;
    } else if (batchGenerateStripId.length != 0) {
      //都是新的基板块
      ElMessageBox.confirm(
        `是否继续生成基板号为:${batchGenerateStripId.join(",")}的基板`,
        "Warning",
        { type: "warning" }
      )
        .then(() => {
          //生成待料的基板图
          batchGenerateStripMapData(batchGenerateStripId);
        })
        .catch(() => {});
    }
  };
};

//批量生成待料基板数据
const batchGenerateStripMapData = async (batchGenerateStripId) => {
  await generateStripMap();
  request({
    method: "post",
    url: "/api/StripMap/BatchGenerateStripMap",
    reqData: {
      EQP_ID: eqpId.value,
      LOT_ID: lotId.value,
      stripIdList: batchGenerateStripId, //批量生成的基板编号
      ROWS: rows.value,
      COLUMNS: columns.value,
      BLOCK: block.value,
      CELL_GRADES: sourceText.value,
      // EVENT_USER: this.$storage.user.get().user_id,
      CURR_PASS: stripEqpInfo.value.lot_CurrPass,
      TOTAL_PASS: stripEqpInfo.value.lot_TotalPass,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (data.IsOk) {
        getStripMapbyStripId();
        CNotification.execSuccess();
      } else {
        CNotification.openFailed(data.Msg);
      }
    })
    .catch(() => {});
};

watch(
  scopedData,
  (newVal) => {
    lotId.value = newVal.evt.event.LOT_ID;
    stripId.value = newVal.evt.event.STRIP_ID;
    eqpId.value = newVal.evt.event.EQP_ID;
    getStripMapbyStripId();
    getStripEqpInfo();
  },
  {
    deep: true,
    immediate: true,
  }
);
</script>

<template>
  <div style="overflow: scroll; display: flex">
    <div style="width: 220px" class="m-r-10">
      <el-table
        :data="tableData"
        border
        height="500px"
        @row-click="handleStripidSelected"
      >
        <el-table-column
          prop="STRIP_ID"
          :label="t('tb_strip_sum_stripId')"
          width="180"
        ></el-table-column>
      </el-table>
    </div>
    <div style="width: 320px">
      <el-form :inline="true" label-width="80px" class="demo-ruleForm">
        <el-form-item :label="t('frm_item_strip_modifyRecords_eqpId')">
          <el-input v-model="eqpId" disabled></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_generate_lotId')">
          <el-input v-model="lotId" disabled></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_generate_stripId')">
          <el-input v-model="stripId" @blur="blurEvent"></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_generate_rows')">
          <el-input v-model="rows" disabled></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_generate_columns')">
          <el-input v-model="columns" disabled></el-input>
        </el-form-item>
        <el-form-item :label="t('frm_item_strip_generate_block')">
          <el-input v-model="block" disabled></el-input>
        </el-form-item>
        <el-form-item label="  ">
          <el-button type="primary" @click="createStripMapGenerate">{{
            t("frm_item_strip_generate_gnrt")
          }}</el-button>

          <!-- 批量上传功能 -->
          <el-upload
            :before-upload="batchGenerateStripMap"
            :show-file-list="false"
            accept="text/*,.xls/*,.xlsx/*"
            style="margin-left: 15px"
            action=""
            :http-request="() => {}"
          >
            <vxe-button type="primary" :content="t('tb_batch_generate')">
            </vxe-button>
          </el-upload>
        </el-form-item>
      </el-form>
    </div>
    <div>
      <CStrip
        ref="refStrip"
        name="stripGenerate"
        id="stripGenerate"
        :ww="20"
        :hh="20"
        :gap="2"
        :stripMapData="stripMapData"
        :isCross="false"
        :interactive="false"
      ></CStrip>
    </div>
  </div>
</template>
