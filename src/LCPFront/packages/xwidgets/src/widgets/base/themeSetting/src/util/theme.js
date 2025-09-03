import { AccessResource } from "@/utils";
import { Utils } from "@lcp/xrenderer";
import { themeInit, themeDefalut } from "./index";
import { nextTick } from "vue";
const { Storage, request } = Utils;
// 颜色混合
const mixColor = (c1, c2, ratio) => {
  ratio = Math.max(Math.min(Number(ratio), 1), 0);
  let r1 = parseInt(c1.substring(1, 3), 16);
  let g1 = parseInt(c1.substring(3, 5), 16);
  let b1 = parseInt(c1.substring(5, 7), 16);
  let r2 = parseInt(c2.substring(1, 3), 16);
  let g2 = parseInt(c2.substring(3, 5), 16);
  let b2 = parseInt(c2.substring(5, 7), 16);
  let r = Math.round(r2 * (1 - ratio) + r1 * ratio);
  let g = Math.round(g2 * (1 - ratio) + g1 * ratio);
  let b = Math.round(b2 * (1 - ratio) + b1 * ratio);
  r = ("0" + (r || 0).toString(16)).slice(-2);
  g = ("0" + (g || 0).toString(16)).slice(-2);
  b = ("0" + (b || 0).toString(16)).slice(-2);
  return "#" + r + g + b;
};
//设置主题混入颜色
const settingThemeMixins = (dom) => {
  const pre = "--el-color";
  const types = ["primary", "success", "warning", "danger", "error", "info"];
  const numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9];
  const color1 = getComputedStyle(dom).getPropertyValue("--el-bg-color");
  types.forEach((type) => {
    const color2 = getComputedStyle(dom).getPropertyValue(`${pre}-${type}`);
    numbers.forEach((number) => {
      dom.style.setProperty(
        `${pre}-${type}-light-${number}`,
        mixColor(color1, color2, number / 10)
      );
    });
    dom.style.setProperty(
      `${pre}-${type}-dark-2`,
      mixColor("#FFFFFF", color2, 0.2)
    );
  });
};
//获取图片本地存储地址
const getImgUrl = (name) => {
  return AccessResource.getAssetsResource("/assets/default/" + name + ".png");
};
// 设置背景
const settingBgFn = (themes = {}, isConfirm = false) => {
  //预览dom
  const previewDom = document.querySelector(".c-theme-preview");
  let headerDom = null;
  let sidebarDom = null;
  if (previewDom) {
    headerDom = previewDom.querySelector(".c-header");
    sidebarDom = previewDom.querySelector(".c-sidebar");
  }
  //全局dom
  const headerRootDom = document.querySelector(".c-header");
  const sidebarRootDom = document.querySelector(".c-sidebar");
  const headerValue = Array.isArray(themes)
    ? themes.find((v) => v.id === "themeHeader")?.value
    : themes.themeHeader;
  const sideBarValue = Array.isArray(themes)
    ? themes.find((v) => v.id === "themeSiderbar")?.value
    : themes.themeSiderbar;
  const headerUrl = headerValue.startsWith("#")
    ? "none"
    : `url(${getImgUrl(headerValue)})`;
  const sidebarUrl = sideBarValue.startsWith("#")
    ? "none"
    : `url(${getImgUrl(sideBarValue)})`;
  if (isConfirm) {
    headerRootDom.style.backgroundImage = headerUrl;
    sidebarRootDom.style.backgroundImage = sidebarUrl;
  } else if (previewDom) {
    headerDom.style.backgroundImage = headerUrl;
    sidebarDom.style.backgroundImage = sidebarUrl;
  }
};
//获取主题默认值
const getThemeDefault = () => {
  const getThemeObj = JSON.parse(Storage.getItem("themes") || null);
  if (getThemeObj) {
    for (let key in themeDefalut[getThemeObj.themeBg]) {
      getThemeObj[key] =
        getThemeObj[key] || themeDefalut[getThemeObj.themeBg][key];
    }
  }
  return getThemeObj || themeDefalut.light;
};
// 初始化主题
const getThemes = async () => {
  const tempThemes = Storage.getItem("themes") || null;
  const el = document.documentElement;
  let data =
    !tempThemes &&
    (await request({
      method: "get",
      url: "/api/ThemeSetting/GetAuthThemes",
    }));
  Storage.setItem("themes", data?.List || tempThemes);
  let themes = JSON.parse(data?.List || tempThemes);
  themes = getThemeDefault();
  for (let themeKey in themes) {
    themeKey === "themeBg" ? (el.className = themes[themeKey]) : "";
    el.style.setProperty(
      themeInit.themeVariables.get(themeKey),
      themes[themeKey]
    );
    settingThemeMixins(el);
  }
  await nextTick();
  settingBgFn(themes, true);
};

export { settingThemeMixins, settingBgFn, getThemes, getThemeDefault };
