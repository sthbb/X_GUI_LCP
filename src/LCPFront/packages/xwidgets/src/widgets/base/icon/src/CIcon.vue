<script setup>
import { toRef, defineProps } from "vue";
import { Definition } from "../Definition.js";
import { WidgetRegister } from "@/registers";
const props = defineProps(Definition.propsDefinition);
//翻译方法
const { dndKey, dndProp, t, refClassName,refVisible } =
  WidgetRegister.registCommon(Definition, props);
const refIcon = toRef(props, "icon");
const refLabel = toRef(props, "label");
const refEffect = toRef(props, "effect");
</script>

<template>
  <span
    :class="['dnd-widget', 'dnd-common', refClassName]"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <el-tooltip
      :content="t(refLabel)"
      :effect="refEffect"
      :disabled="!refLabel"
    >
      <i :class="refIcon" v-if="refIcon.includes('fa')"></i>
      <el-icon v-else>
        <component :is="refIcon" />
      </el-icon>
    </el-tooltip>
  </span>
</template>
