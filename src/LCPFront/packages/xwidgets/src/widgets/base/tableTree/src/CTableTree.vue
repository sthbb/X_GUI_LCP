<script setup>
import { defineProps, defineExpose, ref, toRef, toRaw, watch } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";
import CColumn from "./CColumn.vue";
import XEUtils from "xe-utilS";
import { isEmpty, cloneDeep } from "lodash-es";

const { Api, XEvtContext, ServerPagination } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  refClassName,
  scopedData,
  methods,
  refVisible,
  events: { rowclick: rowClickHandler, rowdbclick: rowDbClickHandler },
} = WidgetRegister.registCommon(Definition, props);

//数据源
const refDataSource = toRef(props, "dataSource");

const treeData = ref([]);
//分页模式
const refPageMode = ref("server");
const refPropCurrentPage = toRef(props, "currentPage");
const refPropPageSize = toRef(props, "pageSize");

//设置所有分页参数
const currentPagination = ServerPagination.usePagination(
  refPageMode,
  refPropCurrentPage,
  refPropPageSize,
  scopedData
);

//配置数据源
const {
  data,
  loading,

  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {
    total: 0,
    records: [],
  },
  refVisible
});
// 列
const refColumns = toRef(props, "columns");

//子节点名称
const refChildrenName = toRef(props, "childrenName");
//父节点唯一标识符
const refParentKey = toRef(props, "parentKey");
//子节点唯一标识符
const refChildrenKey = toRef(props, "childrenKey");
//数据是否已处理
const refIsDataProcessed = toRef(props, "isDataProcessed");

const dataProcessed = async () => {
  if (!scopedData.value[refIsDataProcessed.value] && data.value.total != 0) {
    let paramsKey = {
      parentKey: refParentKey.value,
      key: refChildrenKey.value,
    };
    treeData.value = toArrayTree(cloneDeep(data.value.records), paramsKey);
    return;
  } else if (data.value.total != 0) {
    treeData.value = data.value.records;
    return;
  } else {
    treeData.value = [];
  }
};
const toArrayTree = (array, opt = {}) => {
  const { key = "RECIPE_ID", parentKey = "UPPER_RECIPE_ID" } = opt;
  let result = filterByChildRecipeId(array, null);
  function filterByChildRecipeId(arr, parentId) {
    const filteredArr = arr.filter((obj) => obj[parentKey] == parentId);
    filteredArr.forEach((obj) => {
      const children = filterByChildRecipeId(arr, obj[key]);
      if (children.length > 0) {
        obj.children = children;
      }
    });

    return filteredArr;
  }
  return result;
};
//行点击事件
const handleRowClick = (item) => {
  console.log(item, "单击了");
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    event: item,
    data: {},
  });
  rowClickHandler.value.handle(evt);
};

//行双击事件
const handleRowDbClick = (item) => {
  console.log(item, "双击了");
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    event: item,
    data: {},
  });
  rowDbClickHandler.value.handle(evt);
};
watch(
  data,
  (newVal) => {
    if (newVal == undefined) {
      treeData.value = [];
      return;
    }
    dataProcessed();
  },
  {
    deep: true,
    immediate: true,
  }
);
const refTable = ref();
//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
  /**
   * 重新加载
   */
  reload() {
    if (currentPagination.value.currentPage !== 1) {
      //重置页码刷新
      currentPagination.value.currentPage = 1;
    } else {
      //强制刷新
      forceRefresh.value();
    }
  },
  /**
   * 获取表格选中行
   */
  getSelectionRows() {
    return toRaw(refTable.value.getSelectionRows());
  },
  /**
   * 获取表格数据
   */
  getTableData() {
    return data.value.records ?? [];
  },
});
</script>
<template>
  <div :class="['c-crud', 'dnd-widget', 'dnd-common', refClassName]" :data-dnd-key="dndKey" :data-style-key="dndKey"
    v-show="refVisible">
    <div class="c-server-crud">
      <div class="c-table">
        <el-table ref="refTable" :data="treeData ?? []" border lazy v-loading="loading" :row-key="refChildrenKey"
          @row-click="handleRowClick" @row-dblclick="handleRowDbClick"
          :tree-props="{ children: 'children', hasChildren: 'hasChildren' }">
          <template v-for="column in refColumns">
            <CColumn :column="column" />
          </template>
        </el-table>
      </div>
      <el-divider />
      <div class="c-pagination">
        <el-pagination background layout="prev, pager, next,sizes,total"
          v-model:current-page="currentPagination.currentPage" v-model:page-size="currentPagination.pageSize"
          :page-sizes="currentPagination.pageSizes" :total="data ? data.total : 0"
          @size-change="currentPagination.handleSizeChange" @current-change="currentPagination.handleCurrentChange" />
      </div>
    </div>
  </div>
</template>
