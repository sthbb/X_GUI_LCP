<script setup>
import { defineProps, toRef } from "vue";
import { XSchemaNode, Hooks, Scoped } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { XScopedDataTransparentProvider, XScopedDataUseProvider } = Scoped;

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

//获取静态显示模板
const getStaticScheme = (prop) => {
  const scheme = "${" + prop + "}";
  return {
    ctype: "tpl",
    tpl: scheme,
  };
};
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
    :prop="column.prop"
    :label="t(column.label)"
    :align="column.align ?? DEFAULT_ALIGN"
    :type="column.type"
    :width="column.width ?? DEFAULT_COLUMN_WIDTH"
    :fixed="column.fixed"
    show-overflow-tooltip
  >
    <template #default="{ row }">
      <XScopedDataTransparentProvider
        :canAccessSuperData="false"
        :scopedData="row"
        :key="`a_${row.id}`"
      >
        <div v-if="row.isEdit || row.add">
          <XSchemaNode :config="column.edit" />
        </div>
        <div v-else>
          <XSchemaNode
            :config="column.static ?? getStaticScheme(column.prop)"
          />
        </div>
      </XScopedDataTransparentProvider>
    </template>
  </el-table-column>
</template>
