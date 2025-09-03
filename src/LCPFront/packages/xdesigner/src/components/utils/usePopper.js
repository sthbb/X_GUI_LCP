import { onMounted, onUnmounted, ref } from "vue";
import { computePosition, autoUpdate, hide } from "@floating-ui/dom";

//封装g工具栏暗扣的逻辑
const usePopper = (_popper) => {
  //元素
  const _popperEle = ref(null);
  //清除列表
  const popperCleanList = [];

  //重置工具栏
  const resetPopper = () => {
    // Object.assign(_popperEle.value.style, {
    //   display: "none",
    //   left: `0px`,
    //   top: `0px`,
    // });
  };

  //清空所有的选中框
  const clearPopperAutoUpdate = () => {
    for (const clean of popperCleanList) {
      clean();
    }
    popperCleanList.splice(0, popperCleanList.length);
  };

  //绑定某个元素
  const bindEle = (_ele) => {
    //元素选择
    if (!_popperEle.value) {
      throw new Error("必须存在一个popper元素");
    }
    if (!_ele) {
      throw new Error("必须存在一个被选择元素");
    }

    //重置popper
    resetPopper();
    //清除选中框的自动更新事件
    clearPopperAutoUpdate();
    //订阅更新
    const popperClean = autoUpdate(_ele, _popperEle.value, () => {
      //看空直接返回
      if (!_ele) {
        return;
      }
      if (!_popperEle.value) {
        return;
      }

      computePosition(_ele, _popperEle.value, {
        placement: "top-start",
        middleware: [
          hide({
            strategy: "escaped", //隐藏策略-逃逸时隐藏
            padding: -10, //溢出5px时再进行隐藏
          }),
        ],
      }).then(({ x, y, middlewareData }) => {
        const { escaped } = middlewareData.hide;
        Object.assign(_popperEle.value.style, {
          //display: "block",
          left: `${x}px`,
          top: `${y}px`,
          zIndex: 999, //解决有时被遮挡的BUG,同时低于弹出框的z_Index
          visibility: escaped ? "hidden" : "visible",
        });
      });
    });
    popperCleanList.push(popperClean);
  };

  //取消所有绑定
  const unbindAll = () => {
    //清除选中框的自动更新事件
    clearPopperAutoUpdate();
    //重置工具栏
    resetPopper();
  };

  onMounted(() => {
    _popperEle.value = window.document.querySelector(_popper);
    if (!_popperEle) {
      throw new Error("必须存在一个popper元素");
    }
  });
  onUnmounted(() => {
    //取消所有绑定
    unbindAll();
    _popperEle.value = null;
  });

  return { popperEle: _popperEle, bindEle, unbindAll };
};
export { usePopper };
