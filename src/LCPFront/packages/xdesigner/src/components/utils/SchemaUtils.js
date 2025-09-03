import { Utils } from "@lcp/xrenderer";
import { DEFAULT_PAGE_SCHEMA } from "./Constants.js";

const { Identity } = Utils;
/**
 * SchemaUtils
 */
export class SchemaUtils {
  //创建默认的PageJsonSchema
  static CreatePageSchemaCode() {
    return JSON.stringify(
      Object.assign(DEFAULT_PAGE_SCHEMA, {
        dndKey: Identity.newDndKey(),
      })
    );
  }

  //syncCurrentSchema
  static syncCurrentSchema(_target, _finder) {
    if (!_target) {
      throw new Error("选中的值为null");
    }
    if (!_target.dndKey) {
      throw new Error("必须包含dndKey");
    }
    const _sourceNode = _finder.findWidgetSchemaNode(_target.dndKey);
    if (!_sourceNode) {
      throw new Error("未查找到对应的node");
    }

    const tkeys = Object.keys(_target);
    const skeys = Object.keys(_sourceNode);

    const needDel = tkeys.filter((t) => !skeys.includes(t) && t !== "dndKey");
    for (const k of needDel) {
      delete _target[k];
    }
    const { dndKey, ...rest } = _sourceNode;
    Object.assign(_target, rest);
  }

  //同步syncRootSchema
  static syncRootSchema(_source, _finder) {
    if (!_source) {
      throw new Error("选中的值为null");
    }
    if (!_source.dndKey) {
      throw new Error("必须包含dndKey");
    }

    const _targetNode = _finder.findWidgetSchemaNode(_source.dndKey);
    if (!_targetNode) {
      throw new Error("未查找到对应的node");
    }

    const tkeys = Object.keys(_targetNode);
    const skeys = Object.keys(_source);
    const needDel = tkeys.filter((t) => !skeys.includes(t) && t !== "dndKey");
    for (const k of needDel) {
      delete _targetNode[k];
    }
    const { dndKey, ...rest } = _source;
    Object.assign(_targetNode, rest);
  }

  //设置schema
  static setSchema(
    _target,
    _source
    //_finder
  ) {
    if (!_target) {
      throw new Error("选中的值为null");
    }
    if (!_target.dndKey) {
      throw new Error("必须包含dndKey");
    }
    // const _targetNode = _finder.findWidgetSchemaNode(_target.dndKey);
    // if (!_targetNode) {
    //   throw new Error("未查找到对应的node");
    // }
    const tkeys = Object.keys(_target);
    const skeys = Object.keys(_source);
    const needDel = tkeys.filter((t) => !skeys.includes(t) && t !== "dndKey");
    for (const k of needDel) {
      delete _target[k];
    }
    const { dndKey, ...rest } = _source;
    Object.assign(_target, rest);
  }
}
