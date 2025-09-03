<script setup>
import {
  defineProps,
  defineEmits,
  computed,
  onMounted,
  defineExpose,
  ref,
} from "vue";
// import XActionSettingsItem from "../../layout/XActionSettingsItem.vue";
import XArgsCodeSettings from "./XArgsCodeSettings.vue";
import XDataCodeSettings from "./XDataCodeSettings.vue";
//import XOutputVar from "./XOutputVar.vue";
import { DesignerContext } from "../../../../../../hooks/index.js";
import { propsMap } from "../../../../../../../meta/props.js";
import { notify } from "../../../../consts.js";
import { cloneDeep } from "lodash-es";

const props = defineProps({
  modelValue: {},
});
const emits = defineEmits(["update:modelValue"]);

//form
const form = ref({});

onMounted(() => {
  const _form = cloneDeep(props.modelValue);
  _form.data = JSON.stringify(_form.data, null, 2);
  _form.args = JSON.stringify(_form.args, null, 2);
  form.value = {
    componentId: _form.componentId,
    methodName: _form.methodName,
    dataMergeMode: _form.dataMergeMode,
    data: _form.data,
    args: _form.args,
    // outputVar: _form.outputVar,
  };
});

const { idList } = DesignerContext.useContext();
const currentSelectMethodList = computed(() => {
  if (form.value.componentId) {
    const _idctype = idList.value.find(
      (ic) => ic._id === form.value.componentId
    );
    if (_idctype && _idctype._ctype) {
      if (propsMap.has(_idctype._ctype)) {
        const _meta = propsMap.get(_idctype._ctype);
        return _meta?.methods ?? [];
      }
    }
  }
  return [];
});

//导出函数
defineExpose({
  async tryCommitForm() {
    let _data = undefined;
    if (form.value.data !== undefined) {
      try {
        _data = JSON.parse(form.value.data);
      } catch (err) {
        notify("data 不是合法的json格式");
        return false;
      }
    }
    let _args = undefined;
    if (form.value.args !== undefined) {
      try {
        _args = JSON.parse(form.value.args);
      } catch (err) {
        notify("_args 不是合法的json格式");
        return false;
      }
    }

    //构建新form
    const _newForm = {
      ...form.value,
      data: _data,
      args: _args,
    };

    //这里已经改变值了
    for (let _k in _newForm) {
      props.modelValue[_k] = _newForm[_k];
    }

    //删除undefined字段
    if (props.modelValue.data === undefined) {
      delete props.modelValue.data;
    }
    if (props.modelValue.args === undefined) {
      delete props.modelValue.args;
    }

    //console.log(_newForm, "_newForm");
    emits("update:modelValue", props.modelValue);
    return true;
  },
});
</script>

<template>
  <el-form :model="form" label-width="120px">
    <el-form-item label="目标组件id">
      <el-select filterable allow-create clearable v-model="form.componentId">
        <el-option
          v-for="item in idList"
          :key="`_xcf_idselect_option_${item._id}`"
          :label="item._id"
          :value="item._id"
        />
      </el-select>
    </el-form-item>
    <el-form-item label="目标组件方法">
      <el-select filterable allow-create clearable v-model="form.methodName">
        <el-option
          v-for="item in currentSelectMethodList"
          :key="`_xcf_methodselect_option_${item._name}`"
          :label="item._name"
          :value="item._name"
        />
      </el-select>
    </el-form-item>
    <el-form-item label="数据">
      <XDataCodeSettings
        v-model:dataMergeMode="form.dataMergeMode"
        v-model="form.data"
      />
    </el-form-item>
    <el-form-item label="参数">
      <XArgsCodeSettings v-model="form.args" />
    </el-form-item>
    <!-- 
    <el-form-item label="输出变量">
      <XOutputVar v-model="form.outputVar" />
    </el-form-item> 
    -->
  </el-form>
</template>
