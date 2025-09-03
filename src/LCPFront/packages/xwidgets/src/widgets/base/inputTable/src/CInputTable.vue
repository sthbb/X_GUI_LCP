<script setup>
import { ref, defineExpose, toRef, watch } from "vue";
import { ElMessageBox } from "element-plus";
import { Hooks, Utils } from "@lcp/xrenderer";
import CColumn from "./CColumn.vue";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { XEvtContext, Api } = Hooks;
const { Identity } = Utils;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t,
  scopedData,
  refClassName,
  methods,
  refVisible,
  events: { rowclick: rowClickHandler },
} = WidgetRegister.registCommon(Definition, props);

const DEFAULT_ALIGN = "left";

//唯一标识
const refIdField = toRef(props, "idField");
const refDataSource = toRef(props, "dataSource");
//列
const refColumns = toRef(props, "columns");

//是否可修改
const refEditable = toRef(props, "editable");

//是否可增加
const refAddable = toRef(props, "addable");

//是否可删除
const refRemovable = toRef(props, "removable");
const newId = () => Identity.newId();

//判断表格中的单元行是否在编辑/新增状态
const isActive = ref(false);

//表格数据
const tableData = ref([]);
//配置数据源
const {
  data,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [],
  refVisible
});

watch(
  data,
  (newVal) => {
    tableData.value = JSON.parse(JSON.stringify(newVal.records));
  },
  { deep: true }
);

//编辑
const handleEdit = (evt, row) => {
  if (isActive.value) {
    return;
  }
  row.isEdit = true;
  //拷贝
  row.data = { ...row };
  isActive.value = true;
};

//新增
const handleAdd = () => {
  //如果表格单元行处在激活状态则不能继续点新增单元行
  if (isActive.value) {
    return;
  }
  isActive.value = true;
  tableData.value = Array.isArray(tableData.value) ? tableData.value : [];

  tableData.value.push({
    // [refIdField.value]: newId(),
    add: true,
  });
  console.log("添加的数据有", tableData);
};

//确认
const handleUpdateOk = (evt, row) => {
  row.data = {};
  row.isEdit = false;
  row.add = false;
  isActive.value = false;
};

//取消
const handleUpdateCancel = (evt, row) => {
  //新增-- 删除新增的单元行
  row.add ? tableData.value?.pop() : null;
  //编辑-- 还原单元行数据
  row.isEdit ? Object.assign(row, row.data) : null;
  row.data = {};
  row.isEdit = false;
  row.add = false;
  isActive.value = false;
};

//删除
const handleDelete = (evt, row) => {
  ElMessageBox.confirm("确认删除?", "warning", {
    confirmButtonText: "确认",
    cancelButtonText: "取消",
    type: "warning",
    draggable: true,
  })
    .then(() => {
      // console.log("refFiled", refIdField);
      tableData.value = tableData.value.filter((el) =>
        refIdField.value
          ? el[refIdField.value] != row[refIdField.value]
          : el != row
      );
      console.log("确认");
    })
    .catch(() => {
      console.log("取消");
    });
};

//暴露方法
defineExpose({
  ...methods,
  //重新加载
  reload() {
    forceRefresh.value();
  },
  getTableData() {
    return tableData.value ?? [];
  },
  //往table里添加数据
  addTableData(args) {
    const { data } = { ...args };
    for (let i = 0; i < data.list.length; i++) {
      if (props.AddToWhere == "first") {
        tableData.value.unshift({
          [refIdField.value]: newId(),
          ...data.list[i],
        });
      } else if (props.AddToWhere == "last") {
        tableData.value.push({
          [refIdField.value]: newId(),
          ...data.list[i],
        });
      }
    }
    console.log("添加后的数据", tableData.value);
  },
});
</script>

<template>
  <div
    :class="['c-input-table', 'dnd-widget', 'dnd-common', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-button
      class="m-b-16"
      type="primary"
      v-if="refAddable"
      @click="handleAdd()"
      >新增</el-button
    >

    <el-table
      :data="tableData"
      border
      stripe
      highlight-current-row
      @row-key="(row) => `c_${row[refIdField]}`"
    >
      <CColumn
        :column="column"
        v-for="(column, index) of refColumns"
        :key="`column_${index}`"
      />

      <el-table-column
        label="操作"
        v-if="refEditable || refRemovable"
        fixed="right"
        width="180"
      >
        <template #default="{ row }">
          <div>
            <div v-if="row.isEdit || row.add">
              <el-button @click="(evt) => handleUpdateOk(evt, row)"
                >确认</el-button
              >
              <el-button @click="(evt) => handleUpdateCancel(evt, row)"
                >取消</el-button
              >
            </div>
            <div v-else>
              <el-button
                v-if="refEditable"
                @click="(evt) => handleEdit(evt, row)"
                >编辑
              </el-button>
              <el-button
                v-if="refRemovable"
                @click="(evt) => handleDelete(evt, row)"
                >删除</el-button
              >
            </div>
          </div>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>
