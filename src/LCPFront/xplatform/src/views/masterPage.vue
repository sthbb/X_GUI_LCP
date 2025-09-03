<template>
    <div class="wrapper">
        <div class="header">
            <!-- 折叠按钮 -->
            <div class="collapse-btn" @click="collapseChage">
                <el-icon><Menu /></el-icon>
            </div>
            <div class="logo"><img src="../assets/logo_white.png"></div>
            <div class="des">
                {{$t('api_manager_plateform')}}
            </div>
            <div class="header-right">
                <div class="header-right-con">
                    <!-- <div class="btn-download" @click="downLoad">
                        <el-tooltip effect="dark" :content="$t('master_download')" placement="bottom">
                         <i class="iconfont el-icon-download"></i>
                        </el-tooltip>
                    </div> -->
                    <!-- 全屏显示 -->
                    <div class="btn-fullscreen" @click="handleFullScreen">
                        <el-tooltip effect="dark" :content="isFullscreen? $t('master_exit_fullscreen'):$t('master_fullscreen') " placement="bottom">
                            <el-icon><FullScreen /></el-icon>
                        </el-tooltip>
                    </div>
                    <div class="btn-logout" @click="logOut">
                        <el-tooltip effect="dark" :content="$t('master_logout')" placement="bottom">
                            <i class="iconfont icon-log-out"></i>
                        </el-tooltip>
                    </div>
                    <!-- 用户头像 -->
                    <div class="user-avator">
                        <el-icon><UserFilled /></el-icon>
                    </div>
                    <!-- 用户名下拉菜单 -->
                    <el-dropdown class="user-name" trigger="click" @command="handleCommand">
                        <span class="el-dropdown-link">
                            {{username}}
                            <el-icon><CaretBottom /></el-icon>
                        </span>
                        <template #dropdown>
                            <el-dropdown-menu>
                                <!--红光不需要用户管理-->
                                <!--  <el-dropdown-item divided command="loginout">{{$t('master_userinfo')}}</el-dropdown-item>
                                <el-dropdown-item divided command="loginout">{{$t('master_changepwd')}}</el-dropdown-item>-->
                                <!--      <el-dropdown-item divided command="download">{{$t('master_download')}}</el-dropdown-item>-->
                                <el-dropdown-item divided command="loginout">{{$t('master_logout')}}</el-dropdown-item>
                                <el-dropdown-item divided command="changepwd">修改密码</el-dropdown-item>
                                <div v-show="isShowCN">
                                    <el-dropdown-item divided command="cn">中文</el-dropdown-item>
                                </div>
                                <div v-show="isShowEN">
                                    <el-dropdown-item divided command="en">English</el-dropdown-item>
                                </div>
                                <div v-show="isShowKO">
                                    <el-dropdown-item divided command="ko">切换韩语</el-dropdown-item>
                                </div>
                            </el-dropdown-menu>
                        </template>
                    </el-dropdown>


                </div>
            </div>
        </div>
        <div class="sidebar">
            <!--左侧菜单 start    *********************************************************************-->
            <el-menu class="sidebar-el-menu" :collapse="isCollapse" background-color="#324157" text-color="#bfcbd9" active-text-color="#20a0ff" :router="true"
                     :default-active="onRoutes">
                <template v-for="menu in menus">
                    <template v-if="menu.subs&&menu.subs.length>0">
                        <el-sub-menu :index="menu.menu_id+''" :key="menu.menu_id">
                            <template #title>
                                <el-icon>
                                    <component :is="menu.icon"></component>
                                </el-icon>
                                <span>{{$t(menu.i18n_key)}}</span>

                            </template>
                            
                                <div v-for="subMenu in menu.subs" :key="subMenu.url">
                                    <el-menu-item :id="subMenu.url" :index="subMenu.menu_id+''" :route="subMenu.url" >
                                    <el-icon>
                                        <component :is="menu.icon"></component>
                                    </el-icon>
                                    <span>{{ $t(subMenu.i18n_key) }}</span>
                                    </el-menu-item>
                                </div>

                        </el-sub-menu>
                    </template>
                    <!--无二级菜单时-->
                    <template v-else>
                        <el-menu-item :id="menu.url" :index="menu.menu_id+''" :route="menu.url" :key="menu.menu_id">
                            <el-icon>
                                 <component :is="menu.icon"></component>
                            </el-icon>
                            <span>{{ $t(menu.i18n_key) }}</span>
                        </el-menu-item>
                    </template>
                </template>
            </el-menu>
            <!--左侧菜单 end    *********************************************************************-->
        </div>
        <div class="content-box" :class="{'content-collapse':isCollapse}">
            <v-tags></v-tags>
            <!--内容 start    *********************************************************************-->
            <div class="content">
                <section class="app-main">
                    <router-view v-slot="{ Component }">
                        <keep-alive>
                            <component :is="Component" />
                        </keep-alive>
                    </router-view>
                </section>
            </div>
            <!--内容 end    *********************************************************************-->
        </div>
        <vxe-modal ref="xModal" v-model="isShowEdit" :title="$t('tb_login_changepwd')" width="400" height="450" resize destroy-on-close>
            <template v-slot>
                <el-form ref="changePwd" :model="changePwd" :rules="changepwdRules" auto-complete="on" label-position="left">
                    <el-form-item prop="username">
                        <span>{{$t('frm_item_login_userid')}}</span>
                        <el-input
                                ref="username"
                                v-model='username'
                                name="username"
                                type="text"
                                tabindex="1"
                                auto-complete="on"
                                disabled
                        />
                    </el-form-item>
                    <el-form-item prop="newpassword">
                        <span>{{$t('frm_item_login_newpwd')}}</span>
                        <el-input
                                ref="username"
                                v-model="changePwd.newpassword"
                                name="username"
                                tabindex="1"
                                auto-complete="on"
                                key="password"
                                type="password"
                        />
                    </el-form-item>
                    <el-form-item prop="newpasswordconfirm">
                        <span>{{$t('frm_item_login_newpwd_confirm')}}</span>
                        <el-input
                                ref="username"
                                v-model="changePwd.newpasswordconfirm"
                                name="username"
                                tabindex="1"
                                auto-complete="on"
                                key="password"
                                type="password"
                        />
                    </el-form-item>
                    <el-button type="primary" style="width:100px;margin-left:30px;" @click="changepwdConfirm">{{$t('login_button_confirm')}}</el-button>
                    <el-button type="info" style="width:100px;margin-left:80px;" @click="changePwdCancle">{{$t('btn_cancel')}}</el-button>
                </el-form>
            </template>
        </vxe-modal>
    </div>
