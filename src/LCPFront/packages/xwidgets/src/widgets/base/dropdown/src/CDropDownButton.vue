<script setup>
import { defineProps, toRef, ref, watch } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { FormItemRegister } from "@/registers";
import { Definition } from "../Definition.js";

const { Api } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  t, //翻译方法
  refDisabled,
  refVisible,
  scopedData,
  refName,
  refLabel,
  refRules,
  refReadonly,
  refClassName,
  dndKey,
  events: { change: changeHandler },
} = FormItemRegister.registFormItem(Definition, props);

const refButtons = ref(
  props.dataSource && Object.keys(props.dataSource).length > 0
    ? []
    : props.buttons
);

const refTrigger = toRef(props, "trigger");

const isVisible = ref(false);

const refIcon = toRef(props, "icon");

const refRightIcon = toRef(props, "rightIcon");

//下拉框出现/隐藏

const changeEvent = () => {
  isVisible.value = !isVisible.value;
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
  refButtons.value = newVal.list || [];
});
</script>

<template>
  <el-dropdown
    :trigger="refTrigger"
    @visible-change="changeEvent"
    :class="['c-drop-down-button', 'dnd-widget', 'dnd-common', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-button>
      <!-- <i v-show="refIcon ?? false" :class="refIcon"></i>{{ t(refLabel) }} -->
      <template v-if="refIcon && refIcon.includes('fa')">
        <i v-show="refIcon" :class="refIcon"></i>
      </template>
      <template v-else>
        <el-icon v-show="refIcon">
          <component :is="refIcon" />
        </el-icon>
      </template>
      {{ t(refLabel) }}
      <!-- <i
        :class="
          (refRightIcon ?? false) ||
          (isVisible ? 'vxe-icon-arrow-up' : 'vxe-icon-arrow-down')
        "
        class="dropdown-caret"
      ></i> -->
      <template v-if="refRightIcon && refRightIcon.includes('fa')">
        <i
          :class="[
            'dropdown-caret',
            refRightIcon ||
              (isVisible ? 'vxe-icon-arrow-up' : 'vxe-icon-arrow-down'),
          ]"
        ></i>
      </template>
      <template v-else>
        <el-icon>
          <component
            :is="refRightIcon || (isVisible ? 'ArrowUp' : 'ArrowDown')"
          />
        </el-icon>
      </template>
    </el-button>
    <template #dropdown>
      <el-dropdown-menu>
        <div v-for="(item, index) in refButtons" :key="index">
          <!-- 不分组显示 -->
          <el-dropdown-item
            v-if="item.children == undefined"
            :disabled="(item.disabled ?? false) || (item.children ?? false)"
          >
            <!-- <i v-show="item.icon ?? false" :class="item.icon"></i> -->
            <template v-if="item.icon && item.icon.includes('fa')">
              <i :class="item.icon"></i>
            </template>
            <template v-else>
              <el-icon v-show="item.icon">
                <component :is="item.icon" />
              </el-icon>
            </template>
            {{ item.label }}
          </el-dropdown-item>
          <!-- 分组显示 -->
          <div v-if="item.children ?? false">
            <li class="group-title">
              <!-- <i :class="item.icon ?? ''"></i> -->
              <template v-if="item.icon && item.icon.includes('fa')">
                <i :class="item.icon"></i>
              </template>
              <template v-else>
                <el-icon v-show="item.icon">
                  <component :is="item.icon" />
                </el-icon>
              </template>
              {{ item.label }}
            </li>
            <el-dropdown-item
              v-for="(el, index) in item.children"
              :key="index"
              :disabled="el.disabled ?? false"
            >
              <!-- <i v-show="el.icon ?? false" :class="el.icon"></i> -->
              <template v-if="el.icon && el.icon.includes('fa')">
                <i :class="el.icon"></i>
              </template>
              <template v-else>
                <el-icon v-show="el.icon">
                  <component :is="el.icon" />
                </el-icon>
              </template>
              {{ el.label }}
            </el-dropdown-item>
          </div>
        </div>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>
