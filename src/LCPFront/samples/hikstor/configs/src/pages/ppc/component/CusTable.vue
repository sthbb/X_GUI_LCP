<script setup>
import { defineProps, ref, watch } from "vue";
import { PaginationSettings } from "@lcp/xrenderer/hooks/index.js";
import { Registers } from "@lcp/xwidgets";
const { FormItemRegister } = Registers;
const { t } = FormItemRegister.registFormItem({}, {});
const props = defineProps({
  sourceData: {
    type: Object,
    default: {
      columns: [],
      data: [],
      page: {},
    },
  },
});
const emit = defineEmits("pageChange");
let tableData = ref(props.sourceData);
const handleChange = (e, type) => {
  tableData.value = {
    ...tableData.value,
    page: {
      pageSize: type === 2 ? e : tableData.value.page.pageSize,
      pageCurrent: type === 1 ? e : 1,
    },
  };
  emit("pageChange", tableData.value.page);
};
watch(
  () => props.sourceData,
  (newData) => {
    tableData.value = newData;
  },
  { deep: true }
);
</script>
<template>
  <div class="c-crud">
    <el-table :data="tableData.data || []" border stripe>
      <el-table-column
        :type="item.type"
        :prop="item.prop"
        :label="t(item.label)"
        :min-width="item.minWidth"
        align="center"
        header-align="center"
        :fixed="item.fixed"
        v-for="item in tableData.columns || []"
      >
        <template #default="scope">
          <span v-if="item.type">{{scope.$index+1}}</span>
          <span v-if="!item.slotName">{{  scope.row[item.prop] }}</span>
          <span v-else>
            <slot :data="scope.row"></slot>
          </span>
        </template>
      </el-table-column>
    </el-table>
    <el-divider />
    <el-pagination
      background
      layout="prev, pager, next,sizes,total"
      v-model:current-page="tableData.page.pageCurrent"
      v-model:page-size="tableData.page.pageSize"
      :page-sizes="PaginationSettings.DEFAULT_PAGE_SIZES"
      :total="tableData.page.total ?? 0"
      @size-change="
        (e) => {
          handleChange(e, 2);
        }
      "
      @current-change="
        (e) => {
          handleChange(e, 1);
        }
      "
    />
  </div>
</template>
