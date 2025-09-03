<script setup>
import { watch, computed, ref, toRef, onMounted, provide, nextTick } from "vue";
import { useRouter, useRoute } from "vue-router";
import { Hooks, Utils } from "@lcp/xrenderer";

import { getThemes } from "../../../themeSetting/src/util/index";

import CMenu from "../nav/CMenu.vue";
import CTags from "../nav/CTags.vue";
import CHeader from "../nav/CHeader.vue";

const { WidgetRouter } = Hooks;
const { mergeScopedData, Auth } = Utils;
//属性
const props = defineProps({
  title: {
    type: String,
  },
  version: {
    type: String,
  },
  enabledTheme: {
    type: Boolean,
  },
  logo: {
    type: String,
  },
  headerSlot: {
    type: Object,
  },
  common: {
    type: Object,
  },
});

//数据域
const { scopedData } = props.common;
//挂载完毕初始化全局用户信息等
onMounted(() => {
  const token = Auth.getToken();
  //测试不要合并过大对象(性能可能存在问题需要优化)
  scopedData.value = mergeScopedData(scopedData.value, {
    curUser: { userId: token?.userId, tokenClaim: token?.tokenClaim ?? {} },
  });
  console.log(scopedData, "数据域登录后的");
});

//是否启用皮肤设计器
const refEnabledTheme = toRef(props, "enabledTheme");
// logo
const refLogo = toRef(props, "logo");
// 头部插槽
const refHeaderSlot = toRef(props, "headerSlot");
//路由
const router = useRouter();
//当前页面的路由对象
const route = useRoute();
//扁平结构的菜单路由对象
const menus = WidgetRouter.getRoutes();
const flattenMenus = WidgetRouter.getFlattenRoutes(menus);

//与dno约定的首页url
const DNO_HOME_URL = "home";

// //首页不允许关闭
// const entry = flattenMenus.find(
//   (r) => (r.entry ?? false) || r.url === DNO_HOME_URL
// );
// if (entry) {
//   entry.closable = false;
// }

//默认需要把不可关闭的页面加入到已经打开的页面数组之中
const openedArr = flattenMenus.filter((m) => !(m?.closable ?? true));
//已经打开的页面
const openedPages = ref([...openedArr]);
// 最多打开多少个tab
const openedPageMax = ref(8);
//缓存的keys
const cacheKeys = computed(() => openedPages.value.map((p) => p.id));
//当前激活的页面
const activedId = ref();
//当前激活的页面activedId
//provide("activedId", activedId);

//折叠collapsed
const collapsed = ref(false);
//切换折叠状态
const onToggle = () => {
  collapsed.value = !collapsed.value;
};

//激活欢迎页
const activeWelcomePage = () => {
  router.push({
    path: "/dashboard",
  });
};
//激活首页
const activeHomePage = () => {
  router.push({
    path: `/dashboard/${DNO_HOME_URL}`,
  });
};

//打开激活某个页面
const activePage = (config) => {
  const { id } = config;
  if (id) {
    activedId.value = id;
    router.push({
      name: id,
    });
  } else {
    console.error(config, "未设置该项的url");
  }
};

//删除并重新激活
const removeTagAndReactivate = (tag) => {
  //当打开的页面有且仅有首页，阻止关闭
  if (
    openedPages.value.length === 1 &&
    openedPages.value[0].url === DNO_HOME_URL
  ) {
    // ElMessage.warning("仅有首页，无法关闭");
    return;
  }
  //计算被关闭的tag索引
  const index = openedPages.value.findIndex((t) => t.id === tag.id);
  //移除关闭的tag
  openedPages.value.splice(index, 1);
  //如果tag.id已被激活
  //则需要考虑页面切换的问题
  if (tag.id === activedId.value) {
    //若无tags可用,则直接显示null
    if (openedPages.value.length === 0) {
      //激活首页
      activeHomePage();
      return;
    }

    //序号
    if (index <= openedPages.value.length - 1) {
      //若长度还够
      const activedTag = openedPages.value[index];
      activePage(activedTag);
    } else {
      //若长度不够,则选择最后一条
      const activedTag = openedPages.value[openedPages.value.length - 1];
      activePage(activedTag);
    }
  }
};

//菜单按钮点击事件
const handleMenuItemClick = async (evt) => {
  const { menuItem } = evt;
  //激活该页面
  activePage(menuItem);
};

//tag按钮点击事件
const handleTagClick = (tag) => {
  //激活该页面
  activePage(tag);
};

//tag按钮点击关闭事件
const handleTagClose = (tag) => {
  //删除并重新激活
  removeTagAndReactivate(tag);
};

//添加标签
const switchTag = (_route) => {
  //获取当前的菜单项
  const menuItem = flattenMenus.find((m) => m.id === _route.name);

  if (
    menuItem &&
    !openedPages.value.some((p) => p.id === menuItem.id) &&
    !openedPages.value.includes(menuItem)
  ) {
    //若该菜单项合理且未被添加至openedPages数组,则添加
    openedPages.value.push(menuItem);

    // 如果超过了最大个数就删除第一个tab
    if (openedPages.value.length > openedPageMax.value) {
      const firstItem = openedPages.value[0];
      removeTagAndReactivate(firstItem);
    }
  }
  //激活该标签
  activedId.value = _route.name;
  console.log(_route.name, "_route.name");
};

watch(
  route,
  (newVal) => {
    //切换至该标签
    switchTag(newVal);
  },
  {
    immediate: true,
    deep: true,
  }
);

watch(
  openedPages,
  (newValue, oldValue) => {
    const tagsObj = {
      activedId: activedId.value,
      cachePages: openedPages.value,
    };
    localStorage.setItem("tags", JSON.stringify(tagsObj));
  },
  {
    deep: true,
  }
);
//若启用皮肤设计器、再去调用此接口
console.log(refEnabledTheme.value, "是否启用皮肤接口");
if (refEnabledTheme.value) {
  getThemes();
}
</script>
<template>
  <div class="c-dashboard">
    <CHeader
      @collapseClick="onToggle"
      :title="props.title"
      :version="props.version"
      :logo="refLogo"
      :header-slot="refHeaderSlot"
    />
    <div class="c-sub-container">
      <div class="c-sidebar">
        <CMenu
          :collapsed="collapsed"
          :menus="menus"
          :default-active="route.name"
          @menuItemClick="handleMenuItemClick"
        />
      </div>

      <div :class="{ 'c-main': !collapsed, 'c-main-collapsed': collapsed }">
        <div class="c-content-tags" v-if="openedPages.length > 0">
          <CTags
            :tags="openedPages"
            :activedId="activedId"
            @click="handleTagClick"
            @close="handleTagClose"
          />
        </div>
        <div class="c-content-view">
          <router-view v-slot="{ Component, route }">
            <!-- 下面的代码逻辑上没有问题，自测发现加了include以后产生内存泄漏的问题 -->
            <keep-alive :include="cacheKeys">
              <component :is="Component" :key="route.name" />
            </keep-alive>
            <!-- 下面的代码虽然会随着打开新页面内存增长，但是至少不会内存泄漏 -->
            <!-- <keep-alive>
              <component :is="Component" />
            </keep-alive> -->
          </router-view>
        </div>
      </div>
    </div>
  </div>
</template>
