<script setup>
import { defineProps, defineEmits, ref, toRef, computed, watch } from "vue";
import { ElMessage, ElMessageBox } from "element-plus";
import { Plus, Delete, Top, Bottom, Edit } from "@element-plus/icons-vue";
import { cloneDeep } from "lodash-es";
import XActionSettingDialog from "./XActionSettingDialog.vue";
import { Utils } from "@lcp/xrenderer";

const { Identity } = Utils;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {
    default: () => {},
  },
});

//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);

//创建一个actionId
const createActionId = () => {
  return Identity.newActionId();
};

//支持的事件
const supportEvents = computed(() => props.propInfo?.supportEvents ?? []);

//refEvents
const refEvents = ref([]);
//parseSchema2Events
const parseSchema2Events = (_schema) => {
  let result = [];

  //设置actionId
  for (const k in _schema) {
    if (_schema?.[k]?.actions) {
      for (const _action of _schema[k].actions) {
        if (!_action.actionId) {
          _action.actionId = createActionId();
        }
      }
    }

    result.push({
      _key: k,
      _value: cloneDeep(_schema[k]),
    });
  }

  return result;
};

//parseEvents2Schema
const parseEvents2Schema = (_events) => {
  let result = {};
  for (const _evt of _events) {
    result[_evt._key] = _evt._value;
  }
  return result;
};

//观测
watch(
  () => props.modelValue,
  (newVal) => {
    if (!newVal) {
      return;
    }
    refEvents.value = parseSchema2Events(newVal);
  },
  {
    immediate: true,
    deep: true,
  }
);

//删除事件
const handleDeleteEvent = async (_event, _eventIndex) => {
  try {
    await ElMessageBox.confirm("确认要删除事件吗?", "Warning", {
      type: "warning",
    });

    //删除
    refEvents.value.splice(_eventIndex, 1);

    //转换
    const _schema = parseEvents2Schema(refEvents.value);

    //update
    emits("update:modelValue", _schema);
  } catch (err) {
    console.log(err, "err");
  }
};
//删除动作
const handleDeleteAction = async (_action, _actionIndex, _actions) => {
  try {
    await ElMessageBox.confirm("确认要删除动作吗?", "Warning", {
      type: "warning",
    });

    if (!_actions) {
      return;
    }

    //删除
    _actions.splice(_actionIndex, 1);

    //updateModelValue
    updateModelValue();
  } catch (err) {
    console.log(err, "err");
  }
};

//dialog显示
const dialogVisible = ref(false);

//增加events
const handleCommand = (command) => {
  const existed = refEvents.value.find((e) => e._key === command);
  if (existed) {
    return;
  }
  //增加事件
  refEvents.value.push({
    _key: command,
    _value: {
      actions: [],
    },
  });

  //updateModelValue
  updateModelValue();
};

//updateModelValue
const updateModelValue = () => {
  //转换
  const _schema = parseEvents2Schema(refEvents.value);

  //update
  emits("update:modelValue", _schema);
};

//editMode
const editMode = ref(); //undefined | add | update
//actionSettings
const actionSettings = ref();
//currentContextReference 上下文
const currentContextReference = ref();

//新增action
const addAction = (_currentAction) => {
  //没有选择任何action直接返回
  if (_currentAction === null || _currentAction === undefined) {
    return;
  }
  if (!currentContextReference.value?._event?._key) {
    throw new Error("找不到需要添加的event_key");
  }
  if (!currentContextReference.value?._event?._value) {
    throw new Error("找不到需要添加的event_value");
  }
  if (!currentContextReference.value._event._value.actions) {
    currentContextReference.value._event._value.actions = [];
  }
  //深度拷贝
  const _cp = cloneDeep(_currentAction);
  const { actionId } = _cp;
  if (!actionId) {
    _cp.actionId = createActionId();
  }
  //添加
  currentContextReference.value._event._value.actions.push(_cp);
};
//更新action
const updateAction = (_currentAction) => {
  //没有选择任何action直接返回
  if (_currentAction === null || _currentAction === undefined) {
    return;
  }
  //找不到需要修改的_actions
  if (!currentContextReference.value?._actions) {
    throw new Error("找不到需要修改的_actions");
  }
  if (
    currentContextReference.value._actionIndex === null ||
    currentContextReference.value?._actionIndex === undefined
  ) {
    throw new Error("找不到需要替换的_actionIndex");
  }
  //深度拷贝
  const _cp = cloneDeep(_currentAction);
  const { actionId } = _cp;
  if (!actionId) {
    _cp.actionId = createActionId();
  }
  const _index = currentContextReference.value._actionIndex;
  //修改
  currentContextReference.value._actions.splice(_index, 1, _cp);
};

//handleSetEventSettingsClosed
const handleSetEventSettingsClosed = () => {
  editMode.value = undefined;
  currentContextReference.value = undefined;
  actionSettings.value = undefined;
};

