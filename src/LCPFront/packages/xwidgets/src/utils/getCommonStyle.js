import commonList from "@lcp/theme-chalk/dist/c-common.css";
import custormStyleList from "@lcp/theme-chalk/dist/c-custormStyle.css";
import beautify from "beautify";

//解压
const unzip = (strData, format) => {
  return beautify(strData, { format: format });
};

//读取css文件获取class类名
const getClass = (styleFile) => {
  const regex = /^[a-zA-Z]/; // 正则表达式匹配以字母开头
  const classRegex = /\.([^\s\.:]+)/g; // 正则表达式匹配CSS类名
  const reg = /,$/g;// 将类名后面的逗号去除
  const matches = styleFile.match(classRegex);
  return matches
    .filter(function (match) {
      return regex.test(match.substr(1)); // 去除类名前面的点号和以数字开头的类名
    })
    .map((v) => v.substr(1).replace(reg,""));
};

// 获取公共样式文件下的所有类名
const getCommonClass = (type=1) => {
  const styleZipFile = (type === 1 ? commonList : custormStyleList).replace(/\\/g, "")
  const styleFile = unzip(styleZipFile, "css");
  return getClass(styleFile);
};

export default getCommonClass;
