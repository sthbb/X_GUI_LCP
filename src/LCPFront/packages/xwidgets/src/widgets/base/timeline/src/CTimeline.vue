<script setup>
/**
 * 1 功能是timeline
 * 2 支持的参数是 mode 文字时间轴方向  仅支持纵方向  items节点数据  direction 时间轴方向  reverse 时间轴是否倒叙
 * 3  timeLine 属性   time：时间  title：标题  detail：折叠部分内容  color：时间轴颜色  icon：时间轴图标 detailExpandedText：展开文案   detailCollapsedText：折叠文案
 * 4  新增新功能  时间格式
 */
import { computed, ref, toRef, watch } from "vue";
import { XSchemaNode, Hooks, Utils, Common } from "@lcp/xrenderer";

import CContainer from "@/widgets/base/container";
import moment from "moment";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";
import { FormItemRegister } from "@/registers";

const { Api } = Hooks;
const { Identity } = Utils;
const { getSourceData } = Common;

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
  refLabelWidth,
  refWidth,
  refReadonly,
  refClassName,
  refIsFormItem,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);
const { dndProp } = WidgetRegister.registCommon(Definition, props);
let initItems = ref(props.items);
const expand = (index) => {
  initItems.value[index].isExpand = !initItems.value[index].isExpand;
};
//数据源
const refDataSource = toRef(props, "dataSource");
//配置数据源
let { data = [] } =
  (refDataSource.value &&
    Object.keys(refDataSource.value).length > 0 &&
    Api.useApi(refDataSource, scopedData, {refVisible})) ||
  {};
// 接听数据变化  获取到接口返回的数据后 需要根据tabs中配置来显示title和tab
watch(data, (newVal) => {
  initItems.value = newVal.items || [];
});
const getInitItems = computed(() => {
  return initItems.value
    .map((v) => {
      return {
        ...v,
        time: v.time ? moment(v.time).format(props.format) : "",
        ...getSourceData(v, scopedData.value),
      };
    })
    .sort((a, b) => {
      return props.reverse ? new Date(b.time) - new Date(a.time) : b - a;
    });
});
</script>
<template>
  <el-form-item
    :label="t(refLabel)"
    :prop="refName"
    :rules="refRules"
    :labelWidth="refLabelWidth"
    :class="['dnd-widget','dnd-container',{'m-b-0':!refIsFormItem}]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      :class="[
        'c-timeline',
        'w-100',
        refClassName,
        `c-timeline-${mode}`,
        `c-timeline-${direction}`,
      ]"
      :style="{width:refWidth}"
    >
      <div
        class="c-timeline-item"
        v-for="(item, index) in getInitItems"
        :key="item.id"
      >
        <div class="c-timeline-item-axle">
          <div class="c-timeline-item-icon" v-if="item.icon">
            <img
              :src="item.icon"
              alt=""
              v-if="/^(http|https):\/\//.test(item.icon)"
            />
            <i :class="item.icon" v-else-if="(item.icon ?? '').startsWith('fa')"></i>
            <el-icon v-else>
              <component :is="item.icon" />
            </el-icon>
          </div>
          <div
            class="c-timeline-item-round"
            :style="{ background: item.color || '#DADBDD' }"
            v-else
          />
          <div
            class="c-timeline-item-line"
            v-if="index < initItems.length - 1"
          />
        </div>
        <div class="c-timeline-item-content">
          <div class="c-timeline-item-time">{{ item.time }}</div>
          <div class="c-timeline-item-title">
            <XSchemaNode :config="item.title" />
          </div>
          <div class="c-timeline-item-detail">
            <div
              @click="expand(index)"
              class="c-timeline-item-text"
              v-if="!(item.hasExpand === false)"
            >
              {{
                item.isExpand
                  ? t(item.detailCollapsedText || "com_collaspe")
                  : t(item.detailExpandedText || "com_expand")
              }}
              <el-icon
                ><component
                  :is="item.isExpand ? 'ArrowUpBold' : 'ArrowDownBold'"
              /></el-icon>
            </div>
            <div v-show="!(item.hasExpand === false) && item.isExpand">
              <!-- <XSchemaNode :config="item.detail" /> -->
              <CContainer
                :body="item.body"
                :newDndKey="item.dndKey || Identity.newDndKey() + index"
              />
            </div>
          </div>
        </div>
      </div>
    </div>
  </el-form-item>
</template>
