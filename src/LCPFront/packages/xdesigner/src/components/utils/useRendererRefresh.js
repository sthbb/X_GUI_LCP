import { nextTick, ref, watch } from "vue";
import { Utils } from "@lcp/xrenderer";

const { Identity } = Utils;
//处理渲染器每次有值改变的时候需要刷新的问题
const useRendererRefresh = (
  rootSchema,
  rootCode,
  { refCurrentSelectedSchema, _selector }
) => {
  const renderKey = ref(Identity.newRendererId());

  //刷新渲染器
  const refreshRenderer = () => {
    const _dndKey = refCurrentSelectedSchema.value?.dndKey;
    _selector.unSelectAllPopperEle();
    renderKey.value = Identity.newRendererId();
    if (_dndKey) {
      nextTick(() => {
        _selector.selectPopperEleByDndKey(_dndKey);
      });
    }
  };

  //解决刷新问题
  watch(
    () => JSON.stringify(rootSchema.value),
    (newVal, oldVal) => {
      if (newVal !== oldVal) {
        //解决刷新问题
        refreshRenderer();
      }
    },
    {
      deep: true,
      flush: "pre", //注意这个不能出现在nextTick之后,这里的时机是nextTick之前dom更新之后
    }
  );

  return renderKey;
};

export { useRendererRefresh };
