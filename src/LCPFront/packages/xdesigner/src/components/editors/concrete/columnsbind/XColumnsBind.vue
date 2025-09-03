<script setup>
import { ref, defineProps, defineEmits, watch } from "vue";
import XI18NInput from "../XI18NInput.vue";
import { Utils } from "@lcp/xrenderer";
import { Plus, Minus, Top, Bottom, Delete } from "@element-plus/icons-vue";
//import { DG_Z_INDEX } from "../consts.js";

const { Identity } = Utils;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});

//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);

//显示框
const dialogVisible = ref(false);
//绑定的数据
const refData = ref([]);

// watch(
//   () => props.modelValue,
//   (newVal) => {
//     if (!newVal) {
//       return;
//     }
//     //这里深拷贝z这样在调整过程中不会影响外部的属性设定
//     const _cp = cloneDeep(newVal);
//     //这里可以将数据做一个转换
//     refData.value = _cp;
//   },
//   {
//     immediate: true,
//     deep: true,
//   }
// );

//table->schema
const parseTableData2SchemaData = (tableData) => {
  const parse = (_d) => {
    let _r = {};
    if (!_d) {
      //返回空对象
      return _r;
    }

    const { label, prop, sort, ...rest } = _d;
    _r.label = label;
    _r.prop = prop;

    //这里要做个判断
    if (sort === "operation") {
      _r.ctype = "c-column-operation";
    } else {
      _r.ctype = "c-column";
    }

    //正向转换
    if (sort === "index") {
      _r.type = "index";
    } else if (sort === "single") {
      _r.type = "single";
    } else if (sort === "selection") {
      _r.type = "selection";
    } else if (sort === "text") {
      //空处理
    }
    //设置其他属性
    Object.assign(_r, rest);

    //若无render则设置render为空数组
    if (_r.ctype === "c-column-operation" && !_r.render) {
      _r.render = [];
    }
    //若无dndKey属性则需要设置dndKey属性
    if (_r.dndKey) {
      _r.dndKey = Identity.newDndKey();
    }

    return _r;
  };
  let result = [];
  for (const _data of tableData ?? []) {
    result.push(parse(_data));
  }
  return result;
};
//schema->table
const parseSchemaData2TableData = (schemaData) => {
  const parse = (_d) => {
    let _r = {};
    if (!_d) {
      //返回空对象
      return _r;
    }

    const { label, prop, ctype, type, ...rest } = _d;
    _r.label = label;
    _r.prop = prop;

    //反向转换
    if (ctype === "c-column-operation" || rest.render) {
      _r.sort = "operation";
    } else {
      if (type === "index") {
        _r.sort = "index";
      } else if (type === "single") {
        _r.sort = "single";
      } else if (type === "selection") {
        _r.sort = "selection";
      } else {
        _r.sort = "text";
      }
    }
    //设置其他属性
    Object.assign(_r, rest);
    return _r;
  };
  let result = [];
  for (const _data of schemaData ?? []) {
    result.push(parse(_data));
  }
  return result;
};

//保存数据
const handleSaveData = () => {
  //这里可以做数据转换
  const _newSchema = parseTableData2SchemaData(refData.value);
  //update2schema
  emits("update:modelValue", _newSchema);
  //将数据转换回
  dialogVisible.value = false;
};

//返回默认需要添加的列
const getDefault2AddColumn = () => {
  return {
    label: "",
    prop: "",
    sort: "text",
    //ctype: "c-column",
  };
};

//删除宽度
const handleDeleteWidth = (scope) => {
  delete scope.row.width;
};
//删除固定列
const handleDeleteFixed = (scope) => {
  delete scope.row.fixed;
};
//删除固定列
const handleDeleteAlign = (scope) => {
  delete scope.row.align;
};
//新增
const handleAdd = () => {
  refData.value.push(getDefault2AddColumn());
};

