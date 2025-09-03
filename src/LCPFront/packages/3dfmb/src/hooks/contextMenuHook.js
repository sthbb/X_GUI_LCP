import { ref, onMounted, onUnmounted, provide, inject } from "vue";

//provideKey
const _KEY = Symbol();

const creatContextMenuState = () => {
  //默认是隐藏状态
  const _state = ref(false);

  provide(_KEY, _state);

  const handleMouseClick = function (_evt) {
    _state.value = false;
  };

  onMounted(() => {
    const app = document.getElementById("app");
    app.addEventListener("click", handleMouseClick, false);
  });

  onUnmounted(() => {
    const app = document.getElementById("app");
    app.removeEventListener("click", handleMouseClick);
  });

  return _state;
};

const useContextMenuState = () => {
  return inject(_KEY, () => undefined, true);
};

export { creatContextMenuState, useContextMenuState };
