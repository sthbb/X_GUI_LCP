import {
    flexDirection,
    justifyContent,
    alignItems,
  } from "./importSvg.js";

const labels = {
  flexDirection: [
    "x_flex_horizontal_direction",
    "x_flex_vertical_direction",
    "x_flex_row_reverse_direction",
    "x_flex_vertical_reverse_direction",
  ],
  justifyContent: [
    "x_justify_content_flex_start",
    "x_justify_content_flex_center",
    "x_justify_content_flex_end",
    "x_justify_content_space_between",
    "x_justify_content_space_around",
  ],
  alignItems: [
    "x_align_item_flex_start", 
    "x_align_item_flex_center",
    "x_align_item_flex_end",
    "x_align_item_baseline",
    "x_align_item_flex_stretch",
  ],
};

// 将驼峰转化成'-'格式
const camelToHyphen = (str='') => {
  return str.replace(/[A-Z]/g,  item=> "-" + item.toLowerCase());
};


const initDatas = {
  flexDirection: flexDirection.map((v, i) => {
    return { img: v.img, label: labels.flexDirection[i],value:v.name};
  }),
  justifyContent: justifyContent.map((v, i) => {
    return { img: v.img, label: labels.justifyContent[i],value:v.name};
  }),
  alignItems: alignItems.map((v, i) => {
    return { img: v.img, label: labels.alignItems[i],value:v.name};
  }),
};

export {
  camelToHyphen,
  initDatas
};