</template>

<script setup>
    import vTags from '../components/tag/index.vue'
    import { ref,reactive,computed,onMounted,inject } from 'vue';
    import { useRoute,useRouter } from 'vue-router';
    import languageSetting from '../utils/languageSetting';
    import {provideNames} from '@/common'
    //变量
    const isCollapse=ref(false);
    const isFullscreen=ref(false);
    const isShowEdit=ref(false);
    const isShowCN=ref(false);
    const isShowEN=ref(true);
    const isShowKO=ref(true);
    const menus=ref([]);
    const changePwd=reactive({
        newpassword:'',
        newpasswordconfirm:'',
    });
    //注入storage
    const storage=inject(provideNames.storageName)

    //验证密码
    const validatePassword = (rule, value, callback) => {
        if (value.length < 1) {
            callback(new Error(this.$t('login_validate1')))
        } else {
            callback()
        }
    }
    //更改密码验证规则
    const changepwdRules=reactive({
        newpassword: [{required: true, trigger: 'blur', validator: validatePassword}],
        newpasswordconfirm: [{required: true, trigger: 'blur', validator: validatePassword}]
    });

    //路由状态对象
    const route=useRoute();

    //路由实例
    const router=useRouter();

    //用户名计算属性
    const username=computed(()=>{
        return storage.user.get().userId;
    })

    const onRoutes=computed(()=>{
        return route.name;
    })

    const handleCommand=(cmd)=>{
        switch(cmd)
        {
            case "loginout":
                localStorage.removeItem('ms_username');
                router.push('/ssologin');
                break
            case "en":
                isShowEN.value=false;
                isShowCN.value=true;
                isShowKO.value=true;
                languageSetting.lang.setEn()
                break
            case "cn":
                isShowEN.value=true;
                isShowCN.value=false;
                isShowKO.value=true;
                languageSetting.lang.setCn()
                break
            case "ko":
                isShowEN.value=true;
                isShowCN.value=true;
                isShowKO.value=false;
                languageSetting.lang.setKo()
                break
            case "changepwd":
                isShowEdit.value = true
                break
            default :
                break
        }
    }
    //折叠左侧菜单栏
    const collapseChage=()=>{
        isCollapse.value=!isCollapse.value;
        storage.master_page.collapse.set(isCollapse);
    }
    //下载手册
    const download=()=>{

    }

    //全屏事件
    const handleFullScreen=()=>{
        let element = document.documentElement;
        if (isFullscreen) {
            if (document.exitFullscreen) {
                document.exitFullscreen();
            } else if (document.webkitCancelFullScreen) {
                document.webkitCancelFullScreen();
            } else if (document.mozCancelFullScreen) {
                document.mozCancelFullScreen();
            } else if (document.msExitFullscreen) {
                document.msExitFullscreen();
            }
        } else {
            if (element.requestFullscreen) {
                element.requestFullscreen();
            } else if (element.webkitRequestFullScreen) {
                element.webkitRequestFullScreen();
            } else if (element.mozRequestFullScreen) {
                element.mozRequestFullScreen();
            } else if (element.msRequestFullscreen) {
                // IE11
                element.msRequestFullscreen();
            }
        }
        isFullscreen.value = !isFullscreen.value;
    }

    //退出登录
    const logOut=()=>{
        //清空sessionStorage
        storage?.token?.del?.();
        storage?.user?.del?.();

        //跳转至登录页
        router.push('ssologin')
    }

    //改变密码
    const changepwdConfirm=()=>{

    }

    //取消改变密码
    const changePwdCancle=()=>{
        
    }

    //跳转
    const toPath=(routePath,routeData)=>{
        router.push({path:routePath,query:routeData});
    }
    //挂载后加载菜单
    onMounted(()=>{
        let user = storage.user.get();
        if (user && user.menus) {
            menus.value = user.menus;
        }

        //如果可视区域小于1500自动收起菜单栏, 酌情开启
        if (document.body.clientWidth < 1500) {
            // this.collapseChage();
        }
        let coll = storage.master_page.collapse.get();
        if (coll === '') {
            isCollapse.value = false;
            storage.master_page.collapse.set(false);
        } else {
            isCollapse.value = coll;
        }
    })


    
