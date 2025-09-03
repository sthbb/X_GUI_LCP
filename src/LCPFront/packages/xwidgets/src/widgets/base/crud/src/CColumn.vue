<script setup>
import { defineProps, toRef, defineEmits, computed, ref } from "vue";
import { XSchemaNode, Hooks, Scoped } from "@lcp/xrenderer";

const { I18n, WidgetExpressionProp, ScopedData } = Hooks;
const { XScopedDataCreateProvider, XScopedDataUseProvider } = Scoped;

//默认属性设置
const DEFAULT_COLUMN_WIDTH = null;
const DEFAULT_ALIGN = "left";

const props = defineProps({
  column: {
    type: Object,
  },
  cindex: {
    type: Number,
  },
  singleSelectedId: {},
  sortable: {
    type: [Boolean, String],
  },
});

//翻译方法
const { t } = I18n.useTranslate();

//column
const column = toRef(props, "column");

//是否需要排序
const refSortable = toRef(props, "sortable");

//defineEmits
const emits = defineEmits(["singleChange"]);

//handleChange
const handleChange = (idPropVal, idProp) => {
  emits("singleChange", idPropVal, idProp);
};
//获取数据域
const scopedData = ScopedData.useScopedData();
const getVisible = computed(()=>(item)=>{
  return item.hasOwnProperty('visible') ? WidgetExpressionProp.useExpressionProp(ref(item.visible),scopedData,false) : true
})
</script>
<template>
  <!--序号-->
  <el-table-column
    v-if="column.type === 'index'"
    :type="column.type"
    :prop="column.prop"
    :label="t(column.label)"
    :align="column.align ?? DEFAULT_ALIGN"
    :width="column.width ?? DEFAULT_COLUMN_WIDTH"
    :fixed="column.fixed"
  />
  <!--单选-->
  <el-table-column
    v-else-if="column.type === 'single'"
    :type="column.type"
    :prop="column.prop"
    :label="t(column.label)"
    :align="column.align ?? 'center'"
    :width="column.width ?? 60"
    :fixed="column.fixed"
  >
    <template #default="scope">
      <el-radio-group
        :modelValue="singleSelectedId"
        @click.stop.native="() => {}"
        @change="(idPropVal) => handleChange(idPropVal, column.idProp)"
      >
        <el-radio :label="scope.row[column.idProp]"> &nbsp; </el-radio>
      </el-radio-group>
    </template>
  </el-table-column>
  <!--多选-->
  <el-table-column
    v-else-if="column.type === 'selection'"
    :type="column.type"
    :prop="column.prop"
    :label="t(column.label)"
    :align="column.align ?? DEFAULT_ALIGN"
    :width="column.width ?? DEFAULT_COLUMN_WIDTH"
    :fixed="column.fixed"
  />
  <!--一般字段-->
  <el-table-column
    v-else-if="getVisible(column)"
    :sortable="refSortable ? 'custom' : false"
    show-overflow-tooltip
    :type="column.type"
    :prop="column.prop"
    :label="t(column.label)"
    :align="column.align ?? DEFAULT_ALIGN"
    :width="column.width ?? DEFAULT_COLUMN_WIDTH"
    :min-width="column.minWidth ?? DEFAULT_COLUMN_WIDTH"
    :fixed="column.fixed"
  >
    <template #default="scope">
      <XScopedDataCreateProvider
        :scopedData="scope.row"
        :canAccessSuperData="column.canAccessSuperData"
      >
        <XSchemaNode v-if="column.render" :config="column.render" />
        <XScopedDataUseProvider v-else #default="{ data }">
          <span>
            {{ data?.[column.prop] }}
          </span>
        </XScopedDataUseProvider>
      </XScopedDataCreateProvider>
    </template>
  </el-table-column>
</template>
