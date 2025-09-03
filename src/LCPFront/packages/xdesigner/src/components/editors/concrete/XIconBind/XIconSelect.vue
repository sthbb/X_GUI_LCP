<script setup>
import { defineProps, defineEmits, ref, watch } from "vue";
import { Hooks } from "@lcp/xrenderer";
import { Delete } from "@element-plus/icons-vue";
import elIconList from "./iconList";
import { cloneDeep } from "lodash-es";

const { I18n } = Hooks;
//属性
const props = defineProps({
  propInfo: {},
  modelValue: {},
});
const { t } = I18n.useTranslate();
const visible = ref(false); // popover v-model
const selecteingIcon = ref(props.modelValue ?? "");
const iconList = ref(cloneDeep(elIconList));
const filterInfo = ref("");
const selectedIcon = (item) => {
  visible.value = false;
  selecteingIcon.value = item;
  emits("update:modelValue", item);
};
const deleteIcon = () => {
  selecteingIcon.value = "";
  visible.value = false;
  iconList.value = cloneDeep(elIconList);
  emits("deleteProp");
};
const filterIconList = () => {
  iconList.value = cloneDeep(
    elIconList.filter((v) => v.search(filterInfo.value) != -1)
  );
};
watch(
  () => props.modelValue,
  () => {
    filterInfo.value = "";
  }
);
//事件
const emits = defineEmits(["update:modelValue", "deleteProp"]);
</script>
<template>
  <el-form-item
    :label="t(props.propInfo.propLabel)"
    style="display: flex; flex-direction: row"
  >
    <el-popover
      placement="bottom-start"
      :width="200"
      trigger="click"
      :hide-after="0"
    >
      <template #reference>
        <div style="width: calc(100% - 40px); display: flex">
          <el-input
            v-model="filterInfo"
            @input="filterIconList"
            style="width: calc(50%); border-radius: 0px 0 0 0px"
          ></el-input>
          <el-button
            v-if="selecteingIcon.startsWith('fa-')"
            style="
              margin-left: -1px;
              width: calc(50%);
              border-radius: 0px 0 0 0px;
              border: none;
              box-shadow: 0 0 0 1px
                var(--el-input-border-color, var(--el-border-color)) inset;
              font-size: 18px;
            "
          >
            <i :class="[selecteingIcon, 'el-icon']"></i>
          </el-button>

          <el-button
            v-else
            :icon="selecteingIcon"
            style="
              margin-left: -1px;
              width: calc(50%);
              border-radius: 0px 0 0 0px;
              border: none;
              box-shadow: 0 0 0 1px
                var(--el-input-border-color, var(--el-border-color)) inset;
              font-size: 18px;
            "
          >
          </el-button>
        </div>
      </template>
      <el-scrollbar
        tag="div"
        wrap-class="el-select-dropdown__wrap"
        view-class="el-select-dropdown__list"
        class="is-empty"
      >
        <ul class="el-icon-list">
          <li
            v-for="(item, index) in iconList"
            :key="index"
            @click="selectedIcon(item)"
          >
            <i
              :class="item"
              style="font-size: 18px"
              v-if="item.startsWith('fa-')"
            ></i>
            <el-button
              style="font-size: 18px"
              v-else
              link
              :icon="item"
            ></el-button>
          </li>
        </ul>
      </el-scrollbar>
    </el-popover>
    <el-button
      :icon="Delete"
      @click="deleteIcon"
      style="
        width: 42px;
        margin-left: -2px;
        border-radius: 0 4px 4px 0;
        background-color: #f5f7fa;
      "
    />
  </el-form-item>
</template>
<style lang="scss" scoped>
.el-submenu {
  margin-right: 5px;
  width: 24px;
}

.el-icon-list {
  list-style-type: none;
  margin: 0;
  padding: 0;
  display: flex;
  flex-direction: row;
  flex-wrap: wrap;
}

.el-icon-list li {
  width: 30px;
  height: 30px;
  margin: 5px;
}

.el-icon-list li i {
  font-size: 20px;
  cursor: pointer;
}
:deep(.el-input__wrapper) {
  border-radius: 4px 0 0 4px;
}
</style>