</script>
<style lang="scss">
    * {
        margin: 0;
        padding: 0;
        font-family: "Helvetica Neue", Helvetica, "PingFang SC", "Hiragino Sans GB", "Microsoft YaHei", "微软雅黑", Arial, sans-serif;
    }

    a {
        text-decoration: none
    }

    .header {
        background-color: #242f42
    }

    .collapse-btn:hover {
        background: #283446;
        
    }

    .app-main {
        height: 100%;
    }

    .content-box {
        position: absolute;
        left: 199px;
        right: 0;
        top: 70px;
        bottom: 0;
        padding-bottom: 30px;
        -webkit-transition: left .3s ease-in-out;
        transition: left .3s ease-in-out;
        background: #f0f0f0;
    }

    .content {
        width: auto;
        height: 100%;
        // padding: 10px;
        // overflow-y: scroll;
        box-sizing: border-box;
        background-color: #fff;
    }

    .content-collapse {
        left: 65px;
    }


    .header {
        position: relative;
        box-sizing: border-box;
        width: 100%;
        height: 70px;
        font-size: 22px;
        color: #fff;
    }

    .collapse-btn {
        float: left;
        padding: 0 21px;
        cursor: pointer;
        line-height: 80px;
    }

    .header .logo {
        float: left;
        width: 70px;
        line-height: 70px;

        img {
            width: 50px;
            margin-top: 10px;
        }
    }

    .header .des {
        float: left;
        width: 370px;
        line-height: 70px;
        letter-spacing: 2px;
    }

    .header-right {
        float: right;
        padding-right: 10px;
    }

    .header-right-con {
        display: flex;
        height: 70px;
        align-items: center;
    }

    .user-name {
        margin-left: 10px;
        width: 60px;
    }

    .user-avator {
        margin-left: 20px;
        cursor: pointer;
    }

    .user-avator img {
        display: block;
        border-radius: 50%;
    }

    .el-dropdown-link {
        color: #fff;
        cursor: pointer;
        display: flex;
        align-items: center;
    }

    .el-dropdown-menu__item {
        text-align: center;
    }

    .btn-fullscreen {
        margin-right: 5px;
        font-size: 24px;

        position: relative;
        text-align: center;
        border-radius: 15px;
        cursor: pointer;
    }
    .btn-download {
        transform: rotate(45deg);
        margin-right: 10px;
        font-size: 24px;

        position: relative;
        text-align: center;
        border-radius: 15px;
        cursor: pointer;
    }
    .btn-logout {
        padding-left: 10px;
        margin-right: 5px;
        font-size: 24px;

        position: relative;
        width: 30px;
        height: 30px;
        text-align: center;
        border-radius: 15px;
        cursor: pointer;
    }

    .sidebar {
        display: block;
        position: absolute;
        left: 0;
        top: 70px;
        bottom: 0;
        overflow-y: scroll;
    }

    .el-menu-item.is-active {
        color: #6cc1ff !important;
        background-color: #3a4b60 !important;
    }

    .sidebar::-webkit-scrollbar {
        width: 0;
    }

    .sidebar-el-menu:not(.el-menu--collapse) {
        width: 200px;
    }

    .sidebar > ul {
        height: 100%;
    }

    .el-menu-item [class^="fa"] {
        margin-right: 5px;
        width: 24px;
        text-align: center;
        font-size: 18px;
        vertical-align: middle;
    }

</style>