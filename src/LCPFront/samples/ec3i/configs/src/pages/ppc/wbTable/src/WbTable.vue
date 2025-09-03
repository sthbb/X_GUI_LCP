<script setup>
import { defineProps, ref, toRef, computed } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";

import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";

const { Api, ServerPagination } = Hooks;
const { request } = Utils;

const props = defineProps(Definition.propsDefinition);
const { FormItemRegister, WidgetRegister } = Registers;
const common = WidgetRegister.registCommon(Definition, props);
const { methods } = common;
//分页模式
const refPageMode = toRef(props, "pageMode");
const refPropCurrentPage = toRef(props, "currentPage");
const refPropPageSize = toRef(props, "pageSize");
const {
  t, //翻译方法
  scopedData,
} = FormItemRegister.registFormItem({}, props);
//设置所有分页参数
const currentPagination = ServerPagination.usePagination(
  refPageMode,
  refPropCurrentPage,
  refPropPageSize,
  scopedData
);
const columnBefore = [
  { prop: "index", label: "tb_menu_index", width: "60", type: "index" },
  { prop: "FAC_ID", label: "Factory No", width: 100 },
  { prop: "MODEL_ID", label: "Model No", width: 90 },
  { prop: "EQP_ID", label: "Equipment No", width: 120 },
];
const columnLast = [
  { prop: "EVENT_TIME", label: "UPDATE_TIME_Label", width: "160" },
];
const getColumns = async () => {
  const { data = {} } = await request({
    method: "get",
    url: "/api/Ppc/GetWbAlarmColumns",
    reqData: {
      eqpType: scopedData.value.eqpType,
      modelId: scopedData.value.modelId,
      eqpId: scopedData.value.eqpId,
      facId: scopedData.value.facId,
    },
  });
  columns.value = [
    ...columnBefore,
    ...(data.List || []).map((m) => {
      return { prop: m.PARA_NAME, label: m.PARA_NAME, width: 155 };
    }),
    ...columnLast,
  ];
};
let columns = ref(getColumns());

//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
const {
  data,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: {
    total: 0,
    records: [],
  },
});
defineExpose({
  ...methods,
  reload() {
    scopedData.value.dateRange = [
      scopedData.value.startTime,
      scopedData.value.endTime,
    ];
    forceRefresh.value();
  },
});
const getData = computed(() => {
  const newData = Array.isArray(data.value) ? data.value : data.value.records;
  return newData.map((v) => {
    return { ...v, key: v.value };
  });
});
</script>
<template>
  <div class="c-crud">
    <div class="c-server-crud">
      <div class="c-table">
        <el-table :data="getData" border stripe>
          <el-table-column
            :type="item.type"
            :prop="item.prop"
            :label="t(item.label)"
            :min-width="item.width"
            align="center"
            header-align="center"
            v-for="item in columns"
          />
        </el-table>
      </div>
      <el-divider />
      <el-pagination
        background
        layout="prev, pager, next,sizes,total"
        v-model:current-page="currentPagination.currentPage"
        v-model:page-size="currentPagination.pageSize"
        :page-sizes="currentPagination.pageSizes"
        :total="data.total ?? 0"
        @size-change="currentPagination.handleSizeChange"
        @current-change="currentPagination.handleCurrentChange"
      />
    </div>
  </div>
</template>
