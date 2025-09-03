import { JSONPath } from "jsonpath-plus";
export class NodeEleFinder {
  rootSchema = null;
  constructor(_rootSchema) {
    this.rootSchema = _rootSchema;
  }

  //查找组件结构
  static findWidgetSchemaNodeByDndKey(rootSchema, _dndKey) {
    //定位json的位置
    console.log(_dndKey, "_dndKey");
    const resultList = JSONPath({
      path: `$.[?(@ && @.dndKey=='${_dndKey}')]`,
      json: [rootSchema],
    });
    if (resultList.length) {
      return resultList[0];
    } else {
      return null;
    }
  }

  //查找组件结构
  findWidgetSchemaNode = (_dndKey) => {
    //定位json的位置
    console.log(_dndKey, "_dndKey");
    const resultList = JSONPath({
      path: `$.[?(@ && @.dndKey=='${_dndKey}')]`,
      json: [this.rootSchema.value],
    });
    if (resultList.length) {
      return resultList[0];
    } else {
      return null;
    }
  };

  //查找需要设置的节点和属性
  findWidgetSchemaNodeAndPropToSet = (ele) => {
    const { dndKey: _dndKey, dndProp } = JSON.parse(
      ele.getAttribute("data-dnd-prop")
    );
    if (_dndKey && dndProp) {
      const schemaNode = this.findWidgetSchemaNode(_dndKey);
      if (schemaNode) {
        return { schemaNode: schemaNode, dndProp: dndProp };
      } else {
        return null;
      }
    }
    return null;
  };

  //通过ele元素查找到对应的schema
  findWidgetSchemaByEle = (ele) => {
    const _dndKey = ele.getAttribute("data-dnd-key");
    if (!_dndKey) {
      return;
    }
    const _schema = this.findWidgetSchemaNode(_dndKey);
    if (!_schema) {
      return;
    }
    return _schema;
  };

  //通过dndKey查找对应的dom元素
  findEleByDndKey = (_dndKey) => {
    const _ele = window.document.querySelector(
      `.dnd-widget[data-dnd-key='${_dndKey}']`
    );
    return _ele;
  };

  //根据区域元素查找上级最近的widget元素
  findParentWidgetEleByAreaEle = (_areaEle) => {
    if (!_areaEle) {
      return;
    }
    const { dndKey: _dndKey } = JSON.parse(
      _areaEle.getAttribute("data-dnd-prop")
    );
    if (!_dndKey) {
      return;
    }
    const _parentWigetEle = this.findEleByDndKey(_dndKey);
    if (!_parentWigetEle) {
      return;
    }
    return _parentWigetEle;
  };

  //查找父级元素
  findParentSchemaByDndKey = (_dndKey) => {
    const resultList = JSONPath({
      path: `$.[?(@ && @.dndKey=='${_dndKey}')]^`,
      json: [this.rootSchema.value],
    });
    if (resultList.length) {
      const _parent = resultList[0];
      return _parent;
    } else {
      return null;
    }
  };
  //查找父级元素对应的属性名
  findParentSchemaPropNameByDndKey = (_dndKey) => {
    const _parentPropNames = JSONPath({
      path: `$.[?(@ && @.dndKey=='${_dndKey}')]~`,
      json: [this.rootSchema.value],
    });
    if (_parentPropNames.length) {
      const parentPropName = _parentPropNames[0];
      return parentPropName;
    } else {
      return null;
    }
  };
}