//handleSetEventSettings
//设置事件settings
const handleSetEventSettings = (val) => {
  //读取参数进行修改
  console.log(val, "action json 有改动");
  if (editMode.value === "add") {
    //增加action
    addAction(val);
  } else if (editMode.value === "update") {
    //更新action
    updateAction(val);
  } else {
    throw new Error("不支持的操作");
  }
  //关闭窗口
  dialogVisible.value = false;
  //updateModelValue
  updateModelValue();
};

//立刻更新-设置事件settings
const handleUpdateImmediate = (val) => {
  //读取参数进行修改
  console.log(val, "action json 有改动");
  if (editMode.value === "add") {
    //增加action
    addAction(val);
  } else if (editMode.value === "update") {
    //更新action
    updateAction(val);
  } else {
    throw new Error("不支持的操作");
  }
  //updateModelValue
  updateModelValue();
};

//增加action
const handleAddAction = (_event) => {
  //开
  editMode.value = "add";
  currentContextReference.value = { _event };
  actionSettings.value = undefined;
  dialogVisible.value = true;
};
//修改action
const handleEditAction = (_action, _actionIndex, _actions) => {
  //开
  editMode.value = "update";
  currentContextReference.value = { _action, _actionIndex, _actions };
  actionSettings.value = _action;
  dialogVisible.value = true;
};

//上移action
const handleUpAction = (_action, _actionIndex, _actions) => {
  //向上
  const _index = _actionIndex;
  if (_index <= 0) {
    return;
  }
  //交换
  const _index1 = _index;
  const _index2 = _index - 1;
  [_actions[_index1], _actions[_index2]] = [
    _actions[_index2],
    _actions[_index1],
  ];
  //updateModelValue
  updateModelValue();
};
//下移action
const handleDownAction = (_action, _actionIndex, _actions) => {
  //向下
  const _index = _actionIndex;
  if (_index >= _actions.length - 1) {
    return;
  }
  //交换
  const _index1 = _index;
  const _index2 = _index + 1;
  [_actions[_index1], _actions[_index2]] = [
    _actions[_index2],
    _actions[_index1],
  ];
  //updateModelValue
  updateModelValue();
};
</script>
<template>
  <div class="x-events-bind">
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <el-dropdown @command="handleCommand">
            <el-button :link="true" :icon="Plus"> 事件绑定 </el-button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item
                  :style="{ width: '80px' }"
                  :key="_evt"
                  :command="_evt"
                  :disabled="refEvents.map((e) => e._key).includes(_evt)"
                  v-for="_evt of supportEvents"
                >
                  {{ _evt }}
                </el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
      </template>
      <template #default>
        <el-card
          class="box-card"
          v-for="(_event, _eventIndex) of refEvents"
          :key="`event_${_event._key}`"
        >
          <template #header>
            <div class="card-header">
              <el-button
                :link="true"
                :icon="Plus"
                @click="handleAddAction(_event)"
              >
                {{ _event._key }}
              </el-button>
              <el-button
                :link="true"
                :icon="Delete"
                @click="handleDeleteEvent(_event, _eventIndex)"
              ></el-button>
            </div>
          </template>
          <template #default>
            <div
              v-for="(_action, _actionIndex) of _event?._value?.actions ?? []"
              :key="`action_${_event._key}_${_action.actionType}_${_action.actionId}`"
            >
              <div class="action-item">
                <span>{{ _action.actionType }}</span>
                <span>
                  <el-button
                    :link="true"
                    :icon="Top"
                    @click="
                      handleUpAction(
                        _action,
                        _actionIndex,
                        _event?._value?.actions
                      )
                    "
                  >
                  </el-button>
                  <el-button
                    :link="true"
                    :icon="Bottom"
                    @click="
                      handleDownAction(
                        _action,
                        _actionIndex,
                        _event?._value?.actions
                      )
                    "
                  ></el-button>
                  <el-button
                    :link="true"
                    :icon="Edit"
                    @click="
                      handleEditAction(
                        _action,
                        _actionIndex,
                        _event?._value?.actions
                      )
                    "
                  >
                  </el-button>
                  <el-button
                    :link="true"
                    :icon="Delete"
                    @click="
                      handleDeleteAction(
                        _action,
                        _actionIndex,
                        _event?._value?.actions
                      )
                    "
                  ></el-button>
                </span>
              </div>
            </div>
          </template>
        </el-card>
      </template>
    </el-card>
    <XActionSettingDialog
      v-if="dialogVisible"
      v-model="dialogVisible"
      :editMode="editMode"
      :actionSettings="actionSettings"
      @ok="handleSetEventSettings"
      @updateImmediate="handleUpdateImmediate"
      @closed="handleSetEventSettingsClosed"
    />
  </div>
</template>
<style scoped>
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.action-item {
  margin-bottom: 18px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
</style>
