<template>
    <div class="bg"></div>
  </template>
  
  <script setup>
    import mockAdminToken from "@/utils/mockAdminToken.json";
    import { onMounted, watch,inject,ref } from 'vue';
    import { useRoute,useRouter } from 'vue-router';
    import localData from '../utils/localData';
    import {provideNames,resCode} from '@/common'
    import { ElLoading } from "element-plus";

    //语言
    const lang=ref(undefined);
    //跳转链接
    const redirect=ref(undefined);
    //获取路由状态
    const route=useRoute();
    //获取路由实例
    const router=useRouter();
    //注入全局api对象
    const api=inject(provideNames.apiName);
    //注入storage对象
    const storage=inject(provideNames.storageName);

    //监视路由状态
    watch(route,
        (newVal,oldVal)=>{
            redirect.value=newVal.query&&route.query.redirect;
        },
        {
            immediate:true
        }
    )
    

    //挂载事件
    onMounted(()=>{
        lang.value=localData.lang.get();
        //本地环境测试用
        setTokenAndInfoAndRedirect(mockAdminToken);
        //线上环境使用
        // handleLogin();
    })

    //设置token和跳转
    const setTokenAndInfoAndRedirect=(res)=>{
        const token='Bearer '+res.token;
        api.token.set(token);
        storage.token.set(token);
        storage.user.set(res);
        router.refreshRouter(res.router);
        router.push({ path: redirect.value || "/" });
    }
    //处理登录
    const handleLogin=async ()=>{
        const loading=ElLoading.service({
            lock:true
        });
        //登录地址
        let loginUrl=null;
        try {
            loginUrl = await getLoginUrl();
            storage.openAuthLoginUrl.set(loginUrl);
        } catch (ex) {
            console.log(ex);
            loading.close();
            return; //终止后续执行
        }
        //判断是否存在auth code若不存在,则直接跳转
      const code = route.query.code;
      if (!code) {
        //关闭loading
        loading.close();
        window.location.replace(loginUrl); //跳转并抵消后退
      }

      try {
        //获取的tokenAndInfo
        const tokenAndInfo = await getTokenAndInfo(code);
        //设置token和信息并跳转
        setTokenAndInfoAndRedirect(tokenAndInfo);
      } catch (ex) {
        console.log(ex);
      } finally {
        //关闭loading
        loading.close();
      }
    }
    //获取登录地址
    const getLoginUrl=async()=>{
        //获取urlRes
      const urlRes = await api.auth.getOpenAuthLoginUrl();
      if (!urlRes?.data) {
        throw new Error("未正确获取到登录地址");
      }
      const url = urlRes?.data.Data;
      return url;
    }

    //获取token信息
    const getTokenAndInfo=async(code)=>{
        //tokenAndInfoRes
        const tokenAndInfoRes = await api.auth.getTokenAndInfo(code);
        if(!tokenAndInfoRes||!tokenAndInfoRes.data)
        {
          throw new Error("未获取到正确的token");
        }
        const res=tokenAndInfoRes.data;
        if (res.Code!=resCode.normal) {
            throw new Error(res.Msg);
        }
        const tokenAndInfo =JSON.parse(res.Data);
        return tokenAndInfo;
    }

  </script>
  
  <style lang="scss"></style>
  