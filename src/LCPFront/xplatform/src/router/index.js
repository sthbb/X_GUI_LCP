import { createRouter, createWebHashHistory } from 'vue-router'
import masterPage from '@/views/masterPage'
import localData from '../utils/localData';
import api from '@/apis'
const modules=import.meta.glob('@/views/*/*.vue');
const createSelfRouter=()=>{
  return createRouter({
    history: createWebHashHistory(import.meta.env.BASE_URL),
    routes: [
      {
        path: '/ssologin',
        name: 'ssologin',
        component: () => import('@/views/ssologin')
      },
      {
          path: '/404',
          name: 'e_404',
          component: () => import('@/views/404')
      },
      {path: '/:catchAll(.*)', redirect: '/ssologin'}
    ]
  })
}

const router = createSelfRouter();

//认证拦截器
router.beforeEach((to, from, next) => {
  //认证拦截器, 如果在会话存储中没有找到Token,则认为没有登陆, 自动跳转登录页, 登陆后自动跳转回当前页.
  if (to.path !== '/ssologin') {
      let token = localData.token.get();
      if (!token || token === '') {
          next({
              path: '/ssologin',
              query: {redirect: to.fullPath}  // 将跳转的路由path作为参数，登录成功后跳转到该路由
          })
      } else {
          api.token.set(token);
          next();
      }
  } else {
      //当访问ssologin页面时清空会话存储中的数据
      localData.clearSession();
      api.token.del();
      router.matcher = createSelfRouter().matcher;
      next();
  }
})
//Json转路由
let getMainRouter = function (data) {
  let childrenPath = [];
  for (let i in data) {
      let url ='/src/views/' + data[i].view + '.vue';
      const item = {
          path: data[i].path,
          name: data[i].id,
          component: modules[url],
          meta: {title: data[i].i18n}
      }
      childrenPath.push(item)
  }
  // 登陆后默认跳转首页
  let indexRouter = 'home'
  return [{
      path: '/',
      redirect: `${'/'+indexRouter}`,
      component: masterPage,
      children: childrenPath
  }]
}
//登陆后按照当前用户的权限刷新路由
router.refreshRouter = function (data) {
  //清理当前路由
  router.matcher = createSelfRouter().matcher;
  let mainRouter = getMainRouter(data);
  console.log("refreshRouter", mainRouter)
  router.addRoute(mainRouter[0]);
  
}

export default router
