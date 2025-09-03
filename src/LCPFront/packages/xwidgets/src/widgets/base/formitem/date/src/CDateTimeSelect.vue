<script setup>
import { defineProps, toRef, ref, computed, onMounted, watch } from "vue";
import { FormItemRegister } from "@/registers";
import { Utils } from "@lcp/xrenderer";
import { Definition } from "../Definition.js";
import moment from "moment";

const { Expression } = Utils;
//属性定义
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
  refClassName,
  refIsFormItem,
  methods,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const refDateMode = toRef(props, "dateMode");
//显示在输入框中的格式
const refFormat = toRef(props, "format");
//绑定值的格式
const refValueFormat = toRef(props, "valueFormat");
//快捷选项
let refShortcuts = ref([]);
//默认时间范围
if (props.rangeDays) {
  const now = moment().format(props.format);
  const last = moment().subtract(props.rangeDays, "days").format(props.format);
  scopedData.value[refName.value] = [last, now];
}

if (props.shortcuts) {
  try {
    //将字符串数组转化为数组
    const tempShortcuts = eval(props.shortcuts);
    refShortcuts.value = Array.isArray(tempShortcuts)
      ? tempShortcuts.map((item) => {
          return {
            ...item,
            value: item.value.map((x) =>
              moment(Expression.evaluate(x)).format(props.format)
            ),
          };
        })
      : [];
  } catch {}
}
defineExpose({
  ...methods,
});
</script>

<template>
  <el-form-item
    :label="t(refLabel)"
    v-show="refVisible"
    :class="['dnd-widget', 'dnd-common', refClassName,{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    :prop="refName"
    :rules="refRules"
    :labelWidth="labelWidth"
  >
    <el-date-picker
      v-model="scopedData[refName]"
      :type="refDateMode"
      :range-separator="t('tg_till')"
      :start-placeholder="t('tb_menu_startdate')"
      :end-placeholder="t('tb_menu_enddate')"
      :format="refFormat"
      :value-format="refValueFormat"
      :clearable="clearable"
      :shortcuts="refShortcuts"
      :disabled="disabled"
    >
    </el-date-picker>
  </el-form-item>
</template>
