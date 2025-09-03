<script setup>
import { defineProps, toRef, ref } from "vue";
import CNotification from "@/widgets/__notification/index.js";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
import { request } from "@lcp/xrenderer/utils/index.js";

import * as XLSX from "xlsx";

const { FormItemRegister } = Registers;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  methods,
  events: {},
} = FormItemRegister.registFormItem(Definition, props);

const refFileInput = ref(null);

//表头映射字段
const refMapField = toRef(props, "mapField");

//上传文件接口
const refReceiver = toRef(props, "receiver");

let jsonData;
//表头字段映射
const dataMapping = (data) => {
  if (refMapField.value) {
    // 转换后的数组
    const transformedArray = data.map((obj) => {
      // 创建新的对象
      const newObj = {};
      // 遍历映射对象的属性
      for (let key in refMapField.value) {
        // 如果属性存在于原始数据中，则将值替换为原始数据中对应的值
        if (refMapField.value[key]) {
          newObj[t(refMapField.value[key])] = obj[key];
        }
      }
      return newObj;
    });
    return transformedArray.filter((item) => {
      item.RECIPE_ID != null;
    });
  } else {
    return data;
  }
};

//文件导入功能
const handleFileChange = (event) => {
  if (event.target.files.length > 0) {
    const file = event.target.files[0];
    const reader = new FileReader();
    handleExcelFile(file, reader);
    event.target.value = "";
  }
};
//处理Excel文件
const handleExcelFile = (file, reader) => {
  reader.onload = (event) => {
    const data = event.target.result;
    const workbook = XLSX.read(data, { type: "binary" });
    const worksheet = workbook.Sheets[workbook.SheetNames[0]];
    jsonData = XLSX.utils.sheet_to_json(worksheet, { raw: false });
    debugger;
    //refMapField有值 使用 map() 方法遍历数组，并将每个对象的 key 值替换为新的值
    var modifiedArray = refMapField.value ? dataMapping(jsonData) : jsonData;
    scopedData.value[refName.value] = modifiedArray;

    uploadFile(scopedData.value[refName.value]);
  };
  reader.readAsBinaryString(file);
};

function ExcelDateToJSDate(serial) {
  if (serial) {
    serial = Number(serial);
    var utc_days = Math.floor(serial - 25569);
    var utc_value = utc_days * 86400;
    var date_info = new Date(utc_value * 1000);

    var fractional_day = serial - Math.floor(serial) + 0.0000001;

    var total_seconds = Math.floor(86400 * fractional_day);

    var seconds = total_seconds % 60;

    total_seconds -= seconds;

    var hours = Math.floor(total_seconds / (60 * 60));
    var minutes = (Math.floor(total_seconds / 60) % 60) - 1;

    return new Date(
      date_info.getFullYear(),
      date_info.getMonth(),
      date_info.getDate(),
      hours,
      minutes,
      seconds
    );
  } else {
    return new Date();
  }
}

//上传文件
const uploadFile = () => {
  let importData = [];
  for (let i = 0; i < scopedData.value[refName.value].length; i++) {
    let tempData = scopedData.value[refName.value][i];
    tempData["UPDATE_TIME"] = ExcelDateToJSDate(tempData["UPDATE_TIME"]);
    importData.push(tempData);
  }
  if (importData.length == 0) {
    CNotification.openWarning(t("tb_menu_noqu_data"));
    return;
  }
  request({
    method: "post",
    url: "/api/EqpManagement/BatchInsertRecipeParamSpec",
    reqData: {
      IsSupplement: false,
      importData: importData,
    },
  })
    .then((res) => {
      const { data } = { ...res };
      if (data.message == null) {
        CNotification.execSuccess();
      } else {
        CNotification.openWarning(data.message);
      }
    })
    .catch(() => {});
};
</script>

<!-- 导入功能 -->
<template>
  <div v-show="refVisible">
    <label for="fileInput" class="el-button"
      >{{ t(refLabel) }}
      <input
        id="fileInput"
        type="file"
        ref="refFileInput"
        style="opacity: 0; width: 0px"
        @change="handleFileChange"
        :on-exceed="handleExceed"
      />
    </label>
  </div>
</template>
