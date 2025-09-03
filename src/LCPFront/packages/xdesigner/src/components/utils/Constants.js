import { Utils } from "@lcp/xrenderer";

const { Identity } = Utils;
//输入的JSON_SCHEMA定义
const INPUT_JSON_SCHEMA = {};

//拖动模式拷贝 移动
const DRAGGING_MODE = {
  COPY: "copy",
  MOVE: "move",
};

//默认初始化数据结构
const DEFAULT_INIT_SCHEMA = {
  ctype: "tpl",
  tpl: "初始化数据未指定",
};

//默认的页面SCHEMA设计
const DEFAULT_PAGE_SCHEMA = JSON.stringify({
  ctype: "c-page",
  // toolbar: [],
  body: [],
  dndKey: Identity.newDndKey(),
});

export { DRAGGING_MODE, DEFAULT_INIT_SCHEMA, DEFAULT_PAGE_SCHEMA };
