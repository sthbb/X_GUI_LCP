<script setup>
import { defineProps, defineEmits, ref } from "vue";
import { cloneDeep } from "lodash-es";
import SettingPanels from "./settingpanels";
import XNoSelectActionPanel from "./settingpanels/XNoSelectActionPanel.vue";
import { Utils } from "@lcp/xrenderer";
// import { DG_Z_INDEX } from "../consts.js";

const { Identity } = Utils;
//props
const props = defineProps({
  modelValue: {},
  editMode: {},
  actionSettings: {},
});
//emits
const emits = defineEmits([
  "update:modelValue",
  "ok",
  "updateImmediate",
  "opened",
  "closed",
]);

//当前选中的actionType
const currentActionType = ref();
//当前的配置参数
const currentActionSettings = ref();
//当前actionSettings组件设置面板的引用
const refCurrentActionSettingsPanel = ref();

//打开后
const handleOpened = () => {
  //打开后同步数据
  if (!props.actionSettings) {
    return;
  }
  if (!props.actionSettings.actionType) {
    return;
  }

  const _cp = cloneDeep(props.actionSettings);
  currentActionType.value = _cp.actionType;
  currentActionSettings.value = _cp;

  emits("opened");
};
//关闭后
const handleClosed = () => {
  emits("closed");
};

//actionList(动作列表)
const actionList = ref([
  {
    label: "ajax请求",
    actionType: "ajax",
  },
  // {
  //   label: "广播",
  //   actionType: "broadcast",
  // },
  {
    label: "关闭弹出框",
    actionType: "closeDialog",
  },
  {
    label: "方法调用",
    actionType: "component",
  },
  {
    label: "弹出框",
    actionType: "dialog",
  },
  {
    label: "链接跳转",
    actionType: "link",
  },
  {
    label: "表单重置",
    actionType: "reset",
  },
  // {
  //   label: "自定义脚本",
  //   actionType: "script",
  // },
  {
    label: "表单提交",
    actionType: "submit",
  },
  {
    label: "toast提示框",
    actionType: "toast",
  },
]);

//handleCurrentChange
const handleCurrentChange = (_node, _node_evt) => {
  //console.log(_node, "_node, _node_evt");
  if (!_node?.actionType) {
    console.warn("没有匹配的actionType类型");
    return;
  }
  currentActionSettings.value = {
    actionType: _node.actionType,
    actionId: Identity.newActionId(),
  };
  currentActionType.value = _node.actionType;
};
//handleOk
const handleOk = async () => {
  //存在验证方法
  if (refCurrentActionSettingsPanel?.value?.validateSettings) {
    if (await refCurrentActionSettingsPanel.value.validateSettings()) {
      //验证通过
      emits("ok", currentActionSettings.value);
      return;
    } else {
      //验证未通过
      return;
    }
  } else {
    //不存在验证方法
    emits("ok", currentActionSettings.value);
  }

  //emits("ok", currentActionSettings.value);
  //emits("update:modelValue", false);
};

//立刻更新
const handleUpdateImmediate = () => {
  emits("updateImmediate", currentActionSettings.value);
};

//立刻更新并关闭窗口
const handleUpdateImmediateAndClose = () => {
  emits("ok", currentActionSettings.value);
};

//defaultProps
const defaultProps = {
  children: "children",
  label: "label",
};

// dom滚动事件
const mousewheel = ()=>{
  [...document.querySelectorAll(".el-input__inner"),...document.querySelectorAll(".el-select__input")].forEach(dom=>dom.blur())
}


</script>
<template>
  <el-dialog
    v-if="props.modelValue"
    append-to-body
    destroy-on-close
    :modelValue="props.modelValue"
    @update:modelValue="(val) => emits('update:modelValue', val)"
    title="动作设置"
    width="50%"
    @opened="handleOpened"
    @closed="handleClosed"
    draggable
  >
    <template #default>
      <el-container class="x-events-settings">
        <el-aside width="140px" class="x-events-settings-left">
          <div style="height: 20px"></div>
          <el-tree
            node-key="actionType"
            :current-node-key="currentActionType"
            :data="actionList"
            highlight-current
            :props="defaultProps"
            @current-change="handleCurrentChange"
          />
        </el-aside>
        <el-container>
          <el-main @mousewheel="mousewheel">
            <div class="x-events-details">
              <component
                v-if="currentActionType"
                ref="refCurrentActionSettingsPanel"
                :is="SettingPanels[currentActionType]"
                v-model:actionSettings="currentActionSettings"
                @updateImmediate="handleUpdateImmediate"
                @updateImmediateAndClose="handleUpdateImmediateAndClose"
              ></component>
              <XNoSelectActionPanel v-else />
            </div>
          </el-main>
        </el-container>
      </el-container>
    </template>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="emits('update:modelValue', false)">取消</el-button>
        <el-button type="primary" @click="handleOk"> 确认 </el-button>
      </span>
    </template>
  </el-dialog>
</template>
<style lang="scss" scoped>
//对话框内容高度
$dialog-content-height: 400px;

.x-events-settings {
  border-style: solid;
  border-width: 1px;
  border-color: #cccccc;
  height: $dialog-content-height;
  border-radius: 10px;

  .x-events-settings-left {
    border-right-style: solid;
    border-right-width: 1px;
    border-right-color: #cccccc;
  }

  .x-events-details {
    width: 100%;
    height: 100%;
  }
}
</style>
