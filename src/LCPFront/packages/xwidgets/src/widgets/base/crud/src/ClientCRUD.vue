<script setup>
import {
  defineProps,
  ref,
  toRef,
  defineExpose,
  toRaw,
  watch,
  nextTick,
  computed,
  onMounted,
} from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";

import CColumn from "./CColumn.vue";

const { XEvtContext, Api, ClientPagination } = Hooks;
const { Expression } = Utils;

//属性定义
const props = defineProps({
  common: {},
  config: {},
  sortable: {
    type: [Boolean, String],
  },
});
//配置文件
const config = toRaw(props.config);
//通用属性
const common = toRaw(props.common);

//排序的字段
const sortProp = ref(undefined);

//排序的顺序
const sortOrder = ref(undefined);

//对应列是否排序
const refSortable = toRef(props, "sortable");

//注入数据域
const {
  scopedData,
  events: { rowclick: rowClickHandler, rowdbclick: rowDbClickHandler, cellclick: cellClickHandler },
} = common;

//数据源
const refDataSource = toRef(config, "dataSource");
//列数据源
const refColumnsSource = toRef(config, "columnsSource");

//配置数据源
const {
  data,
  loading,
  p,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [],
});
//配置列数据源
const {
  data:columnsData,
  p:p1,
  methods: { forceRefresh: forceRefreshColumns},
} = Api.useApi(refColumnsSource, scopedData);
watch(
  columnsData,
  (newData) => {
    refColumns.value = newData
  },
  {
    deep: true,
  }
);
//分页模式
const refPageMode = toRef(config, "pageMode");
const refPropCurrentPage = toRef(config, "currentPage");
const refPropPageSize = toRef(config, "pageSize");

//排序处理事件
const sortChangeHandler = (p) => {
  sortProp.value = p.prop;
  sortOrder.value = p.order == "ascending" ? "asc" : "desc";
  console.log("sortProp", sortProp);
  console.log("sortOrder", sortOrder);
};

//调用hooks讲相应的属性映射到分页使用的数据
const currentPagination = ClientPagination.usePagination(
  refPageMode,
  refPropCurrentPage,
  refPropPageSize,
  data,
  scopedData,
  forceRefresh, //主动刷新数据源的方法
  sortProp,
  sortOrder
);

//列
let refColumns = ref(
  props.columnsSource && Object.keys(props.columnsSource).length > 0
    ? []
    : config.columns
);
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

//单元格点击事件
const handleCellClick = (item) => {
  console.log(item, "单元格单击了");
  //触发点击事件
  const evt = XEvtContext.useEvtContext({
    event: item,
    data: {},
  });
  cellClickHandler.value.handle(evt);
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

//行选中
const handleCurrentChange = (evt) => {};

//单选
const singleSelectedId = ref();
const singleSelectedRow = ref();
let needReset = true; //是否需要重置
let resetOldRow = undefined; //重置resetOldRow

//单选的列
const refRadioColumns = computed(() =>
  refColumns.value.filter((c) => c.type === "single" && c.prop && c.idProp)
);

//单选
const handleSingleChange = (idPropVal, idProp) => {
  //选中行字段
  //old
  resetOldRow = () => {
    const oldRow = singleSelectedRow.value;
    if (oldRow) {
      for (const column of refRadioColumns.value) {
        oldRow[column.prop] = undefined;
      }
    }
  };
  resetOldRow?.();

  //current
  const currentRow = currentPagination.value.pageData.find(
    (c) => c[idProp] === idPropVal
  );
  if (currentRow) {
    for (const column of refRadioColumns.value) {
      currentRow[column.prop] = true;
    }
    //选中新行
    needReset = false;
    singleSelectedId.value = idPropVal;
    singleSelectedRow.value = currentRow;
    //下一帧
    nextTick(() => {
      needReset = true;
    });
  }
};

//观察(此处可以实现选中保持功能)
watch(
  currentPagination,
  () => {
    //选中新行
    if (needReset) {
      resetOldRow?.();
      singleSelectedId.value = undefined;
      singleSelectedRow.value = undefined;
    }
  },
  {
    immediate: false,
    deep: true,
  }
);

const getRowStyle = ({row, column, rowIndex, columnIndex})=>{
  return config.rowStyle ? Expression.dataMapping(config.rowStyle,{...row,rowIndex}) : {}
}

const getCellStyle = ({row, column, rowIndex, columnIndex})=>{
  return config.cellStyle ? Expression.dataMapping(config.cellStyle,{...row,...column,rowIndex,columnIndex}) : {}
}

const refTable = ref();
defineExpose({
  reload: () => {
    forceRefresh.value();
    return p.value;
  },
  reloadColumn: () => {
    forceRefreshColumns.value();
    return p1.value;
  },
  getSelectionRows() {
    return refTable.value.getSelectionRows();
  },
  //获取单选
  getSingleSelection() {
    return singleSelectedRow.value;
  },
  getTableData() {
    return currentPagination.value.pageData ?? [];
  },
  getCurrentSelection() {
    throw new Error("暂未实现");
    //return singleSelected.value;
  },
});
</script>
<template>
  <div class="c-client-crud">
    <!-- {{ scopedData }} -->
    <!--    
      {{ currentPagination.pageData }} 
    -->
    <div class="c-table">
      <el-table
        :header-row-class-name="config.hideHeaderAndPage && currentPagination.pageData.length === 0 ? 'noHeader' : ''"
        ref="refTable"
        :data="currentPagination.pageData"
        highlight-current-row
        :stripe="config.stripe"
        border
        v-loading="loading"
        @row-click="handleRowClick"
        @row-dblclick="handleRowDbClick"
        @cell-click="handleCellClick" 
        @sort-change="sortChangeHandler"
        @current-change="handleCurrentChange"
        :row-style="getRowStyle"
        :cell-style="getCellStyle"
      >
        <template v-for="(column, cindex) in refColumns">
          <CColumn
            :column="column"
            :cindex="cindex"
            :singleSelectedId="singleSelectedId"
            :sortable="refSortable"
            @single-change="handleSingleChange"
          />
        </template>
      </el-table>
    </div>
    <!-- <el-divider v-if="refPageMode === 'client' || refPageMode === 'refresh'" /> -->
    <div
      v-if="(!(config.hideHeaderAndPage && currentPagination.pageData.length === 0)) && (refPageMode === 'client' || refPageMode === 'refresh')"
      class="c-pagination"
    >
      <el-pagination
        background
        layout="prev, pager, next,sizes,total"
        v-model:current-page="currentPagination.currentPage"
        v-model:page-size="currentPagination.pageSize"
        :page-sizes="currentPagination.pageSizes"
        :total="currentPagination.total"
        @size-change="currentPagination.handleSizeChange"
        @current-change="currentPagination.handleCurrentChange"
      />
    </div>
  </div>
</template>
