<script setup>
import { defineProps, toRef, ref, watch, onMounted } from "vue";
import { Definition } from "../Definition.js";
import { FormItemRegister } from "@/registers";
import { Hooks } from "@lcp/xrenderer";
import { chunk, cloneDeep } from "lodash-es";

const { SelectOptions, XEvtContext, Api } = Hooks;
const props = defineProps(Definition.propsDefinition);

//注册组件
const {
  dndKey,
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
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const refPropOptions = ref(props.options);
const refOptions = ref([]);
const refOptionType = toRef(props, "optionType");

//显示列数
const refColumnsCount = toRef(props, "columnsCount");
//显示文本的字段
const refLabelField = toRef(props, "labelField");
//显示值的字段
const refValueField = toRef(props, "valueField");

//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
// let {
//   data = [],
//   methods: { forceRefresh },
// } =
//   (Object.keys(refDataSource.value).length > 0 &&
//     Api.useApi(refDataSource, scopedData, {})) ||
//   {};
const {
  data,
  p,
  methods: { forceRefresh },
} = Api.useApi(refDataSource, scopedData, {
  defaultDefaultValue: [],
  refVisible
});
//复选框的最终选项
const options = SelectOptions.useSelectOptions(
  refLabelField,
  refValueField,
  refPropOptions,
  data,
  scopedData, //此处是因为options更新之后要判断组件的value是否还合法,所以需要scopedData
  refName //此处是因为options更新之后要判断组件的value是否还合法,所以需要refName
);
// watch(data, (newVal) => {
//   refPropOptions.value = newVal.options;
// });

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
  if (refColumnsCount.value > 0) {
    //需要多行显示复选框
    refOptions.value = chunk(refPropOptions.value, refColumnsCount.value);
  } else {
    refOptions.value = refPropOptions.value;
  }
});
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
  getOptions() {
    return cloneDeep(refOptions.value);
  },
});
</script>

<template>
  <el-form-item
    v-show="refVisible"
    :prop="refName"
    :rules="refRules"
    :label="t(refLabel)"
    :class="[
      'c-radio',
      'dnd-widget',
      'dnd-common',
      refClassName,
      { 'block-box': !props.inline,'m-b-0':!refIsFormItem },
    ]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :labelWidth="refLabelWidth"
  >
    <!-- <span class="c-radio-label">{{ t(refLabel) }}</span> -->

    <el-radio-group
      v-model="scopedData[refName]"
      :class="props.inline ? '' : 'vertical-align'"
    >
      <template v-if="refOptionType == 'default'">
        <!-- 多行显示 -->
        <template v-if="refColumnsCount > 0">
          <div :key="index" v-for="(i, index) in refOptions.length">
            <div class="main-box">
              <div
                v-for="(item, keys) in refOptions[index]"
                :key="keys"
                class="sub-box"
              >
                <el-radio
                  :label="item[refValueField]"
                  :disabled="refDisabled"
                  :size="props.size"
                  >{{ t(item[refLabelField]) }}</el-radio
                >
              </div>
            </div>
          </div>
        </template>
        <!-- 一行显示所有 -->
        <template v-else>
          <el-radio
            v-for="(item, index) in refOptions"
            :key="index"
            :label="item[refValueField]"
            :disabled="refDisabled"
            :size="props.size"
            >{{ t(item[refLabelField]) }}</el-radio
          >
        </template>
      </template>
      <template v-if="refOptionType == 'button'">
        <el-radio-button
          :disabled="refDisabled"
          v-for="(item, index) in refOptions"
          :key="index"
          :label="item[refValueField]"
          :size="props.size"
          >{{ t(item[refLabelField]) }}</el-radio-button
        >
      </template>
    </el-radio-group>
  </el-form-item>
</template>
