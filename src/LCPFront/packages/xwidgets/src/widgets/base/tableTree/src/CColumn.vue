<script setup>
import { defineProps, toRef } from "vue";
import { XSchemaNode, Hooks, Scoped } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { XScopedDataCreateProvider, XScopedDataUseProvider } = Scoped;

//默认属性设置
const DEFAULT_COLUMN_WIDTH = null;
const DEFAULT_ALIGN = "left";

const props = defineProps({
  column: {
    type: Object,
  },
});

//翻译方法
const { t } = I18n.useTranslate();

//column
const column = toRef(props, "column");
</script>
<template>
  <el-table-column
    v-if="column.type === 'selection' || column.type === 'index'"
    :type="column.type"
    :prop="column.prop"
    :label="t(column.label)"
    :align="column.align ?? DEFAULT_ALIGN"
    :width="column.width ?? DEFAULT_COLUMN_WIDTH"
    :fixed="column.fixed"
  />
  <el-table-column
    v-else-if="column.visible != false"
    sortable="custom"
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
