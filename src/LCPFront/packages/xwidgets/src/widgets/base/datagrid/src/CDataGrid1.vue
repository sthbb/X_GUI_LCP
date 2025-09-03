<script setup>
import { defineProps, toRef } from "vue";
import { Hooks } from "@lcp/xrenderer";
const props = defineProps({
  columns: {
    type: Array,
  },
  dataSource: {
    type: Object,
  },
});
const { Api, Theme, I18n } = Hooks;

//数据源
const refDataSource = toRef(props, "dataSource");
const { data } = Api.useApi(refDataSource);

//列
const refColumns = toRef(props, "columns");

const mode = Theme.useTheme();
const lang = I18n.useCurrentLang();
const { t } = I18n.useTranslate();
</script>
<template>
  <div class="c-datagrid">
    <div>
      {{ mode }}
    </div>
    <div>
      {{ lang }}
    </div>
    <div>
      {{ t("test") }}
    </div>
    <div>
      <el-select></el-select>
    </div>
    <div>
      <vxe-table
        border
        show-header-overflow
        show-overflow
        :row-config="{ isHover: true }"
        :data="data"
      >
        <vxe-column type="seq" title="序号" width="60"></vxe-column>
        <vxe-column field="name" title="Name"></vxe-column>
        <vxe-column field="sex" title="Sex"></vxe-column>
        <vxe-column field="age" title="Age"></vxe-column>
        <vxe-column field="address" title="Address"></vxe-column>
      </vxe-table>
    </div>
  </div>
</template>
