<script setup>
import { defineProps, toRef, onMounted, watch, ref, computed } from "vue";
import { Hooks, Common } from "@lcp/xrenderer";
import { cloneDeep } from "lodash-es";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { Api, SelectOptions, XEvtContext } = Hooks;
const { Identity } = Common;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  t, //翻译方法
  Expr: { evaluateScopedData },
  refDisabled,
  refVisible,
  scopedData,
  refClassName,
  refName,
  refLabel,
  refLabelWidth,
  refWidth,
  refRules,
  refReadonly,
  refIsFormItem,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

//是否可清空
const refClearable = toRef(props, "clearable");

//显示文本的字段
const _refLabelField = toRef(props, "labelField");
const refSubField = toRef(props, "subField");
const refLabelField = computed(() =>
  _refLabelField.value?.startsWith("${")
    ? evaluateScopedData(_refLabelField.value)
    : _refLabelField.value
);
//显示值的字段
const _refValueField = toRef(props, "valueField");
const refValueField = computed(() =>
  _refValueField.value?.startsWith("${")
    ? evaluateScopedData(_refValueField.value)
    : _refValueField.value
);

//属性中的PropOptions
const refPropOptions = toRef(props, "options");
//是否多选
const refMultiple = toRef(props, "multiple");
//占位文本
const refPlaceholder = toRef(props, "placeholder");

//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
const {
  data,
  p,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [], //此处配置的是defaultValue的默认值,defaultValue也可在dataSource的JSON中做配置
  refVisible
});

//下拉框的最终选项
const options = SelectOptions.useSelectOptions(
  refLabelField,
  refValueField,
  refPropOptions,
  data,
  scopedData, //此处是因为options更新之后要判断组件的value是否还合法,所以需要scopedData
  refName, //此处是因为options更新之后要判断组件的value是否还合法,所以需要refName
  refMultiple //是否多选
);

//onChange事件的处理
onMounted(() => {
  if (props.triggerChangeOnMounted) {
    //触发点击事件
    const evt = XEvtContext.useEvtContext({
      event: scopedData.value[refName.value],
      data: {},
    });
    changeHandler.value.handle(evt);
  }
});

watch(
  () => scopedData.value[refName.value],
  (newVal, oldVal) => {
    console.log(oldVal, "oldVal");
    //触发点击事件
    const evt = XEvtContext.useEvtContext({
      event: newVal,
      data: {},
    });
    changeHandler.value.handle(evt);
    getOtherFiled();
  },
  {
    immediate: false,
  }
);

// 将下拉框中其他数据传到作用域中
const getOtherFiled = () => {
  if (!props.scopedDataField) {
    return;
  }
  const otherFileds = props.scopedDataField.split(",");
  const currentData = options.value.find(
    (option) => option[refValueField.value] === scopedData.value[refName.value]
  );
  if (Object.keys(currentData).length === 0) {
    return;
  }
  otherFileds.forEach((otherFiled) => {
    scopedData.value[otherFiled] = currentData[otherFiled];
  });
  console.log(scopedData, "scopedDatascopedDatascopedData");
};
const reload = async () => {
  //强制刷新
  forceRefresh.value();
  await p;
  return cloneDeep(data);
};
defineExpose({
  ...methods,
  /**
   * 重新加载
   */
  reload,
  /**
   * 获取映射的数据
   * indexField：索引字段  indexValue：索引数据   targetField：需要查找的目标字段
   */
  getMapingData(val) {
    const { args } = val;
    let tempVal = options.value.find(
      (e) => e[args.indexField] == args.indexValue
    );
    scopedData.value[refName.value] = tempVal[args.targetField];
  },
  /**
   * 设置Option选项
   */
  setOptions({ args }) {
    const { opts } = args;
    options.value = opts ?? [];
    SelectOptions.checkOptionsAndValue(
      refName,
      refValueField,
      options,
      scopedData,
      refMultiple
    );
  },
  getOptions() {
    return cloneDeep(options.value);
  },
});
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    v-show="refVisible"
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
  >
    <el-select
      filterable
      :loading="loading"
      :clearable="refClearable"
      :disabled="refDisabled"
      :readonly="refReadonly"
      :multiple="refMultiple"
      v-model="scopedData[refName]"
      :class="['c-select', className]"
      :placeholder="t(refPlaceholder)"
      popperClass="c-select-pop-custom"
      :style="{ width: refWidth }"
    >
      <el-option
        v-for="(item, oindex) in options"
        :key="`opt_${oindex}_${item[refLabelField]}_${item[refValueField]}`"
        :label="t(item[refLabelField])"
        :value="item[refValueField]"
        :disabled="
          Object.keys(item).includes('disabled') &&
          (item.disabled?.startsWith('${')
            ? evaluateScopedData(item.disabled)
            : item.disabled)
        "
      >
        <template v-if="props.custom">
          <span class="label">{{
            item[refLabelField] || item[refValueField]
          }}</span>
          <span :class="['label-right', { tag: props.tag }]">
            {{ item[refSubField] }}
          </span>
        </template>
      </el-option>
    </el-select>
  </el-form-item>
</template>
