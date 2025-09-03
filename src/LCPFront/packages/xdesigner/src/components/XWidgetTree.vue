<script setup>
import { defineProps, defineEmits, ref, toRef, watch } from "vue";
import { Utils } from "@lcp/xrenderer";
import { TreeUtils } from "./utils/TreeUtils.js";

//属性映射数据
import { propsMap } from "../meta/props.js";
import { ElMessage } from "element-plus";
import { cloneDeep } from "lodash-es";

const { Identity } = Utils;

//定义属性
const props = defineProps({
  rootSchema: {},
  currentSchema: {},
});

//refTree
const refTree = ref();

//结果列表
const treeList = ref([]);

const dargStartTreeList = ref([]);
const dragResult = ref(true);
//当前选中的nodeKey
const currentNodeKey = ref();

//定义事件触发
const emits = defineEmits(["currentWidgetSelectedChange", "treeSchemaChange"]);
const refCurrentSchema = toRef(props, "currentSchema");
watch(
  refCurrentSchema,
  (newVal) => {
    if (newVal && newVal.dndKey) {
      //查找对应的节点并赋值
      const _node = TreeUtils.find(
        treeList.value,
        (n) => n.dndKey === newVal.dndKey
      );
      if (_node) {
        //refTree.value.setCurrentKey(_node.nid);
        currentNodeKey.value = _node.nid; //这里不会触发handleCurrentChange事件从而引发BUG

        let element = document.getElementById(_node.dndKey);
        element.scrollIntoView({
          behavior: "smooth",
          block: "center",
          inline: "center",
        });
        //refTree.value.setCurrentKey(_node.nid);
      }
    }
  },
  {
    immediate: true,
    deep: true,
  }
);

//属性转换
const visitAreas = (node, treeNode) => {
  const _areas = propsMap.get(node.ctype)?.areas ?? [];
  //存在子集区域的情况下
  if (_areas.length > 0) {
    treeNode.children = [];
    for (const _area of _areas) {
      let areaTreeNode = {
        nid: Identity.newTreeNodeId(),
        nodeType: "area",
        label: _area.label ?? _area.prop,
        _prop: _area.prop,
        children: [],
      };
      //从node当中获取对应的子组件
      const subNodes = node[_area.prop] ?? [];
      if (Array.isArray(subNodes)) {
        for (const subNode of subNodes) {
          let tn = visitNode(subNode);
          if (tn !== undefined && tn !== null) {
            //设置父节点指针
            tn._parent = areaTreeNode;
            areaTreeNode.children.push(tn);
          }
        }
      } else {
        let tn = visitNode(subNodes);
        if (tn !== undefined && tn !== null) {
          //设置父节点指针
          tn._parent = areaTreeNode;
          areaTreeNode.children.push(tn);
        }
      }

      //设置父节点指针
      areaTreeNode._parent = treeNode;
      treeNode.children.push(areaTreeNode);
    }
  }
  //分情况讨论
  //page
  //dialog
  //crud
  //其他
};

const visitEvents = (node, treeNode) => {
  if (node.events) {
    for (const p in node.events) {
      //p click dbclick rowclick
      const actions = node.events[p]?.actions ?? [];
      for (const _action of actions) {
        //script
        //dialog
        if (
          _action.actionType === "dialog" &&
          _action.dialog &&
          _action.dialog.ctype === "c-dialog"
        ) {
          //遍历处理一下dialog节点
          visitNode(_action.dialog);
        }
      }
    }
  } else if (node.ctype === "c-action") {
    //action_button
    //dialog
    if (
      node.actionType === "dialog" &&
      node.dialog &&
      node.dialog.ctype === "c-dialog"
    ) {
      //遍历处理一下dialog节点
      visitNode(node.dialog);
    }
  }
};

const visitNode = (node) => {
  //查看节点本身的问题

  //判空
  if (node === null || node === undefined) {
    return;
  }
  if (node.ctype === "c-page") {
    let treeNode = {
      nid: Identity.newTreeNodeId(),
      ctype: node.ctype,
      nodeType: "widget",
      label: "页面",
      dndKey: node.dndKey ?? undefined,
    };
    treeList.value.push(treeNode);

    //查看区域
    visitAreas(node, treeNode);
    //查看事件
    visitEvents(node, treeNode);

    return null;
  } else if (node.ctype === "c-dialog") {
    let treeNode = {
      nid: Identity.newTreeNodeId(),
      ctype: node.ctype,
      nodeType: "widget",
      label: "对话框",
      dndKey: node.dndKey ?? undefined,
    };

    treeList.value.push(treeNode);
    //查看区域
    visitAreas(node, treeNode);
    //查看事件
    visitEvents(node, treeNode);

    return null;
  } else if (node.ctype !== null && node.ctype !== undefined) {
    let treeNode = {
      nid: Identity.newTreeNodeId(),
      ctype: node.ctype,
      nodeType: "widget",
      label: node.ctype,
      dndKey: node.dndKey ?? undefined,
    };

    //无须增加根节点
    //treeList.push(treeNode);
    //查看区域
    visitAreas(node, treeNode);
    //查看事件
    visitEvents(node, treeNode);

    return treeNode;
  } else {
    return null;
  }
};

