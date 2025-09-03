import { nextTick, onMounted, onUnmounted } from "vue";

const useFrameLayout = () => {
  const resizeLayout = (_evt) => {
    //下一帧
    nextTick(() => {
      const _xContainer = window.document.querySelector(".x-container");
      const _xSidebar = window.document.querySelector(".x-tool-sidebar");
      const _xProps = window.document.querySelector(".x-props");
      const _xMain = window.document.querySelector(".x-main");

      //为null or undefined直接跳过
      if (!(_xContainer && _xSidebar && _xProps && _xMain)) {
        return;
      }

      //限定高度
      const targetHeight = parseInt(
        (window.getComputedStyle(_xContainer, null).height ?? "0px").replace(
          "px",
          ""
        )
      );
      _xSidebar.style.height = `${targetHeight}px`;
      _xProps.style.height = `${targetHeight}px`;
      _xMain.style.height = `${targetHeight}px`;

      //限定最大宽度
      const targetWidth = parseInt(
        (window.getComputedStyle(_xMain, null).width ?? "0px").replace("px", "")
      );
      const _xDraw = window.document.querySelector(".x-draw");
      _xDraw.style.maxWidth = targetWidth;
    });
  };

  onMounted(() => {
    resizeLayout(null);
    window.addEventListener("resize", resizeLayout, true);
  });

  onUnmounted(() => {
    window.removeEventListener("resize", resizeLayout);
  });
  return { resizeLayout };
};
export { useFrameLayout };
