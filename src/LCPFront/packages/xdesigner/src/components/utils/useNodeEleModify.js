import { nextTick, toRaw } from "vue";
import { cloneDeep } from "lodash-es";
import { ElMessage } from "element-plus";
//import { DRAGGING_MODE } from "./Constants.js";

//节点的操作帮助hooks
const useNodeEleModify = (
  _finder,
  _selector,
  {
    refCurrentSelectedSchema,
    refCurrentSelectedSettings,
    draggingTool,
    _draggingToolOperation,
  }
) => {
  const moveForwardByDndKey = (_dndKey) => {
    //_dndKey不可为空
    if (!_dndKey) {
      throw new Error("_dndKey不可为空");
    }
    //查找父级节点
    const _parent = _finder.findParentSchemaByDndKey(_dndKey);
    if (!_parent) {
      console.error("未查找到对应的父级节点");
      return;
    }
    if (Array.isArray(_parent)) {
      //数组
      const _index = _parent.findIndex((s) => s.dndKey === _dndKey);
      if (_index > 0) {
        const _arr = cloneDeep(toRaw(_parent));
        const _index1 = _index - 1;
        const _index2 = _index;
        [_arr[_index1], _arr[_index2]] = [_arr[_index2], _arr[_index1]];
        _parent.splice(0, _parent.length);
        _parent.push(..._arr);
        nextTick(() => {
          _selector.unSelectAll();

          //设置选定的元素
          nextTick(() => {
            _selector.selectOneByDndKey(_dndKey);
          });
        });
      }
    } else {
      //非数组
    }
  };
  const moveBackwardByDndKey = (_dndKey) => {
    //_dndKey不可为空
    if (!_dndKey) {
      throw new Error("_dndKey不可为空");
    }
    //查找父级节点
    const _parent = _finder.findParentSchemaByDndKey(_dndKey);
    if (!_parent) {
      console.error("未查找到对应的父级节点");
      return;
    }
    if (Array.isArray(_parent)) {
      //数组
      const _index = _parent.findIndex((s) => s.dndKey === _dndKey);
      if (_index < _parent.length - 1) {
        const _arr = cloneDeep(toRaw(_parent));
        const _index1 = _index;
        const _index2 = _index + 1;
        [_arr[_index1], _arr[_index2]] = [_arr[_index2], _arr[_index1]];
        _parent.splice(0, _parent.length);
        _parent.push(..._arr);
        nextTick(() => {
          _selector.unSelectAll();

          //设置选定的元素
          nextTick(() => {
            _selector.selectOneByDndKey(_dndKey);
          });
        });
      }
    } else {
      //非数组
    }
  };
  //根据dndKey删除元素
  const deleteByDndKey = (_dndKey) => {
    //_dndKey不可为空
    if (!_dndKey) {
      throw new Error("_dndKey不可为空");
    }
    //查找父级节点
    const _parent = _finder.findParentSchemaByDndKey(_dndKey);
    if (!_parent) {
      console.error("未查找到对应的父级节点");
      return;
    }
    if (Array.isArray(_parent)) {
      //数组
      //删除
      const _index = _parent.findIndex((s) => s.dndKey === _dndKey);
      _parent.splice(_index, 1);
      //取消所有选择
      _selector.unSelectAll();
    } else {
      //非数组
      const propName = _finder.findParentSchemaPropNameByDndKey(_dndKey);
      if (propName) {
        //删除
        _parent[propName] = [];
        //取消所有选择
        _selector.unSelectAll();
      } else {
        console.error("未查找到对应属性");
      }
    }
  };

  const appendEleDraggingToArea = (_area) => {
    //result
    const result = _finder.findWidgetSchemaNodeAndPropToSet(_area);
    //节点
    if (result) {
      //节点和属性
      const { schemaNode, dndProp } = result;
      // //子元素
      // if (draggingTool.value.mode === DRAGGING_MODE.MOVE) {
      //   //移动元素需要删除
      //   deleteByDndKey(draggingTool.value.initSchema.dndKey);
      // }
      const sub = _draggingToolOperation.createDropSchema(
        draggingTool.value?.initSchema
      );
      //往表格里面放button按钮
      if(schemaNode.ctype === "c-crud" && sub.ctype == "c-button"){
        schemaNode.columns = schemaNode.columns.map(column=>{
          if(!column.prop && column?.render?.length >= 0 ){
            column.render.push(sub)
          }
          return column
        })
      }else{
        //crud的操作栏目前只允许放button
        if(schemaNode.ctype === "c-crud" && sub.ctype !== "c-button"){
          ElMessage.warning("列表操作列暂时只支持按钮");
          return 
        }
        //添加元素
        //判断各种分支情况应该如何添加元素
        if (schemaNode[dndProp] === null || schemaNode[dndProp] === undefined) {
          schemaNode[dndProp] = [];
        }
        if (!Array.isArray(schemaNode[dndProp])) {
          const _obj = schemaNode[dndProp];
          schemaNode[dndProp] = [_obj];
        }
        schemaNode[dndProp].push(sub);
      }
      //会自动触发事件重新设置触发事件机制
      //选择该组件
      nextTick(() => {
        _selector.selectOneByDndKey(sub.dndKey);
      });
    } else {
      console.log("未匹配");
    }
  };
  const moveEleDraggingToArea = (_area) => {
    //result
    const result = _finder.findWidgetSchemaNodeAndPropToSet(_area);
    //节点
    if (result) {
      //节点和属性
      const { schemaNode, dndProp } = result;
      // //子元素
      // if (draggingTool.value.mode === DRAGGING_MODE.MOVE) {
      //   //移动元素需要删除
      //   deleteByDndKey(draggingTool.value.initSchema.dndKey);
      // }

      //校验&删除正在拖动的元素
      if (!draggingTool?.value?.initSchema?.dndKey) {
        throw new Error("正在拖动的元素没有被正确赋值");
      }
      const _draggingDndkey = draggingTool?.value?.initSchema?.dndKey;
      deleteByDndKey(_draggingDndkey);

      const sub = _draggingToolOperation.cloneDropSchema(
        draggingTool.value.initSchema
      );
      
      // 表格里面button互相移动
      if(schemaNode.ctype === "c-crud" && sub.ctype == "c-button"){
        schemaNode.columns = schemaNode.columns.map(column=>{
          if(!column.prop && column?.render?.length >= 0 ){
            column.render.push(sub)
          }
          return column
        })
      }else{
        //添加元素
        //判断各种分支情况应该如何添加元素
        if (schemaNode[dndProp] === null || schemaNode[dndProp] === undefined) {
          schemaNode[dndProp] = [];
        }
        if (!Array.isArray(schemaNode[dndProp])) {
          const _obj = schemaNode[dndProp];
          schemaNode[dndProp] = [_obj];
        }
        schemaNode[dndProp].push(sub);
      }
      //会自动触发事件重新设置触发事件机制
      //选择该组件
      nextTick(() => {
        _selector.selectOneByDndKey(sub.dndKey);
      });
    } else {
      console.log("未匹配");
    }
  };

  //前面插入
  const insertBefore = (_parent, _insertNode, _indicatorDndkey) => {
    if (Array.isArray(_parent)) {
      //数组
      const _index = _parent.findIndex((s) => s.dndKey === _indicatorDndkey);
      //前面插入
      _parent.splice(_index, 0, _insertNode);
    } else {
      //非数组
      const propName =
        _finder.findParentSchemaPropNameByDndKey(_indicatorDndkey);
      if (propName) {
        //前面插入
        _parent[propName] = [_insertNode, _parent[propName]];
      } else {
        console.error("未查找到对应属性");
      }
    }
  };
  //后面插入
  const insertAfter = (_parent, _insertNode, _indicatorDndkey) => {
    if (Array.isArray(_parent)) {
      //数组
      const _index = _parent.findIndex((s) => s.dndKey === _indicatorDndkey);
      //后方添加
      _parent.splice(_index + 1, 0, _insertNode);
    } else {
      //非数组
      const propName =
        _finder.findParentSchemaPropNameByDndKey(_indicatorDndkey);
      if (propName) {
        //后方添加
        _parent[propName] = [_parent[propName], _insertNode];
      } else {
        console.error("未查找到对应属性");
      }
    }
  };
  //元素周围追加
  const appendEleDraggingBesideEle = (_ele, _direction) => {
    //当前拖拽的元素
    if (!draggingTool.value) {
      throw new Error("当前拖拽的元素");
    }
    //当前mode
    //const _mode = draggingTool.value.mode;
    //当前的schema
    const _draggingSchema = _draggingToolOperation.createDropSchema(
      draggingTool.value.initSchema
    );

    const _dndKey = _ele.getAttribute("data-dnd-key");
    if (!_dndKey) {
      throw new Error("找不到对应的dndKey");
    }
    //当前拖拽的元素

    const _parent = _finder.findParentSchemaByDndKey(_dndKey);
    if (!_parent) {
      throw new Error("未找到对应父元素");
    }

    console.log(_parent, "_parent");

    if (_direction === "top" || _direction === "left") {
      //前方插入
      insertBefore(_parent, _draggingSchema, _dndKey);
    } else {
      //后方插入
      insertAfter(_parent, _draggingSchema, _dndKey);
    }

    //取消所有选择
    _selector.unSelectAll();
    //选择该组件
    nextTick(() => {
      _selector.selectOneByDndKey(_draggingSchema.dndKey);
    });
  };
  //元素周围移动
  const moveEleDraggingBesideEle = (_ele, _direction) => {
    //当前拖拽的元素
    if (!draggingTool.value) {
      throw new Error("当前拖拽的元素");
    }
    //当前mode
    //const _mode = draggingTool.value.mode;

    //校验&删除正在拖动的元素
    if (!draggingTool?.value?.initSchema?.dndKey) {
      throw new Error("正在拖动的元素没有被正确赋值");
    }
    const _draggingDndkey = draggingTool?.value?.initSchema?.dndKey;
    deleteByDndKey(_draggingDndkey);

    //当前的schema
    const _draggingSchema = _draggingToolOperation.cloneDropSchema(
      draggingTool.value.initSchema
    );

    const _dndKey = _ele.getAttribute("data-dnd-key");
    if (!_dndKey) {
      throw new Error("找不到对应的dndKey");
    }
    //当前拖拽的元素

    const _parent = _finder.findParentSchemaByDndKey(_dndKey);
    if (!_parent) {
      throw new Error("未找到对应父元素");
    }

    console.log(_parent, "_parent");

    if (_direction === "top" || _direction === "left") {
      //前方插入
      insertBefore(_parent, _draggingSchema, _dndKey);
    } else {
      //后方插入
      insertAfter(_parent, _draggingSchema, _dndKey);
    }

    //取消所有选择
    _selector.unSelectAll();
    //选择该组件
    nextTick(() => {
      _selector.selectOneByDndKey(_draggingSchema.dndKey);
    });
  };

  //获取父组件
  const getParentWidgetFromArea = (dropNode) => {
    let result = dropNode;
    while (!(result?.data?.nodeType === "widget")) {
      result = result.parent;
    }
    return result;
  };

  //获取父组件
  const getParentWidgetFromWidget = (dropNode) => {
    let result = dropNode.parent;
    while (!(result?.data?.nodeType === "widget")) {
      result = result.parent;
    }
    return result;
  };
  //获取父区域
  const getParentAreaFromWidget = (dropNode) => {
    let result = dropNode;
    while (!(result?.data?.nodeType === "area")) {
      result = result.parent;
    }
    return result;
  };

  //移动到对应的节点前
  const movePre = (draggingNode, dropNode) => {
    //移动到某个节点之后
    const _source = draggingNode.data; //_source
    const _sibling = dropNode.data; //_sibling
    const _parent = getParentWidgetFromWidget(dropNode).data;
    const _area = getParentAreaFromWidget(dropNode).data._prop;

    const _sourceSchema = _finder.findWidgetSchemaNode(_source.dndKey);
    const _siblingSchema = _finder.findWidgetSchemaNode(_sibling.dndKey);
    const _parentSchema = _finder.findWidgetSchemaNode(_parent.dndKey);

    if (!_parentSchema[_area]) {
      //throw new Error("对应的放置区域_area不存在");
      _parentSchema[_area] = [];
    }

    //删除加新增
    deleteByDndKey(_sourceSchema.dndKey);
    if (Array.isArray(_parentSchema[_area])) {
      //数组
      const _index = _parentSchema[_area].findIndex(
        (s) => s.dndKey === _siblingSchema.dndKey
      );
      //前面插入
      _parentSchema[_area].splice(_index, 0, _sourceSchema);
    } else {
      _parentSchema[_area] = [_sourceSchema, _parentSchema[_area]];
    }
  };
  //移动到对应的节点后
  const moveAfter = (draggingNode, dropNode) => {
    //移动到某个节点之后
    const _source = draggingNode.data; //_source
    const _sibling = dropNode.data; //_sibling
    const _parent = getParentWidgetFromWidget(dropNode).data;
    const _area = getParentAreaFromWidget(dropNode).data._prop;

    const _sourceSchema = _finder.findWidgetSchemaNode(_source.dndKey);
    const _siblingSchema = _finder.findWidgetSchemaNode(_sibling.dndKey);
    const _parentSchema = _finder.findWidgetSchemaNode(_parent.dndKey);

    if (!_parentSchema[_area]) {
      //throw new Error("对应的放置区域_area不存在");
      _parentSchema[_area] = [];
    }

    //删除加新增
    deleteByDndKey(_sourceSchema.dndKey);
    if (Array.isArray(_parentSchema[_area])) {
      //数组
      const _index = _parentSchema[_area].findIndex(
        (s) => s.dndKey === _siblingSchema.dndKey
      );
      //后方添加
      _parentSchema[_area].splice(_index + 1, 0, _sourceSchema);
    } else {
      _parentSchema[_area] = [_parentSchema[_area], _sourceSchema];
    }
  };
  //移动到对应的节点内
  const moveInner = (draggingNode, dropNode) => {
    // console.log(draggingNode, "draggingNode");
    // console.log(dropNode, "dropNode");
    const _source = draggingNode.data; //_source
    const _area = dropNode.data._prop; //_area
    const _target = getParentWidgetFromArea(dropNode).data; //_target
    // console.log(_source, "_source");
    // console.log(_area, "_area");
    // console.log(_target, "_target");
    if (!(_source?.dndKey && _target?.dndKey && _area)) {
      throw new Error("拖拽的源或目标不存在");
    }
    const _sourceSchema = _finder.findWidgetSchemaNode(_source.dndKey);
    const _targetSchema = _finder.findWidgetSchemaNode(_target.dndKey);
    //const _cpSourceSchema = cloneDeep(_sourceSchema);
    if (!_targetSchema[_area]) {
      //throw new Error("拖拽的源或目标_area不存在");
      _targetSchema[_area] = [];
    }
    //删除加新增
    deleteByDndKey(_sourceSchema.dndKey);
    if (Array.isArray(_targetSchema[_area])) {
      _targetSchema[_area].push(_sourceSchema);
    } else {
      _targetSchema[_area] = [_targetSchema, _sourceSchema];
    }
    //是否要切换到对应页面
  };

  return {
    moveForwardByDndKey,
    moveBackwardByDndKey,
    deleteByDndKey,
    appendEleDraggingToArea,
    moveEleDraggingToArea,
    appendEleDraggingBesideEle,
    moveEleDraggingBesideEle,
    //树节点调整后导致节点移动
    movePre,
    moveAfter,
    moveInner,
  };
};

export { useNodeEleModify };
