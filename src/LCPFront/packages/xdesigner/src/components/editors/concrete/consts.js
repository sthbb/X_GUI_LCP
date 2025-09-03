import { ElNotification } from "element-plus";

// const DG_Z_INDEX = 9999999;
// const NOTIFY_Z_INDEX = 19999999;
const DATA_BIND_PLACEHOLDER = '/**{"a":1,"b":${xxx}}*/';
const STYLE_BIND_PLACEHOLDER = '/**{"width":"100%","height":"500px"}*/';
const ECHART_BIND_PLACEHOLDER = "/**参考echarts配置*/";
const RAWECHART_BIND_PLACEHOLDER = `/**(function(){
  //此处书写逻辑
})()*/`;

const notify = (message, type = "warning") => {
  ElNotification({
    //zIndex: NOTIFY_Z_INDEX,
    //duration: duration,
    type: type, //default 默认
    duration: 1000,
    appendTo: window.document.body,
    message: message,
  });
};

export {
  // DG_Z_INDEX,
  // NOTIFY_Z_INDEX,
  DATA_BIND_PLACEHOLDER,
  STYLE_BIND_PLACEHOLDER,
  ECHART_BIND_PLACEHOLDER,
  RAWECHART_BIND_PLACEHOLDER,
  notify,
};
