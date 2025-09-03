import * as uuid from "uuid";

/**
 * @class Identity,创建一个新Id
 */
export class Identity {
  //新建一个actionId
  static newActionId() {
    return `act:${uuid.v4()}`;
  }

  //新建一个ui树的treeNodeId
  static newTreeNodeId() {
    return `n:${uuid.v4()}`;
  }

  //新建一个渲染器的id
  static newRendererId() {
    return `r:${uuid.v4()}`;
  }

  //newId
  static newId() {
    return `ui:${uuid.v4()}`;
  }
  //newUUID
  static newUUID() {
    return uuid.v4();
  }

  //默认的拖拽id
  static newDefaultDndKey() {
    return `_default_dnd_:${uuid.v4()}`;
  }

  //拖拽id
  static newDndKey() {
    return `dnd_:${uuid.v4()}`;
  }
}