//refRootSchema
const refRootSchema = toRef(props, "rootSchema");
watch(
  refRootSchema,
  (newVal, oldVal) => {
    if (newVal === undefined || newVal === null) {
      return;
    }

    treeList.value = [];
    visitNode(newVal);
  },
  {
    immediate: true,
    deep: true,
  }
);

//当前选择的节点改变时
const handleCurrentChange = (_node, _node_evt) => {
  console.log(_node_evt, "_node_evt");
  console.log(_node, "_node");
  currentNodeKey.value = _node.nid;
  //选择的widget改变时
  if (_node.nodeType === "widget") {
    emits("currentWidgetSelectedChange", _node);
  }
};

const handleDragStart = (node, ev) => {
  dragResult.value = true;
  dargStartTreeList.value = cloneDeep(treeList.value);
  //console.log("drag start", node);
};
const handleDragEnter = (draggingNode, dropNode, ev) => {
  //console.log("tree drag enter:", dropNode.label);
};
const handleDragLeave = (draggingNode, dropNode, ev) => {
  //console.log("tree drag leave:", dropNode.label);
};
const handleDragOver = (draggingNode, dropNode, ev) => {
  //console.log("tree drag over:", dropNode.label);
};
const handleDragEnd = (draggingNode, dropNode, dropType, ev) => {
  //console.log("tree drag end:", dropNode && dropNode.label, dropType);
  if (dropNode.label == "c-column-operation") {
    if (draggingNode.label == "c-button" || draggingNode.label == "c-action") {
      ElMessage.warning("只能将按钮拽入操作列");
      dragResult.value = false;
    }
  }
};
const handleDrop = (draggingNode, dropNode, dropType, ev) => {
  console.log("tree drop:", draggingNode, dropNode, dropType);
  if (dragResult.value) {
    emits("treeSchemaChange", {
      draggingNode,
      dropNode,
      dropType,
      ev,
    });
  } else {
    treeList.value = cloneDeep(dargStartTreeList.value);
  }
  dargStartTreeList.value = [];
};
const allowDrop = (draggingNode, dropNode, type) => {
  // console.log(dropNode, "dropNode");
  // console.log(type, "dropNode-type");
  //这里可以增加判断条件
  if (type === "inner") {
    return dropNode.data?.nodeType === "area";
  } else if (type === "next") {
    return dropNode.data?.nodeType === "widget";
  } else {
    return false;
  }
};
const allowDrag = (draggingNode) => {
  //console.log(draggingNode, "draggingNode");
  return (
    draggingNode.data?.nodeType === "widget" &&
    draggingNode.data?.ctype !== "c-page" &&
    draggingNode.data?.ctype !== "c-dialog"
  );
};

// const data = [
//   {
//     label: "Level one 1",
//     children: [
//       {
//         label: "Level two 1-1",
//         children: [
//           {
//             label: "Level three 1-1-1",
//           },
//         ],
//       },
//     ],
//   },
//   {
//     label: "Level one 2",
//     children: [
//       {
//         label: "Level two 2-1",
//         children: [
//           {
//             label: "Level three 2-1-1",
//           },
//         ],
//       },
//       {
//         label: "Level two 2-2",
//         children: [
//           {
//             label: "Level three 2-2-1",
//           },
//         ],
//       },
//     ],
//   },
//   {
//     label: "Level one 3",
//     children: [
//       {
//         label: "Level two 3-1",
//         children: [
//           {
//             label: "Level three 3-1-1",
//           },
//         ],
//       },
//       {
//         label: "Level two 3-2",
//         children: [
//           {
//             label: "Level three 3-2-1",
//           },
//         ],
//       },
//     ],
//   },
// ];
</script>
<template>
  <el-tree ref="refTree" node-key="nid" draggable highlight-current default-expand-all :expand-on-click-node="false"
    :current-node-key="currentNodeKey" :data="treeList" :allow-drop="allowDrop" :allow-drag="allowDrag"
    @current-change="handleCurrentChange" @node-drag-start="handleDragStart" @node-drag-enter="handleDragEnter"
    @node-drag-leave="handleDragLeave" @node-drag-over="handleDragOver" @node-drag-end="handleDragEnd"
    @node-drop="handleDrop">


    <template #default="{ node, data }">
      <span class="x-tree-node">
        <span :id="data.dndKey">{{ node.label }}</span>
      </span>
    </template>
  </el-tree>


  <!-- <div>{{ currentNodeKey }}|{{ currentSchema?.dndKey }}</div> -->
</template>
<style lang="scss" scoped>
// :deep(.el-tree) {
//   width: max-content;
// }
:deep(.el-tree-node) {
  width: max-content;
}
</style>
