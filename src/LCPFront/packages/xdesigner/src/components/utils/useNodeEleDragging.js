import { DRAGGING_MODE } from "./Constants.js";
const useNodeEleDragging = (popper, _finder, { draggingTool }) => {
  //获取朝向
  const getDirection = (_ele, _evt) => {
    const _rect = _ele.getBoundingClientRect();
    const _width = _rect.width;
    const _height = _rect.height;
    const _rectX = _rect.x;
    const _rectY = _rect.y;

    const _X = _evt.clientX - _rectX;
    const _Y = _evt.clientY - _rectY;

    const _top = _Y;
    const _left = _X;
    const _bottom = _height - _Y;
    const _right = _width - _X;

    const _direction = Math.min(_top, _left, _bottom, _right);
    let result = null;
    switch (_direction) {
      case _top:
        result = "top";
        break;
      case _left:
        result = "left";
        break;
      case _bottom:
        result = "bottom";
        break;
      case _right:
        result = "right";
        break;
      default:
        break;
    }
    return result;
  };

  //设置放置的朝向
  const setDropPosition = (_ele, direction) => {
    console.log(direction, "方向");
    clearDropPosition(_ele);
    //设置朝向的样式class
    _ele.classList.add(`will-drop-sibling-${direction}`);
  };

  //清除朝向
  const clearDropPosition = (_ele) => {
    _ele.classList.remove("will-drop-sibling-top");
    _ele.classList.remove("will-drop-sibling-left");
    _ele.classList.remove("will-drop-sibling-bottom");
    _ele.classList.remove("will-drop-sibling-right");
  };

  //开始移动元素的拖拽
  const startMoveEleDraggingStyle = () => {
    if (draggingTool.value?.mode !== DRAGGING_MODE.MOVE) {
      return;
    }
    const _dndKey = draggingTool.value.initSchema.dndKey;
    if (!_dndKey) {
      return;
    }
    const _draggingEle = _finder.findEleByDndKey(_dndKey);
    if (!_draggingEle) {
      return;
    }
    _draggingEle.classList.add("source-dragging-ele");
    const tooltip = popper.popperEle.value;
    if (!tooltip) {
      return;
    }
    tooltip.classList.add("source-tooltip-ele");
  };
  //结束移动元素的拖拽
  const endMoveEleDraggingStyle = () => {
    if (draggingTool.value?.mode !== DRAGGING_MODE.MOVE) {
      return;
    }
    const _dndKey = draggingTool.value.initSchema.dndKey;
    if (!_dndKey) {
      return;
    }
    const _draggingEle = _finder.findEleByDndKey(_dndKey);
    if (!_draggingEle) {
      return;
    }
    _draggingEle.classList.remove("source-dragging-ele");
    const tooltip = popper.popperEle.value;
    if (!tooltip) {
      return;
    }
    tooltip.classList.remove("source-tooltip-ele");
  };

  //检测落点位置
  const detectDropPositionHighlight = (_ele, _evt) => {
    //获取朝向
    const direction = getDirection(_ele, _evt);
    //设置放置的朝向
    setDropPosition(_ele, direction);
    //返回朝向
    return direction;
  };
  //清除落点高亮
  const clearDropPositionHighlight = (_ele) => {
    clearDropPosition(_ele);
  };
  return {
    detectDropPositionHighlight,
    clearDropPositionHighlight,
    startMoveEleDraggingStyle,
    endMoveEleDraggingStyle,
  };
};

export { useNodeEleDragging };
