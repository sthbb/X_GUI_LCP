import _ from "lodash-es";
import { Expression } from "../../../utils/index.js";

/**
   * Format1
   * {
        code: 0,
        msg: "",
        data: Object,
      }
   */
const isFormat1 = (repData) => {
  if (!Reflect.has(repData, "code")) {
    return false;
  }
  if (!Reflect.has(repData, "msg")) {
    return false;
  }
  if (!Reflect.has(repData, "data")) {
    return false;
  }

  //返回的data建议为一个object类型
  if (typeof repData.data !== "object") {
    throw new Error("data property need be an object or array type");
  }

  return true;
};

/**
 * 响应处理的方法
 */
export class ResponseMethods {
  //处理返回RepData的格式问题
  handleRepData(repData, api) {
    //深度拷贝,避免直接修改传入的数据引发问题
    let _repData = _.cloneDeep(repData);
    let _api = _.cloneDeep(api);
    //逻辑判断
    if (_repData === undefined || _repData === null) {
      return _repData;
    }
    //请返回标准的响应格式
    if (typeof _repData !== "object") {
      throw new Error(`返回了错误的响应格式:${typeof _repData}`);
    }

    //isFormat1
    if (isFormat1(_repData)) {
      //这里可以对返回的结构化信息做判断
      _repData = _repData.data;
    }
    //响应格式
    if (_api.repFormat === undefined || _api.repFormat === null) {
      // console.log(_repData, "not format 1!");
      return _repData;
    }

    //格式化repData
    _repData = Expression.dataMapping(_api.repFormat, _repData);

    return _repData;
  }
}
