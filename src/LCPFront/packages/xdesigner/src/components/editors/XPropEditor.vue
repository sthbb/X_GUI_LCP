<script setup>
import { defineProps, defineEmits } from "vue";
import XNotFound from "./concrete/XNotFound.vue";
import XIdBind from "./concrete/XIdBind.vue";
import XSimpleText from "./concrete/XSimpleText.vue";
import XApiBind from "./concrete/XApiBind.vue";
import { XColumnsBind } from "./concrete/columnsbind/index.js";
import XI18NBind from "./concrete/XI18NBind.vue";
import { XEventsBind } from "./concrete/eventsbind/index.js";
import { XIconBind } from "./concrete/XIconBind/index.js";
import XBooleanSwitch from "./concrete/XBooleanSwitch.vue";
import XNumberText from "./concrete/XNumberText.vue";
import XFlexSetting from "./concrete/XFlexSetting.vue";
import XOptionBind from "./concrete/XOptionBind.vue";
import XSimpleSelect from "./concrete/XSimpleSelect.vue";
import XNumberUnit from "./concrete/XNumberUnit.vue";
import XSimpleTags from "./concrete/XSimpleTags.vue";
import XDataBind from "./concrete/XDataBind.vue";
import XActionBind from "./concrete/XActionBind.vue";
import XGridSetting from "./concrete/XGridSetting.vue";
import XTimeSelect from "./concrete/XTimeSelect.vue";
import XDragList from "./concrete/XDragList.vue";
import XEChartOption from "./concrete/XEChartOption.vue";
import XRawEChartOption from "./concrete/XRawEChartOption.vue";
import XStyleBind from "./concrete/XStyleBind.vue";
import XOptionSetting from "./concrete/XOptionSetting.vue";
import XRulesSetting from "./concrete/XRulesSetting.vue";
import XBackground from "./concrete/styleSetting/XBackground.vue";
import XBorderRadius from "./concrete/styleSetting/XBorderRadius.vue";
import XFilterColor from "./concrete/styleSetting/XFilterColor.vue";
import XBorderSetting from "./concrete/styleSetting/XBorderSetting.vue";
import XMargins from "./concrete/styleSetting/XMargins.vue";
import XShadow from "./concrete/styleSetting/XShadow.vue";
import XTimeline from "./concrete/XTimeline.vue";
import XSimpleSelectV2 from "./concrete/XSimpleSelectV2.vue";

import XEChartOptionXAxis from "./concrete/XEChartOptionXAxis.vue";
import XEChartOptionXSeries from "./concrete/XEChartOptionXSeries.vue";
import XDateTimeSelect from "./concrete/XDateTimeSelect.vue";
import XDropDown from "./concrete/XDropDown.vue";
import XPositionSetting from "./concrete/XPositionSetting.vue";
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
  visible: Boolean,
});
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);

const NOT_FOUND_KEY = "x-not-found";
//组件集合
const components = {
  [NOT_FOUND_KEY]: XNotFound,
  "x-id-bind": XIdBind,
  "x-simple-text": XSimpleText,
  "x-api-bind": XApiBind,
  "x-i18n-bind": XI18NBind,
  "x-events-bind": XEventsBind,
  "x-columns-bind": XColumnsBind,
  "x-icon-bind": XIconBind,
  "x-boolean-switch": XBooleanSwitch,
  "x-number-text": XNumberText,
  "x-flex-setting": XFlexSetting,
  "x-option-bind": XOptionBind,
  "x-simple-select": XSimpleSelect,
  "x-number-unit": XNumberUnit,
  "x-simple-tag": XSimpleTags,
  "x-data-bind": XDataBind,
  "x-action-bind": XActionBind,
  "x-grid-setting": XGridSetting,
  "x-time-select": XTimeSelect,
  "x-drag-list": XDragList,
  "x-echart-option": XEChartOption,
  "x-rawechart-option": XRawEChartOption,
  "x-style-bind": XStyleBind,
  "x-option-setting": XOptionSetting,
  "x-rules-setting": XRulesSetting,
  "x-style-background": XBackground,
  "x-border-radius": XBorderRadius,
  "x-filter-color": XFilterColor,
  "x-style-border": XBorderSetting,
  "x-style-margin": XMargins,
  "x-style-shadow": XShadow,
  "x-timeline": XTimeline,
  "x-simple-select-v2": XSimpleSelectV2,

  "x-echart-option-x-axis": XEChartOptionXAxis,
  "x-echart-option-x-series": XEChartOptionXSeries,

  "x-datetime-select": XDateTimeSelect,
  "x-dropdown": XDropDown,
  "x-position-setting": XPositionSetting,
};
</script>
<template>
  <div class="x-prop-editor" v-if="props.visible">
    <component
      :is="components[props.propInfo.editor ?? NOT_FOUND_KEY]"
      :propInfo="propInfo"
      :modelValue="props.modelValue"
      @update:modelValue="(val) => emits('update:modelValue', val)"
      @deleteProp="() => emits('deleteProp')"
    >
    </component>
  </div>
</template>
