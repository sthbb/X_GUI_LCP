<script setup>
import { ref, defineProps, defineEmits, computed, watch, toRef } from "vue";
import { useElementSize } from "./utils/useElementSize";
import { propsMap } from "../meta/props.js";
//import { Utils } from "@lcp/xrenderer";
//const { Identity } = Utils;
import XCodeMirror from "./XCodeMirror.vue";
import XPropEditor from "./editors/XPropEditor.vue";
import { Hooks, Utils } from "@lcp/xrenderer";

const { I18n } = Hooks;
const { Expression } = Utils;

const { t } = I18n.useTranslate();
const props = defineProps({
  propSettings: {},
  rootCode: {},
  rootSchema: {},
  currentCode: {},
  currentSchema: {},
});
const emits = defineEmits([
  "update:rootCode",
  "update:rootSchema",
  "update:currentCode",
  "update:currentSchema",
]);

//最大高度
const { height } = useElementSize(".x-props-settings");
const offsetHeight = 70;
const refMaxHeight = computed(() => height.value - offsetHeight);

//当前属性设置
const DEFAULT_SETTINGS = {
  tabs: [],
  areas: [],
};
//当前的schema
const refSchema = toRef(props, "currentSchema");
const settings = ref(DEFAULT_SETTINGS);
watch(
  () => refSchema?.value?.ctype,
  (newVal) => {
    if (newVal === null || newVal === undefined || newVal.trim() === "") {
      settings.value = DEFAULT_SETTINGS;
      return;
    }
    if (propsMap.has(newVal)) {
      settings.value = propsMap.get(newVal);
    } else {
      settings.value = DEFAULT_SETTINGS;
    }
  },
  {
    immediate: true,
    deep: true,
  }
);
const getVisible = computed(() => (data) => {
  return data.visible
    ? Expression.evaluate(data.visible, refSchema.value)
    : true;
});
</script>
<template>
  <div class="x-props-settings">
    <el-tabs type="border-card">
      <el-tab-pane v-for="tab of settings.tabs" :label="tab.label">
        <el-scrollbar :max-height="`${refMaxHeight}px`">
          <el-form
            :model="refSchema"
            label-width="90px"
            size="small"
            label-position="right"
          >
            <template v-for="propInfo of tab.propsList">
              <XPropEditor
                v-if="propInfo.propBind === '*'"
                :propInfo="propInfo"
                :visible="getVisible(propInfo)"
                v-model="refSchema"
              />
              <XPropEditor
                v-else
                :propInfo="propInfo"
                :visible="getVisible(propInfo)"
                v-model="refSchema[propInfo.propBind]"
                @deleteProp="() => delete refSchema[propInfo.propBind]"
              />
            </template>
          </el-form>
        </el-scrollbar>
      </el-tab-pane>
      <el-tab-pane label="JSON">
        <el-scrollbar>
          <div class="x-props-schema-panel">
            <!-- 
              <XCodeMirror
              :width="300"
              :height='refMaxHeight-10'
              :modelValue="props.rootCode"
              @update:modelValue="(v) => emits('update:rootCode', v)"
            /> 
            <div style="height: 5px"></div> -->
            <XCodeMirror
              :height="refMaxHeight"
              :modelValue="props.currentCode"
              @update:modelValue="(v) => emits('update:currentCode', v)"
            />
          </div>
        </el-scrollbar>
      </el-tab-pane>
    </el-tabs>
  </div>
</template>
<style lang="scss" scoped>
.x-props-settings {
  height: 100%;
  overflow: hidden;
}
:deep(.el-tabs) {
  height: 100%;
  .el-tabs__header{
    .el-tabs__item{
      padding:0 14px !important;
    }
  }
  .el-tabs__content {
    height: calc(100% - 69px);
    padding:14px !important;
    .el-tab-pane {
      height: 100%;
    }
  }
}
.x-props-schema-panel {
  :deep(.v-codemirror){
    > div{
      width:100%
    }
  }
}

:deep(.el-form-item__label) {
  font-size: 12px !important;
}
</style>
