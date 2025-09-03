<script setup>
import {
  defineProps,
  defineEmits,
  defineExpose,
  ref,
  toRef,
  toRaw,
  watch,
  nextTick,
  computed,
} from "vue";
import { Hooks } from "@lcp/xrenderer";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";

import CColumn from "./CColumn.vue";

const { WidgetExpressionProp, XEvtContext, WidgetRenderMode, WidgetMockData } =
  Hooks;

//const emits = defineEmits(["rowclick"]);
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  scopedData,
  renderMode,
  methods,
  refVisible,
  events: { rowclick: rowClickHandler, rowdbclick: rowDbClickHandler },
} = WidgetRegister.registCommon(Definition, props);

//列
const refColumns = toRef(props, "columns");

//数据源
const refSource = toRef(props, "source");

//mockData模拟数据
const mockData = WidgetMockData.useTableData(refColumns);
//真实数据
const realData = WidgetExpressionProp.useExpressionProp(
  refSource,
  scopedData,
  true //是否深拷贝、可避免递归循环问题
);
const data = computed(() => {
  return renderMode.value === WidgetRenderMode.mode.design
    ? mockData.value
    : realData.value;
});

// //是否内部使用
// const refInnerUse = toRef(props, "innerUse");

// //行点击事件
// const handleRowClick = (item) => {
//   console.log(item, "选中了");
//   //触发点击事件
//   const evt = XEvtContext.useEvtContext({
//     event: item,
//     data: {},
//   });
//   rowClickHandler.value.handle(evt);
//   // if (refInnerUse.value) {
//   //   emits("rowclick", item);
//   // } else {
//   //   const evt = XEvtContext.useEvtContext({
//   //     event: item,
//   //     data: {},
//   //   });
//   //   rowClickHandler.value.handle(evt);
//   // }
// };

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
  data,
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

const refTable = ref();
//定义导出的函数
defineExpose({
  ...methods, //通用函数导出
  //重新加载,未实现
  reload: () => {},
  getSelectionRows() {
    return toRaw(refTable.value.getSelectionRows());
  },
  //获取单选
  getSingleSelection() {
    return toRaw(singleSelectedRow.value);
  },
  //获取表格数据
  getTableData() {
    return data ?? [];
  },
  //获取当前选中行
  getCurrentSelection() {
    throw new Error("暂未实现");
    //return toRaw(refTable.value.getCurrentSelection());
  },
});
</script>
<template>
  <div class="c-table" v-show="refVisible">
    <el-table
      ref="refTable"
      :data="data"
      highlight-current-row
      stripe
      border
      @row-click="handleRowClick"
      @row-dblclick="handleRowDbClick"
      @current-change="handleCurrentChange"
    >
      <template v-for="(column, cindex) in refColumns">
        <CColumn
          :column="column"
          :cindex="cindex"
          :singleSelectedId="singleSelectedId"
          @single-change="handleSingleChange"
        />
      </template>
    </el-table>
  </div>
</template>