//在后面插入列
const handleInsertRowAfter = (scope) => {
  //下方插入列
  const _index = scope.$index;
  refData.value.splice(_index + 1, 0, getDefault2AddColumn());
};
//删除该列
const handleDeleteRow = (scope) => {
  //删除
  const _index = scope.$index;
  refData.value.splice(_index, 1);
};

//向上
const handleUpRow = (scope) => {
  //向上
  const _index = scope.$index;
  if (_index <= 0) {
    return;
  }
  //交换
  const _index1 = _index;
  const _index2 = _index - 1;
  [refData.value[_index1], refData.value[_index2]] = [
    refData.value[_index2],
    refData.value[_index1],
  ];
};

//向下
const handleDownRow = (scope) => {
  //向下
  const _index = scope.$index;
  if (_index >= refData.value.length - 1) {
    return;
  }
  //交换
  const _index1 = _index;
  const _index2 = _index + 1;
  [refData.value[_index1], refData.value[_index2]] = [
    refData.value[_index2],
    refData.value[_index1],
  ];
};

//打开后
const handleOpened = () => {
  //这里深拷贝z这样在调整过程中不会影响外部的属性设定
  //列表数据
  const _newTableData = parseSchemaData2TableData(props.modelValue);
  //这里可以将数据做一个转换
  refData.value = _newTableData;
};
//关闭后
const handleClosed = () => {
  refData.value = [];
};
</script>
<template>
  <div>
    <el-form-item :label="props.propInfo.propLabel">
      <el-button @click="dialogVisible = true">
        点击配置
      </el-button></el-form-item
    >

    <el-dialog
      v-model="dialogVisible"
      v-if="dialogVisible"
      title="列设置"
      append-to-body
      destroy-on-close
      @opened="handleOpened"
      @closed="handleClosed"
      draggable
    >
      <template #default>
        <el-table :data="refData" border style="width: 100%">
          <el-table-column label="标题">
            <template #default="scope">
              <XI18NInput v-model="scope.row.label"></XI18NInput>
            </template>
          </el-table-column>
          <el-table-column label="绑定字段名">
            <template #default="scope">
              <el-input v-model="scope.row.prop"></el-input>
            </template>
          </el-table-column>
          <el-table-column label="列宽">
            <template #default="scope">
              <el-input v-model="scope.row.width">
                <template #append>
                  <el-button :icon="Delete" @click="handleDeleteWidth(scope)" />
                </template>
              </el-input>
            </template>
          </el-table-column>
          <el-table-column label="固定列">
            <template #default="scope">
              <el-select
                v-model="scope.row.fixed"
                :clearable="true"
                @clear="handleDeleteFixed(scope)"
              >
                <el-option label="固定" :value="true" />
                <el-option label="左侧" value="left" />
                <el-option label="右侧" value="right" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column label="对齐方式">
            <template #default="scope">
              <el-select
                v-model="scope.row.align"
                :clearable="true"
                @clear="handleDeleteAlign(scope)"
              >
                <el-option label="居中" value="center" />
                <el-option label="左侧" value="left" />
                <el-option label="右侧" value="right" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column label="类型">
            <template #default="scope">
              <el-select v-model="scope.row.sort">
                <el-option label="文本" value="text" />
                <el-option label="操作" value="operation" />
                <el-option label="序号" value="index" />
                <el-option label="单选" value="single" />
                <el-option label="多选" value="selection" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200px" align="center">
            <template #default="scope">
              <el-button
                type="primary"
                :icon="Plus"
                circle
                @click="handleInsertRowAfter(scope)"
              />
              <el-button
                type="primary"
                :icon="Minus"
                circle
                @click="handleDeleteRow(scope)"
              />
              <el-button
                type="primary"
                :icon="Top"
                circle
                @click="handleUpRow(scope)"
              />
              <el-button
                type="primary"
                :icon="Bottom"
                circle
                @click="handleDownRow(scope)"
              />
            </template>
          </el-table-column>
        </el-table>
        <el-divider />
        <el-button @click="handleAdd"> 新增 </el-button>
      </template>

      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleSaveData"> 确认 </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
