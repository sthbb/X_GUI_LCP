import { ref } from "vue";

//组件模拟的假数据

export class WidgetMockData {
  static useTableData(refColumns, rowNumber = 10, mockFill = "数据") {
    //mockData模拟数据
    const mockData = ref([]);
    const _tableData = [];
    for (let index = 0; index < 1; index++) {
      const row = {};
      for (const column of refColumns.value ?? []) {
        if (!column.prop) {
          continue;
        }
        //借助18n填充默认翻译的的key
        row[column.prop] = mockFill;
      }
      _tableData.push(row);
    }
    mockData.value = _tableData;
    return mockData;
  }

  //填充假数据
  static useFillTableData(
    refData,
    refColumns,
    rowNumber = 10,
    mockFill = "数据"
  ) {
    const _tableData = [];
    for (let index = 0; index < rowNumber; index++) {
      const row = {};
      for (const column of refColumns.value ?? []) {
        if (!column.prop) {
          continue;
        }
        //借助18n填充默认翻译的的key
        row[column.prop] = mockFill;
      }
      _tableData.push(row);
    }
    refData.value = _tableData;
  }
}
