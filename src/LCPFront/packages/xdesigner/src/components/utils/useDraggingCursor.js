import { ref, onMounted, onUnmounted } from "vue";

const useDraggingCursor = (_follower, _layer, currentMovingTool) => {
  //元素
  let _followerEle = ref(null);
  let _layerEle = ref(null);

  //开始拖拽
  const startDraggingFollower = (x, y) => {
    Object.assign(_followerEle.value.style, {
      top: `${y}px`,
      left: `${x}px`,
      display: "block",
    });
  };
  //移动拖动元素
  const moveDraggingFollower = (x, y) => {
    Object.assign(_followerEle.value.style, {
      top: `${y}px`,
      left: `${x}px`,
      display: "block",
    });
  };
  //重置follower
  const resetFollower = () => {
    Object.assign(_followerEle.value.style, {
      top: `0px`,
      left: `0px`,
      display: "none",
    });
  };

  //处理事件
  const handleMouseenter = (_evt) => {
    if (!currentMovingTool.value) {
      return;
    }
    //开始拖拽
    startDraggingFollower(_evt.clientX, _evt.clientY);
  };
  const handleMousemove = (_evt) => {
    if (!currentMovingTool.value) {
      return;
    }
    //移动拖动元素
    moveDraggingFollower(_evt.clientX, _evt.clientY);
  };
  const handleMouseleave = (_evt) => {
    if (!currentMovingTool.value) {
      return;
    }
    resetFollower();
  };
  const handleMouseup = (_evt) => {
    if (!currentMovingTool.value) {
      return;
    }
    resetFollower();
  };
  onMounted(() => {
    //元素
    _followerEle.value = window.document.querySelector(_follower);
    if (!_followerEle.value) {
      throw new Error("必须存在一个跟随元素");
    }
    _layerEle.value = window.document.querySelector(_layer);
    if (!_layerEle.value) {
      throw new Error("必须存在一个层元素");
    }

    //事件捕获机制->外向内
    _layerEle.value.addEventListener("mouseenter", handleMouseenter, true);
    _layerEle.value.addEventListener("mousemove", handleMousemove, true);
    _layerEle.value.addEventListener("mouseleave", handleMouseleave, true);
    _layerEle.value.addEventListener("mouseup", handleMouseup, true);
  });

  onUnmounted(() => {
    //清理
    resetFollower();
    _layerEle.value.removeEventListener("mouseenter", handleMouseenter);
    _layerEle.value.removeEventListener("mousemove", handleMousemove);
    _layerEle.value.removeEventListener("mouseleave", handleMouseleave);
    _layerEle.value.removeEventListener("mouseup", handleMouseup);
    // _followerEle.value = null;
    // _layerEle.value = null;
  });
};

export { useDraggingCursor };
