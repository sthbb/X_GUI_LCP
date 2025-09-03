const funcs = {
  //wafer预览页面专用
  GOODQTYCHANGE: (arr, goodcodes, nullBin) => {
    let goodQty = 0;
    for (let index = 0; index < arr.length; index++) {
      if (goodcodes.includes(arr[index]) && arr[index] != nullBin) {
        goodQty++;
      }
    }
    return goodQty;
  },
  //检查批次编号格式
  CHECKLOTIDFORMAT: (lotId) => {
    if (
      lotId.indexOf(".") <= 0 ||
      lotId.split(".")[0].length != 11 ||
      lotId.split(".")[1].length != 3
    ) {
      return false;
    }
    return true;
  },
  //检查基板编号格式
  CHECKSTRIPIDFORMAT: (stripId) => {
    if (
      stripId.indexOf(".") <= 0 ||
      stripId.split("-")[0].split(".")[0].length != 11 ||
      stripId.split("-")[0].split(".")[1].length != 3
    ) {
      return false;
    }
    return true;
  },
  //合并两个数据
  MERGE: (baseData, supplyData) => {
    return { ...baseData, ...supplyData };
  },

  //对设备信息进行组装 (人员分配页面)
  PACKEQPINFOS: (data) => {
    let result = [];
    data.forEach((item) => {
      let eqpInfo = item.Remark.split(",");
      result.push({
        eqpType: eqpInfo[0],
        modelId: eqpInfo[1],
        eqpId: item.Id,
      });
    });
    return result;
  },

  //根据输入的行列块信息生成
  GENERATESTRIP: (row, column, block, dummyCode) => {
    let sourceText = "";
    if (row > 0 && column > 0 && block > 0) {
      for (let y = 0; y < row; y++) {
        for (let x = 0; x < column * block; x++) {
          sourceText += dummyCode + ",";
        }
      }
    }
    sourceText = sourceText.slice(0, sourceText.length - 1);
    console.log("生成的strip:", sourceText);
    return sourceText;
  },

  //判断数组对象中是否存在某个属性 且该属性是否为空值
  HASPROPERTY: (data, key) => {
    let flag = true; //flag值为true 则存在 值为false 则不存在
    data.map((item) => {
      if (item.hasOwnProperty(key) && (item[key] ?? "") == "") {
        flag = false;
      }
    });
    return flag;
  },
  //split"|"
  SPLITVLINE: (text) => {
    let result = text.split("|");
    return result;
  },
  //split""
  SPLITNULL: (text) => {
    let result = text.split("");
    return result;
  },
  GetFileSendData(data) {
    var selRows = [];
    data.forEach((element) => {
      selRows.push(element.ALARM_ID);
    });
    return selRows;
  },
};

export default funcs;
