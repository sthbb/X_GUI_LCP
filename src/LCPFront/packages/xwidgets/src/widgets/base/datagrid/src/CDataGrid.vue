<script>
import { Hooks, Utils } from "@lcp/xrenderer";
const { ScopedData, Api, I18n, WidgetCenter, WidgetNameSpace } = Hooks;
const { Identity } = Utils;
export default {};
</script>
<script setup>
import { defineProps, ref, toRef, getCurrentInstance } from "vue";

//默认属性设置
const DEFAULT_COLUMN_WIDTH = null;
const DEFAULT_ALIGN = "left";

const props = defineProps({
  id: {
    type: String,
    default: () => Identity.newId(),
  },
  columns: {
    type: Array,
  },
  dataSource: {
    type: Object,
  },
});

//数据域链提供者
const propData = ScopedData.getPropData(props);
//特殊容器
const scopedData = ScopedData.createCurrentScope(propData);

//翻译方法
const { t } = I18n.useTranslate();

//数据源
const refDataSource = toRef(props, "dataSource");
const { data } = Api.useApi(refDataSource, {
  defaultDefaultValue: [],
});

//分页参数
const currentPage = ref(1);
const pageSize = ref(5);
const total = ref(0);
const handleCurrentChange = (val) => {
  currentPage.value = val;
};
const handleSizeChange = (val) => {
  pageSize.value = val;
};

//列
const refColumns = toRef(props, "columns");

//@refId 注册组件
const refId = WidgetNameSpace.useId(props);
const instance = getCurrentInstance();
WidgetCenter.useRegist(refId, instance);
</script>
<template>
  <div class="c-datagrid">
    <div class="c-table">
      <el-table :data="data" stripe border>
        <el-table-column
          v-for="column in refColumns"
          :type="column.type"
          :prop="column.prop"
          :label="t(column.label)"
          :align="column.align ?? DEFAULT_ALIGN"
          :width="column.width ?? DEFAULT_COLUMN_WIDTH"
        />
      </el-table>
    </div>
    <div class="c-pagination">
      <el-pagination
        background
        layout="prev, pager, next"
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>
  </div>
</template>
