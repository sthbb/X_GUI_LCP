import { nextTick,watch } from "vue";
import { Expression } from "./Expression.js";

const addUnits = [
  "width",
  "height",
  "margin",
  "padding",
  "marginTop",
  "marginBottom",
  "marginRight",
  "marginLeft",
  "paddingTop",
  "paddingRight",
  "paddingBottom",
  "paddingLeft",
  "fontSize",
  "gap",
  "grid-template-rows",
];

const firstUpper = (string = "") => {
  if (!string || /^[0-9]+.?[0-9]*$/.test(string)) {
    return;
  }
  const lowerLetter = string.toLowerCase();
  const firstLetter = lowerLetter.charAt(0).toUpperCase();
  return firstLetter + lowerLetter.substring(1);
};

const getStyle = (style = {}) => {
  for (let key in style) {
    if (style[key]) {
      style[key] =
        style[key] +
        (addUnits.includes(key) && /(\d+)$/g.test(style[key]) ? "px" : "");
    }
    // style[key] =
    //   style[key] +
    //   (addUnits.includes(key) && !style[key].toString().includes("%") && !style[key].toString().includes("px")
    //     ? "px"
    //     : "");
  }
  return style;
};

const getSourceData = (initObj = "", originData = {}) => {
  const reg = /\${(.*?)}/g;
  if (initObj && typeof initObj === "object") {
    const result =
      Object.prototype.toString.call(initObj) === "[object Object]" ? {} : [];
    Object.keys(initObj).forEach((key) => {
      result[key] = getSourceData(initObj[key], originData);
    });
    return result;
  }
  let result = initObj;
  if (typeof initObj === "string" && (initObj.match(reg) || []).length > 0) {
    initObj.match(reg).forEach((v) => {
      const reallyValue = originData[v.replace(reg, "$1")];
      result =
        Object.prototype.toString.call(reallyValue) === "[object Object]"
          ? reallyValue
          : result.replace(v, reallyValue);
    });
  }
  return result;
};

//以下是拖拽相关操作 注意这里的拖拽支持跨tab交换数据
// 数组交换顺序
const swapArr = (arr, index1, index2) => {
  arr[index1] = arr.splice(index2, 1, arr[index1])[0];
  return arr;
};

// json转化为css
const jsonToCssString = (json, id) => {
  const style = Object.entries(json)
    .map(([property, value]) => `${property}:${value};`)
    .join(" ")
    .replace(/([A-Z])/g, "-$1")
    .toLowerCase();
  return `.${id}{${style}}`;
};

const getOriginId = (id = "") => {
  const splitArr = id.split("-");
  return splitArr.splice(1, splitArr.length - 1).join("-");
};

const findDndKey = (id)=>{
  return id.split("-").slice(1).join("-")
}

// 将json文件转化为css文件并导入的document中
const jsonToCssInsertDom = (json, id, scopedData) => {
  // if(hasStyleId(id)){
  //   return
  // }
  //解析样式中含有表达式
  const transferJson = Expression.dataMapping(json, scopedData)
  watch(
    scopedData,
    (newValue)=>{
      // 根据样式id获取对应的样式dom
      const styleDoms = [...document.querySelectorAll('style[type="text/css"]')].filter(v=>v.id === id);
      styleDoms.forEach(styleDom=>{
        // 此处的代码是因为el-button每次手动通过dom添加的class 在el-button重新渲染后会自动过滤掉外来的class类名
        nextTick(()=>{
          const findDom = document.querySelector(
            `[data-style-key="dnd_:${findDndKey(styleDom.id)}"]`
          );
          findDom && findDom.classList.add(styleDom.id)
        })
        styleDom.innerText = jsonToCssString(Expression.dataMapping(json, scopedData), id)
      })
    },
    {
      deep: true,
    }
  );
  // js中引入一个css文件
  const style = document.createElement("style");
  // 获取 data-dnd-key 属性为 id 的元素
  nextTick(() => {
    const styleDoms = document.querySelectorAll(
      `[data-style-key="dnd_:${getOriginId(id)}"]`
    );
    [...styleDoms].forEach(dom=>dom.classList.add(id))
  });
  style.type = "text/css";
  style.id = id;
  style.innerText = jsonToCssString(transferJson, id);
  document.head.appendChild(style);
};

//获取所有的style便签,判断id是否有重复导入
const hasStyleId = (id)=>{
  const linkStyles = [...document.querySelectorAll('style[type="text/css"]')].filter(v=>v.id)
  return linkStyles.some(style=>style.id === id)
}

//获取props中需要添加自定义样式的dom元素
const getStyleDom = (props = {},scopedData={}) => {
  const styleKeys = ["customStyle", "wrapperCustomStyle"];
  function deepObjProperty(obj) {
    for (let key in obj) {
      const hasKeyStyle = styleKeys.includes(key) && obj[key] && Object.keys(obj[key]).length > 0
      // Array.isArray(obj[key]) ? obj[key].forEach(childItem => deepObjProperty(childItem)) : (hasKeyStyle && jsonToCssInsertDom(obj[key], key + "-" + obj.dndKey.substr(5)))
      Array.isArray(obj[key]) ? obj[key].forEach(childItem => childItem.ctype && childItem.ctype.includes('-item') && deepObjProperty(childItem)) : (hasKeyStyle && jsonToCssInsertDom(obj[key], key + "-" + obj.dndKey.substr(5),scopedData))
    }
  }
  deepObjProperty(props)
};

export {
  firstUpper,
  getStyle,
  addUnits,
  getSourceData,
  swapArr,
  jsonToCssInsertDom,
  getStyleDom
};
