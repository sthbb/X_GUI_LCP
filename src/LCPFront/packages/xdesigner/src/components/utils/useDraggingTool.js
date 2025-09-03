import { onMounted, onUnmounted } from "vue";
import { cloneDeep } from "lodash-es";
import { Utils } from "@lcp/xrenderer";
import { DEFAULT_INIT_SCHEMA, DRAGGING_MODE } from "./Constants.js";

const { Identity } = Utils;
//拖拽出界
const useDraggingTool = (draggingTool, { _nodeEleDragging }) => {
  //鼠标抬起后取消拖拽中的元素
  const clearDraggingTool = () => {
    draggingTool.value = undefined;
  };

  //鼠标抬起后创建放置元素的schema
  const createDropSchema = (_schema) => {
    const s = cloneDeep(_schema ?? DEFAULT_INIT_SCHEMA);
    s.dndKey = Identity.newDndKey();
    // 如果子级是数组且含有ctype属性,自动添加dndKey
    for (const [key, value] of Object.entries(s)) {
      s[key] = Array.isArray(value) && value.every(item => Object.prototype.toString.call(item) === '[object Object]') ? value.map(v=>{return{...v,...(v.hasOwnProperty("ctype") && !v.hasOwnProperty("dndKey") && {dndKey:Identity.newDndKey()})}}):s[key]
    }
    return s;
  };

  //鼠标抬起后创建放置元素的schema
  const cloneDropSchema = (_schema) => {
    if (_schema === null || _schema === undefined) {
      throw new Error("需要拷贝的元素为空值");
    }
    const s = cloneDeep(_schema);
    return s;
  };

  //设置正在拖拽的工具
  const setDraggingTool = (_tool) => {
    const _copy = cloneDeep(_tool);
    Object.assign(_copy, { mode: DRAGGING_MODE.COPY });
    draggingTool.value = _copy;
  };

  //停止拖拽
  const stopDragging = () => {
    if (draggingTool.value && draggingTool.value.mode === DRAGGING_MODE.MOVE) {
      //结束移动元素的拖拽
      _nodeEleDragging.endMoveEleDraggingStyle();
    }
    clearDraggingTool();
  };

  //拖拽初姐
  const draggingOutside = (_evt) => {
    stopDragging();
  };

  onMounted(() => {
    window.document.addEventListener("mouseup", draggingOutside, false);
  });
  onUnmounted(() => {
    window.document.removeEventListener("mouseup", draggingOutside);
  });
  return {
    clearDraggingTool,
    createDropSchema,
    cloneDropSchema,
    setDraggingTool,
    stopDragging,
  };
};

export { useDraggingTool };
