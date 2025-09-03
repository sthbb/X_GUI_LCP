import { ref, onMounted, onUnmounted, nextTick } from "vue";
const useElementSize = (_selector, _initWidth = 100, _initHeight = 100) => {
  const _refWidth = ref(_initWidth);
  const _refHeight = ref(_initHeight);

  const handleResize = () => {
    //下一帧
    nextTick(() => {
      const _xTools = window.document.querySelector(_selector);

      //为null or undefined直接跳过
      if (!_xTools) {
        return;
      }

      const _targetWidth =
        window.getComputedStyle(_xTools, null).width ?? "0px";
      const _targetHeight =
        window.getComputedStyle(_xTools, null).height ?? "0px";

      _refWidth.value = parseInt(_targetWidth.replace("px", ""));
      _refHeight.value = parseInt(_targetHeight.replace("px", ""));
    });
  };
  onMounted(() => {
    handleResize();
    window.addEventListener("resize", handleResize, false);
  });
  onUnmounted(() => {
    window.removeEventListener("resize", handleResize);
  });
  return {
    width: _refWidth,
    height: _refHeight,
  };
};

export { useElementSize };
