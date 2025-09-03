import { createRouter, createWebHashHistory, useRoute } from "vue-router";
import EmptyPage from "./EmptyPage.vue";
//emptyRouter
//默认空路由
export const emptyRouter = createRouter({
  history: createWebHashHistory(),
  routes: [
    {
      name: "index",
      path: "/:pathMatch(.*)*",
      component: EmptyPage,
    },
  ],
});
