<script setup>
import { defineProps, toRef, ref, watch, defineExpose } from "vue";
import { Hooks } from "@lcp/xrenderer";
import DialogNodeConfig from "./dialogNodeConfig.vue";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { cloneDeep } from "lodash-es";

const { Api } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  dndKey,
  dndProp,
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  refClassName,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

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

//数据源
const refDataSource = toRef(props, "dataSource");

//添加节点时需要填写的信息
const refAddCtrls = toRef(props, "addControls");

//新增选项
const refCreatable = toRef(props, "creatable");

//添加节点时需要填写的信息
const refEditCtrls = toRef(props, "editControls");

//修改选项
const refEditable = toRef(props, "editable");

//删除选项
const refRemoveable = toRef(props, "removable");

//弹框是否显示
const dialogVisible = ref(false);

//弹框的标题
const title = ref("");

//判断弹框类型
const dialogType = ref(1); //1:新增  2:修改

//进行增删改操作的节点信息
const nodeValue = ref({});

//被修改删除的节点
const nodeInstance = ref({});

let id = 1000;
//被修改的前的节点值
const currentVal = ref({});

//节点被选中时更新数据域
const checkChange = () => {
  scopedData.value[refName.value] = refTree.value.getCheckedKeys(true);
};
//弹框的类型
const actionCtrls = ref({});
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
} = Api.useApi(refDataSource, scopedData, {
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
const appendNode = (data) => {
  actionCtrls.value = cloneDeep(refAddCtrls.value);
  dialogVisible.value = refCreatable.value;
  title.value = "新增选项";
  nodeValue.value = data;
};

//删除节点
const removeNode = (node, data) => {
  const parent = node.parent;
  const children = parent.data.children || parent.data;
  const index = children.findIndex((d) => d.$treeNodeId === data.$treeNodeId);
  children.splice(index, 1);
};

//修改节点
const editNode = (node, data) => {
  actionCtrls.value = cloneDeep(refEditCtrls.value);
  dialogVisible.value = refEditable.value;
  dialogType.value = 2;
  title.value = "编辑选项";
  nodeInstance.value = node;
  nodeValue.value = data;
  currentVal.value = data;
};

const onSubmit = (data) => {
  console.log("提交表单信息", data);
  dialogType.value == 1 ? Add(data) : edit(nodeInstance, data);
};
//新增操作
const Add = (val) => {
  const newChild = { ...val, children: [] };
  if (!nodeValue.value.children) {
    nodeValue.value.children = [];
  }
  nodeValue.value.children.push(newChild);
};
//修改操作
const edit = (node, data) => {
  node.value.data = { ...node.value.data, ...data };
};

//定义导出的函数
defineExpose({
  ...methods,
  /**
   * 重新加载
   */
  reload() {
    forceRefresh.value();
  },
  /**
   * 获取被选中的节点
   */
  getCheckedNodes() {
    console.log("获取被选中的节点", refTree.value.getCheckedNodes());
    return refTree.value.getCheckedNodes();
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
      class="c-el-tree"
      ref="refTree"
      :props="refProp"
      :node-key="refNodeKey"
      :data="refOptions ?? initData.records"
      :check-strictly="!refAutoCheckChildren"
      :default-expand-all="refInitOpen"
      :show-checkbox="refMultiple"
      @check="checkChange"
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
          <span>{{ node.label }}</span>
          <span>
            <!-- (data.creatable ?? true)"：每个节点的creatable没写就默认为true  -->
            <a
              @click="appendNode(data)"
              class="cxd-Tree-item-icons"
              v-show="refCreatable && (data.creatable ?? true)"
            >
              <el-tooltip content="添加子节点">
                <el-icon>
                  <plus />
                </el-icon>
              </el-tooltip>
            </a>
            <a
              @click="removeNode(node, data)"
              class="cxd-Tree-item-icons"
              v-show="refRemoveable && (data.removable ?? true)"
            >
              <el-tooltip content="删除该节点">
                <el-icon>
                  <delete />
                </el-icon>
              </el-tooltip>
            </a>
            <a
              @click="editNode(node, data)"
              class="cxd-Tree-item-icons"
              v-show="refEditable && (data.editable ?? true)"
            >
              <el-tooltip content="编辑该节点">
                <el-icon>
                  <tools />
                </el-icon>
              </el-tooltip>
            </a>
          </span>
        </span>
      </template>
    </el-tree>
    <!-- 新增、修改 节点信息的弹框 -->
    <DialogNodeConfig
      :title="title"
      :dialogVisible="dialogVisible"
      :actionCtrls="actionCtrls"
      :defaultVal="currentVal"
      @onSubmit="onSubmit"
    >
    </DialogNodeConfig>
  </div>
</template>
