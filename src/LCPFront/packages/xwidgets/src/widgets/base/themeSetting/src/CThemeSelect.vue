<script setup>
import { ref, onActivated, reactive, onMounted, computed, nextTick } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import {
  themeInit,
  themeDefalut,
  settingThemeMixins,
  settingBgFn,
  getThemeDefault,
} from "./util/index";

import { ElNotification } from "element-plus";
import ThemeImages from "./CThemeImages.vue";
import { AccessResource } from "@/utils";

const { I18n } = Hooks;
const { request, Storage } = Utils;

const { t } = I18n.useTranslate();
const el = document.documentElement;
const labelWidth = ref("90px");
let themeContainers = ref([]);
const buttonWidth = ref("100px");
let dialogVisible = ref(false);
let type = ref(1);
let tempImgName = ref(null);

//获取预览dom
const getDom = () => {
  const themeMainContainer = document.querySelector(".c-theme-setting");
  const themePopContainers = document.querySelectorAll(".el-popper");
  themeContainers = [themeMainContainer, ...themePopContainers];
};
// 主题切换
const settingVariables = (variable, value) => {
  themeContainers.forEach((dom) => {
    dom && dom.style.setProperty(variable, value);
    dom && settingThemeMixins(dom);
  });
};
//主题change
const themeSelect = (value, id) => {
  themes.value = themes.value.map((v) => {
    return { ...v, value: id === v.id ? value : v.value };
  });
  id === "themeBg"
    ? themeBgSelect(value, false, true, themeDefalut[value])
    : settingVariables(themeInit.themeVariables.get(id), value);
  (id === "themeBg" || id === "themeHeader" || id === "themeSiderbar") &&
    settingBgFn(themes.value);
};
//主题背景切换 参数重置
const themeBgSelect = (
  value = "",
  isReset = false,
  isSelect = false,
  initTheme = undefined
) => {
  themeContainers.forEach((dom) => {
    if (dom && dom.classList.contains("c-theme-contain-preview")) {
      const themeName = dom.classList.item(dom.classList.length - 2);
      dom.classList.remove(themeName, "c-theme-contain-preview");
    }
    value && dom && dom.classList.add(value, "c-theme-contain-preview");
  });
  resetSettingTheme(isReset, isSelect, initTheme);
};
// 设置主题
const resetSettingTheme = (
  isReset = false,
  isSelect = false,
  initTheme = themeObj
) => {
  themes.value.forEach((theme) => {
    const initValue = isReset || isSelect ? initTheme[theme.id] : theme.value;
    !isSelect && theme.id === "themeBg" ? (el.className = initValue) : null; //主题背景设置
    (isReset || isSelect) &&
      settingVariables(themeInit.themeVariables.get(theme.id), initValue); // 重置和筛选都需要操作当前页面的主题
    !isSelect &&
      el.style.setProperty(themeInit.themeVariables.get(theme.id), initValue); // 主题设置
    !isSelect && settingThemeMixins(el); //主题混入颜色设置
    theme.value = initValue;
  });
  if (!isReset && !isSelect) {
    //确认操作
    settingBgFn(themes.value, true);
    settingThemesApi();
  }
  isReset && settingBgFn(themes.value);
};
//存储主题
const settingThemesApi = async () => {
  let params = themes.value.reduce((prev, item) => {
    prev[item.id] = item.value;
    return prev;
  }, {});
  const res = await request({
    method: "post",
    url: "api/ThemeSetting/SetttingAuthThemes",
    reqData: { themeData: JSON.stringify(params) },
  });
  if (res.IsOk) {
    ElNotification({
      title: t("success"),
      message: t("tb_menu_Updatesuccessful"),
      type: "success",
    });
    Storage.setItem("themes", JSON.stringify(params));
    getInitTheme();
  }
};
let themeObj = reactive({});
let themes = ref([]);
//页面主题初始化
const init = async () => {
  themeObj = getThemeDefault();
  themes.value = themeInit.themeDataInit.map((v) => {
    return { ...v, value: themeObj[v.id] };
  });
  await nextTick();
  getDom();
  themeBgSelect(themeObj.themeBg, false, true, themeObj);
  settingBgFn(themes.value);
};
init();
//选择图片
const toSelectImg = (item) => {
  dialogVisible.value = true;
  type.value = item.id === "themeHeader" ? 1 : 2;
};
//获取回显的图片地址
const getCurImg = () => {
  const id = type.value === 1 ? "themeHeader" : "themeSiderbar";
  return themes.value.find((v) => v.id === id)?.value;
};
// 头部 侧边栏选择背景
const confirm = () => {
  const id = type.value === 1 ? "themeHeader" : "themeSiderbar";
  themes.value = themes.value.map((v) => {
    return {
      ...v,
      value: v.id === id ? tempImgName.value || v.value : v.value,
    };
  });
  settingBgFn(themes.value);
  dialogVisible.value = false;
};
</script>
<template>
  <div class="c-theme-select">
    <div
      class="c-theme-select-item"
      v-for="item in [...themes, {}]"
      :key="item.id"
    >
      <div
        :class="[
          'c-theme-select-item-label',
          {
            'label-top':
              item.id === 'themeHeader' || item.id === 'themeSiderbar',
          },
        ]"
      >
        {{ t(item.label) }}
        <el-popover
          v-if="item.type === 'checkbox'"
          placement="right-start"
          trigger="hover"
          :content="t('theme_two_columns')"
        >
          <template #reference>
            <el-icon><WarningFilled /></el-icon>
          </template>
        </el-popover>
      </div>
      <div class="c-theme-select-item-content">
        <template v-if="item.type === 'select'">
          <el-select
            v-model="item.value"
            style="width: 142px"
            @change="
              (value) => {
                themeSelect(value, item.id);
              }
            "
          >
            <el-option
              v-for="themeBg in themeInit.themeBgs"
              :key="themeBg.value"
              :label="themeBg.label"
              :value="themeBg.value"
            />
          </el-select>
        </template>
        <div class="flex-box" v-if="item.type === 'number'">
          <el-input-number
            style="width: 110px"
            v-model="item.value"
            :min="1"
            :precision="0"
            controls-position="right"
            @change="
              (value) => {
                themeSelect(value, item.id);
              }
            "
          />
          <div class="number-append">px</div>
        </div>
        <div class="flex-box" v-if="item.type === 'colorPicker'">
          <el-button class="m-r-10" disabled :style="{ width: buttonWidth }">{{
            item.value.startsWith("#") ? item.value : ""
          }}</el-button>
          <el-color-picker
            :model-value="item.value.startsWith('#') ? item.value : ''"
            @change="(value) => themeSelect(value, item.id)"
            popper-class="c-theme-clear-close"
          />
        </div>
        <div v-if="item.type === 'checkbox'" style="width: 142px">
          <el-checkbox
            v-model="item.value"
            true-label="0px"
            false-label="12px"
            @change="
              (value) => {
                themeSelect(value, item.id);
              }
            "
          />
        </div>
        <div
          v-if="item.id === 'themeHeader' || item.id === 'themeSiderbar'"
          class="theme-select-image"
        >
          <el-button
            :style="{ width: buttonWidth }"
            @click="toSelectImg(item)"
            v-if="item.value.startsWith('#')"
            >{{ t("theme_image") }}</el-button
          >
          <div
            class="image-box cursor-pointer"
            @click="toSelectImg(item)"
            v-else
          >
            <img
              :src="
                AccessResource.getAssetsResource(
                  '/assets/default/' + item.value + '.png'
                )
              "
              alt=""
            />
          </div>
        </div>
        <div v-if="!item.id" style="width: 142px">
          <el-button
            style="width: 65px"
            @click="
              () => {
                themeBgSelect(null, true);
              }
            "
            >{{ t("a_Reset") }}</el-button
          >
          <el-button
            style="width: 65px"
            type="primary"
            @click="
              () => {
                resetSettingTheme();
              }
            "
            >{{ t("btn_ok") }}</el-button
          >
        </div>
      </div>
    </div>
  </div>
  <el-dialog
    v-model="dialogVisible"
    :title="t('theme_image')"
    width="50%"
    :destroy-on-close="true"
  >
    <ThemeImages
      :type="type"
      :selctImgName="getCurImg()"
      @selectImg="
        (imgName) => {
          tempImgName = imgName;
        }
      "
    />
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogVisible = false">{{
          t("btn_cancel")
        }}</el-button>
        <el-button type="primary" @click="confirm">
          {{ t("btn_configm") }}</el-button
        >
      </span>
    </template>
  </el-dialog>
</template>
