const useNodeEleSelect = (
  _selectorClass,
  popper,
  _finder,
  { refCurrentSelectedSchema, refCurrentSelectedSettings }
) => {
  //单纯的className不包含.
  const _className = _selectorClass?.replace(".", ""); //_className
  //获取所有选中的元素
  const getSelectedEleList = () => {
    const selectedEleList = window.document.querySelectorAll(_selectorClass);
    return selectedEleList;
  };

  //重置所有的选择元素
  const resetSelectedEleList = () => {
    //所有选中元素
    const selectedEleList = getSelectedEleList();
    for (const selectedEle of selectedEleList) {
      selectedEle.classList.remove(_className);
    }
  };

  //清除所有选中元素
  const clearSelectedEleList = () => {
    //重置所有的选择元素
    resetSelectedEleList();

    //解除所有绑定
    popper.unbindAll();
  };

  //重置当前选择的SchemaAndSettings
  const resetCurrentSelectedSchemaAndSettings = () => {
    refCurrentSelectedSchema.value = null;
    refCurrentSelectedSettings.value = null;
  };

  //取消当前的选择
  const cancelCurrentSelectedAndEle = () => {
    clearSelectedEleList();
    resetCurrentSelectedSchemaAndSettings();
  };
  //设置选择的元素
  const selectPopperEle = (ele) => {
    ele.classList.add(_className);
    popper.bindEle(ele);
  };

  //设置选择的元素
  const selectPopperEleByDndKey = (_dndKey) => {
    if (_dndKey === null || _dndKey === undefined || _dndKey.trim() === "") {
      throw new Error("dndKey不可为空");
    }
    const _ele = window.document.querySelector(`[data-dnd-key='${_dndKey}']`);
    if (_ele === null || _ele === undefined) {
      throw new Error("未找到该元素");
    }
    //selectPopperEle
    selectPopperEle(_ele);
  };

  //取消选择所有元素按扣
  const unSelectAllPopperEle = () => {
    resetSelectedEleList();
    popper.unbindAll();
  };

  //通过ele元素设置选择
  const selectByEle = (ele) => {
    //设置元素选择框
    selectPopperEle(ele);
    const _schema = _finder.findWidgetSchemaByEle(ele);
    if (!_schema) {
      return;
    }
    //设置当前选择的schema
    refCurrentSelectedSchema.value = _schema;
    //settings ?
  };

  const selectOneByEle = (_ele) => {
    //取消所有的元素选择
    cancelCurrentSelectedAndEle();

    //通过ele设置选择元素
    selectByEle(_ele);
  };

  //根据dndKey进行选择
  const selectOneByDndKey = (_dndKey) => {
    const _ele = _finder.findEleByDndKey(_dndKey);
    if (!_ele) {
      throw new Error("未找到该元素");
    }
    //取消所有的元素选择
    cancelCurrentSelectedAndEle();
    selectByEle(_ele);
  };

  const unSelectAll = () => {
    //取消所有的元素选择
    cancelCurrentSelectedAndEle();
  };
  return {
    selectOneByEle,
    selectOneByDndKey,
    unSelectAll,
    selectPopperEleByDndKey,
    unSelectAllPopperEle,
  };
};
export { useNodeEleSelect };
