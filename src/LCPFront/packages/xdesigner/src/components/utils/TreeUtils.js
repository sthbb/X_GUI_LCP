//遍历数节点
const visit = (nodes, cb) => {
  for (const node of nodes) {
    //是否终止遍历
    const _r = cb(node);
    if (!(_r ?? true)) {
      break;
    }

    if (node?.children?.length) {
      visit(node.children, cb);
    }
  }
};

export class TreeUtils {
  static find(treeNodes, predicate) {
    let result = null;
    visit(treeNodes, (_node) => {
      if (predicate(_node)) {
        result = _node;
        //停止递归-相当于break
        return false;
      } else {
        //继续递归
        return true;
      }
    });
    return result;
  }

  //找到最顶层的节点
  static findTopLevel(_node) {
    let result = _node;
    while (result._parent) {
      result = result._parent;
    }
    return result;
  }
}
