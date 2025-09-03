<script setup>
import { defineProps, toRef, ref, watch, defineExpose, computed } from "vue";
import { Hooks } from "@lcp/xrenderer";

import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { Api, XEvtContext, WidgetRenderMode } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  renderMode,
  dndKey,
  scopedData,
  refName,
  refClassName,
  methods,
  refVisible,
  Expr: { evaluateScopedData },
  events: {
    addNode: addNodeHandler,
    editNode: editNodeHandler,
    deleteNode: deleteNodeHandler,
    nodeClick: nodeClickHandler,
  },
} = WidgetRegister.registCommon(Definition, props);

const refNodeKey = toRef(props, "nodeKey");

const refTree = ref(null);

const refOptions = toRef(props, "options");

const refAutoCheckChildren = toRef(props, "autoCheckChildren");

const refInitOpen = toRef(props, "initiallyOpen");

const refMultiple = toRef(props, "multiple");

const refShowOutLine = toRef(props, "showOutLine");

//initApi
const refInitApi = toRef(props, "initApi");

//配置选项
const refProp = toRef(props, "prop");

const _refPreIcon = toRef(props, "preIcon");
const refPreIcon = computed(() =>
  _refPreIcon.value?.startsWith("${")
    ? evaluateScopedData(_refPreIcon.value)
    : _refPreIcon.value
);
//是否可拖拽
const refDraggable = toRef(props, "draggable");
//数据源
const refCheckedData = toRef(props, "getCheckedData");

//新增选项
const refCreatable = toRef(props, "creatable");
const refAddIcon = toRef(props, "addIcon");

//修改选项
const refEditable = toRef(props, "editable");
const refEditIcon = toRef(props, "editIcon");

//删除选项
const refRemoveable = toRef(props, "removable");
const refDeleteIcon = toRef(props, "deleteIcon");

//被修改的前的节点值
const currentVal = ref({});

//节点被选中时更新数据域
const checkChange = () => {
  scopedData.value[refName.value] = refTree.value.getCheckedKeys(true);
};

//获取最开始的数据（获取所有节点数据）
const {
  data: initData,
  loading: initLoading,
  methods: { forceRefresh: initForceRefresh },
} = Api.useApi(refInitApi, scopedData, {
  defaultDefaultValue: {
    total: 0,
    records: [],
  },
  refVisible
});

//配置数据源(获取被选中的节点数据)
const {
  data,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refCheckedData, scopedData, {
  defaultDefaultValue: {
    total: 0,
    records: [],
  },
});

//动态的更新被选中的节点
watch(data, (newVal) => {
  refTree.value.setCheckedKeys(newVal?.records ?? []);
});

//添加节点
const appendNode = (node,data) => {
  if (!refCreatable.value) return;
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    data: {...data,parent:node.level === 1 ? null : node?.parent?.data}
  });
  addNodeHandler.value.handle(evt);
};

//删除节点
const removeNode = (node, data) => {
  if (!refRemoveable.value) return;
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    data: {...data,parent:node.level === 1 ? null : node?.parent?.data}
  });
  deleteNodeHandler.value.handle(evt);
};

//修改节点
const editNode = (node, data) => {
  if (!refEditable.value) return;
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    data: {...data,parent:node.level === 1 ? null : node?.parent?.data}
  });
  editNodeHandler.value.handle(evt);
};
//点击节点
const nodeClickEvent = (data,node) => {
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    data: {...data,parent:node.level === 1 ? null : node?.parent?.data}
  });
  nodeClickHandler.value.handle(evt);
};

//定义导出的函数
defineExpose({
  ...methods,
  /**
   * 重新加载
   */
  reloadAll() {
    initForceRefresh.value();
  },
  /**
   * 重新加载被选中的节点
   */
  reloadChecked() {
    forceRefresh.value();
  },
  /**
   * 获取被选中的节点
   */
  getCheckedNodes() {
    console.log("获取被选中的节点", refTree.value.getCheckedNodes());
    return refTree.value.getCheckedNodes();
  },
  /**
   * 获取修改后的树数据
   */
  getTreeData() {
    return refTree.value.data;
  },
});
</script>

<template>
  <div
    :class="['dnd-widget', 'dnd-common', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-tree
      :class="[
        'c-el-tree',
        { pointerEvents: renderMode === WidgetRenderMode.mode.design },
      ]"
      ref="refTree"
      :props="refProp"
      :node-key="refNodeKey"
      :data="refOptions ?? initData.records"
      :check-strictly="!refAutoCheckChildren"
      :default-expand-all="refInitOpen"
      :show-checkbox="refMultiple"
      :draggable="refDraggable"
      @check="checkChange"
      @node-click="nodeClickEvent"
    >
      <template #default="{ node, data }">
        <span
          class="line-box"
          v-if="
            refShowOutLine && node.level > 1 && node.childNodes.length === 0
          "
        >
          <span class="line"></span>
        </span>
        <span class="custom-tree-node">
          <span>
            <a v-if="!!refPreIcon" class="cxd-Tree-item-icons">
              <i v-if="refPreIcon.includes('fa')" :class="refPreIcon"></i>

              <el-icon v-else> <component :is="refPreIcon" /> </el-icon>
            </a>
            {{ node.label }}</span
          >
          <span @click.stop="() => {}">
            <!-- (data.creatable ?? true)"：每个节点的creatable没写就默认为true  -->
            <a
              @click="appendNode(data)"
              class="cxd-Tree-item-icons"
              v-show="refCreatable && (data.creatable ?? true)"
            >
              <el-tooltip content="添加子节点">
                <template v-if="refAddIcon.includes('fa')">
                  <i :class="refAddIcon"></i>
                </template>
                <template v-else>
                  <el-icon>
                    <component :is="refAddIcon" />
                  </el-icon>
                </template>
              </el-tooltip>
            </a>

            <a
              @click="editNode(node, data)"
              class="cxd-Tree-item-icons"
              v-show="refEditable && (data.editable ?? true)"
            >
              <el-tooltip content="编辑该节点">
                <template v-if="refEditIcon.includes('fa')">
                  <i :class="refEditIcon"></i>
                </template>
                <template v-else>
                  <el-icon>
                    <component :is="refEditIcon" />
                  </el-icon>
                </template>
              </el-tooltip>
            </a>
            <a
              @click="removeNode(node, data)"
              class="cxd-Tree-item-icons"
              v-show="refRemoveable && (data.removable ?? true)"
            >
              <el-tooltip content="删除该节点">
                <template v-if="refDeleteIcon.includes('fa')">
                  <i :class="refDeleteIcon"></i>
                </template>
                <template v-else>
                  <el-icon>
                    <component :is="refDeleteIcon" />
                  </el-icon>
                </template>
              </el-tooltip>
            </a>
          </span>
        </span>
      </template>
    </el-tree>
  </div>
</template>
<style lang="scss" scoped>
.pointerEvents {
  pointer-events: none;
}
</style>
