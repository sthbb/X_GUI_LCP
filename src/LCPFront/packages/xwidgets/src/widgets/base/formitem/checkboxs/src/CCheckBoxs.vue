<script setup>
import { toRef, defineProps, ref, watch, onMounted, defineExpose } from "vue";
import { Hooks } from "@lcp/xrenderer";

import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { chunk } from "lodash-es";

const { SelectOptions, XEvtContext, Api } = Hooks;

//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndKey,
  dndProp,
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  refLabelWidth,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
  methods,
} = FormItemRegister.registFormItem(Definition, props);

//全选/不选
const refCheckAll = toRef(props, "checkAll");

//按钮模式
const refOptionType = toRef(props, "optionType");

//显示文本的字段
const refLabelField = toRef(props, "labelField");
//显示值的字段
const refValueField = toRef(props, "valueField");

//显示列数
const refColumnsCount = toRef(props, "columnsCount");

//属性中的PropOptions
const refPropOptions = ref(props.options);
//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
// 配置数据源
const {
  data,
  loading,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [], //此处配置的是defaultValue的默认值,defaultValue也可在dataSource的JSON中做配置
  refVisible
});
// let { data = [] } =
//   (Object.keys(refDataSource.value).length > 0 &&
//     Api.useApi(refDataSource, scopedData, {})) ||
//   {};
// const data = ref({});
//复选框的最终选项
const options = SelectOptions.useSelectOptions(
  refLabelField,
  refValueField,
  refPropOptions,
  data,
  // null,
  scopedData, //此处是因为options更新之后要判断组件的value是否还合法,所以需要scopedData
  refName //此处是因为options更新之后要判断组件的value是否还合法,所以需要refName
);

const getIsCheckAll = () => {
  const newValue =
    (props.joinValues && scopedData.value[refName.value]
      ? scopedData.value[refName.value].split(",")
      : scopedData.value[refName.value]) || [];
  return refPropOptions.value.length === newValue.length;
};

const getCurrentValue = () => {
  return props.joinValues && scopedData.value[refName.value]
    ? scopedData.value[refName.value].split(",")
    : scopedData.value[refName.value];
};

//全选/不选 按钮改变事件
const handleCheckAllChange = (val) => {
  //将复选框中的所有value值重新组合成新的数组
  const allValues = val ? refPropOptions.value.map((v) => v.value) : [];
  scopedData.value[refName.value] = props.joinValues
    ? allValues.join(",")
    : allValues;
};
const handleCheckChange = (val) => {
  scopedData.value[refName.value] = props.joinValues ? val.join(",") : val;
};
const refOptions = ref([]);
// watch(
//   () => data,
//   (newVal) => {
//     debugger;
//     refPropOptions.value = SelectOptions.useSelectOptions(
//       refLabelField,
//       refValueField,
//       refPropOptions,
//       newVal,
//       scopedData, //此处是因为options更新之后要判断组件的value是否还合法,所以需要scopedData
//       refName, //此处是因为options更新之后要判断组件的value是否还合法,所以需要refName
//       ref(true) //是否多选
//     );
//     // refPropOptions.value = newVal;
//   },
//   {
//     deep: true,
//   }
// );
watch(
  refPropOptions,
  (newVal) => {
    if (refColumnsCount.value > 0) {
      //需要多行显示复选框
      refOptions.value = chunk(newVal, refColumnsCount.value);
    } else {
      refOptions.value = newVal;
    }
  },
  {
    deep: true,
  }
);
onMounted(() => {
  refOptions.value = refPropOptions.value;
  if (refColumnsCount.value > 0) {
    //需要多行显示复选框
    refOptions.value = chunk(refOptions.value, refColumnsCount.value);
  }
});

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
    //触发点击事件
    const evt = XEvtContext.useEvtContext({
      event: newVal,
      data: {},
    });
    changeHandler.value.handle(evt);
  },
  {
    immediate: false,
  }
);
watch(
  options,
  (newVal, oldVal) => {
    if (refColumnsCount.value > 0) {
      //需要多行显示复选框
      refOptions.value = chunk(newVal, refColumnsCount.value);
    } else {
      refOptions.value = newVal;
    }
  },
  {
    immediate: true,
    deep: true,
  }
);
const reload = async () => {
  //强制刷新
  forceRefresh.value();
  await p;
  return cloneDeep(data.value);
};
defineExpose({
  ...methods,
  /**
   * 重新加载
   */
  reload,
  getOptions() {
    return cloneDeep(refOptions.value);
  },
});
</script>

<template>
  <el-form-item
    :prop="refName"
    :label="t(refLabel)"
    :rules="refRules"
    v-show="refVisible"
    :labelWidth="refLabelWidth"
    :class="[
      'c-checkbox',
      'dnd-widget',
      'dnd-common',
      { 'block-box': !props.inline,'m-b-0':!refIsFormItem },
      refClassName,
    ]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
  >
    <el-checkbox
      :class="{ 'm-r-30': props.inline }"
      v-if="refCheckAll"
      :model-value="getIsCheckAll()"
      @change="handleCheckAllChange"
      >全选/不选</el-checkbox
    >
    <el-checkbox-group
      :model-value="getCurrentValue()"
      @change="handleCheckChange"
    >
      <div
        v-if="refOptionType === 'default'"
        :class="props.inline ? '' : 'vertical-align'"
      >
        <!-- 多行显示 -->
        <template v-if="refColumnsCount > 0">
          <!-- <div>
            <el-checkbox v-show="refCheckAll" :model-value="getIsCheckAll()" @change="handleCheckAllChange"
              >全选/不选2</el-checkbox
            >
          </div> -->

          <div :key="i" v-for="(i, index) in refOptions.length">
            <div class="main-box">
              <div
                v-for="(item, keys) in refOptions[index]"
                :key="keys"
                class="sub-box"
              >
                <el-checkbox :key="keys" :label="item[refValueField]">{{
                  t(item[refLabelField])
                }}</el-checkbox>
              </div>
            </div>
          </div>
        </template>
        <!-- 一行显示所有 -->
        <template v-else>
          <!-- <el-checkbox v-if="refCheckAll" :model-value="getIsCheckAll()" @change="handleCheckAllChange"
            >全选/不选1</el-checkbox
          > -->
          <el-checkbox
            v-for="(item, index) in refOptions"
            :key="index"
            :label="item[refValueField]"
            :disabled="item.disabled || refDisabled"
            >{{ t(item[refLabelField]) }}</el-checkbox
          >
        </template>
      </div>
      <!-- 按钮模式 -->
      <div
        v-if="refOptionType === 'button'"
        :class="props.inline ? '' : 'vertical-align'"
      >
        <!-- <el-checkbox-button v-show="refCheckAll" :model-value="getIsCheckAll()"  @change="handleCheckAllChange"
          >全选/不选3</el-checkbox-button
        > -->
        <el-checkbox-button
          v-for="(item, index) in refOptions"
          :key="index"
          :label="item[refValueField]"
          >{{ t(item[refLabelField]) }}</el-checkbox-button
        >
      </div>
    </el-checkbox-group>
  </el-form-item>
</template>
