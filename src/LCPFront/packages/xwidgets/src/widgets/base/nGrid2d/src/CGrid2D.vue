<script setup>
/**
 * 1 功能是grid布局
 * 2 支持的参数是 gap:水平间距  rowGap 垂直间距 cols 水平格子列  rowHeight格子高度  body 格子集合
 * 3 格子每一项 支持 x y h w width height align valign  含义是 在第几列 第几行开始 并横跨几行 几列  align 水平方向  valign 垂直方向
 * 4 支持自定义class style
 * 5 伸缩盒子的每一项中，可以定义其他的元素类型
 */
import { watch } from "vue";
import { XSchemaNode, Hooks, Utils, Common } from "@lcp/xrenderer";

import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";
import CContainer from "@/widgets/base/container";

const { WidgetRenderMode } = Hooks;
const { Identity } = Utils;
const { getStyle } = Common;

const props = defineProps(Definition.propsDefinition);
//注册组件
const { dndKey, dndProp, t, renderMode, refClassName, refVisible } =
  WidgetRegister.registCommon(Definition, props);
const getGridBoxStyle = () => {
  const columnGap = parseInt(props.gap) || 0;
  const rowGap = parseInt(props.rowGap) || columnGap;
  let gap = columnGap + "px" + " " + rowGap + "px";
  let gridTemplateColumns = [];
  let gridTemplateRows = [];
  let arrx = {};
  let arry = {};
  let rows = 0;
  props.grids.forEach((grid) => {
    arry[grid.y] = grid.height || arry[grid.y];
    arrx[grid.x] = grid.width || arrx[grid.x];
    const curRow = grid.y + grid.h - 1;
    if (curRow > rows) {
      rows = curRow;
    }
  });
  const getVarValue = (value) => {
    return /^[0-9]+\.?[0-9]*$/.test(value) ? value + "px" : value;
  };
  for (let i = 1; i < rows + 1; i++) {
    // const hasHeight = arry.hasOwnProperty(i) && arry[i];
    // const isAuto = hasHeight && arry[i] === "auto" ? "auto" : "";
    gridTemplateRows.push(
      arry.hasOwnProperty(i) && arry[i] ? getVarValue(arry[i]) : "1fr"
      // isAuto || parseInt(hasHeight ? arry[i] : props.rowHeight) + "px"
    );
  }
  for (let i = 1; i < props.cols + 1; i++) {
    gridTemplateColumns.push(
      arrx.hasOwnProperty(i) && arrx[i] ? getVarValue(arrx[i]) : "1fr"
    );
  }
  return {
    display: "grid",
    width: "auto",
    gap,
    gridTemplateColumns: gridTemplateColumns.join(" "),
    gridTemplateRows: gridTemplateRows.join(" "),
    ...getStyle(props.style),
  };
};

const getChildStyle = (item = {}, index = 0) => {
  const direction = new Map([
    ["left", "start"],
    ["top", "start"],
    ["right", "end"],
    ["bottom", "end"],
    ["auto", "auto"],
    ["middle", "center"],
    ["center", "center"],
  ]);
  const length = 12 / props.grids.length;
  let gridArea = "inherit";
  // if(renderMode.value !== WidgetRenderMode.mode.design){//适应设计器的属性设置 这条属性是默认是12格时候 让其一行展示
  //   gridArea = `${item.y || 1} / ${item.x || (length*index + 1)} / ${(item.y || 1) + (item.h || 1)} / ${(item.w || length)+(item.x || (length*index + 1))}`
  // }else if(item.x && item.y){  //正常属性设置
  //   gridArea = `${item.y} / ${item.x} / ${item.y + item.h } / ${item.w+item.x}`
  // }
  if (item.x && item.y && item.w && item.h) {
    gridArea = `${item.y} / ${item.x} / ${item.y + item.h} / ${
      item.w + item.x
    }`;
  }
  return {
    placeSelf: `${item.valign ? direction.get(item.valign) : "stretch"} ${
      item.align ? direction.get(item.align) : "stretch"
    }`,
    // gridArea: `${item.y} / ${item.x} / span ${item.h} / span ${item.w}`,
    // gridArea: `${item.y || 1} / ${item.x || (length*index + 1)} / ${(item.y || 1) + (item.h || 1)} / ${(item.w || length)+(item.x || (length*index + 1))}`,
    gridArea,
    ...getStyle(item.style),
  };
};
</script>
<template>
  <div
    :class="[refClassName, 'dnd-widget', 'dnd-container', 'c-grid-2d']"
    :style="getGridBoxStyle()"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <template v-for="(item, index) in props.grids">
      <!-- <XSchemaNode :config="item" /> -->
      <CContainer
        :body="item.body"
        :data-style-key="item.dndKey"
        :newDndKey="item.dndKey || Identity.newDndKey() + index"
        :style="getChildStyle(item, index)"
        :class="[item.className]"
      />
    </template>
  </div>
</template>
