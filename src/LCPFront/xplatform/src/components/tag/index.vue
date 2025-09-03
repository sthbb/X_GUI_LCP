<template>
    <div class="tags" v-if="showTags">
        <ul>
            <li class="tags-li" v-for="(item,index) in tagsList" :class="{'active': isActive(item.path)}" :key="index">
                <router-link :to="item.path" class="tags-li-title">
                    {{$t(item.title)}}
                </router-link>
                <span class="tags-li-icon" @click="closeTags(index)"><i class="el-icon-close"></i></span>
            </li>
        </ul>
        <div class="tags-close-box">
            <el-dropdown @command="handleTags">
                <el-button size="small" type="primary">
                    {{$t('tag_config')}}<i class="el-icon-arrow-down el-icon--right"></i>
                </el-button>
                <template #dropdown>
                    <el-dropdown-menu size="small" >
                        <el-dropdown-item command="other">{{$t('tag_clossother')}}</el-dropdown-item>
                        <el-dropdown-item command="all">{{$t('tag_closeall')}}</el-dropdown-item>
                    </el-dropdown-menu>
                </template>
            </el-dropdown>
        </div>
    </div>
</template>

<script setup>
    import { computed, reactive, watch } from 'vue';
    import { useRoute,useRouter } from 'vue-router';
    //创建路由状态对象
    const route=useRoute();
    //创建路由实例对象
    const router=useRouter();
    //标签列表
    const tagsList=reactive([]);
    //是否激活方法
    const isActive=(path)=>{
        return path=== route.path;
    }
    //是否显示标签计算属性
    const showTags=computed(()=>{
        return tagsList.length>0;
    })
    //关闭标签方法
    const closeTags=(index)=>{
        const delItem = tagsList.splice(index, 1)[0];
        const item = tagsList[index] ? tagsList[index] : tagsList[index - 1];
        if (item) {
            route.path === delItem.path && router.push(item.path);
        } else {
            router.push('/');
        }
    }
    //关闭全部标签
    const closeAll=()=>{
        tagsList.length=0;
        router.push('/');
    }
    //关闭其他标签
    const closeOther=()=> {
        const curItem = tagsList.filter(item => {
            return route.path === item.path;
        })
        tagsList.length=0;
        curItem.forEach(item=>{
            tagsList.push(item);
        })
        
    }
    // 设置标签
    const setTags=(route)=> {
        
        const isExist = tagsList.some(item => {
            return route.path === item.path;
        })
        if (!isExist) {
            if (tagsList.length >= 8) {
                tagsList.shift();
            }
            tagsList.push({
                title: route.meta.title,
                path: route.path,
                name: route.matched[0].components.default.name
            });
        }
        /*bus.$emit('tags', this.tagsList);*/
    }
    //设置标签
    setTags(route);
    const handleTags=(command)=> {
        command === 'other' ? closeOther() : closeAll();
    }
    //监视路由
    watch(route,(newVal,oldVal)=>{
        setTags(newVal);
    })
</script>

<style>
    .tags {
        position: relative;
        height: 30px;
        overflow: hidden;
        background: #fff;
        padding-right: 120px;
        box-shadow: 0 5px 10px #ddd;
    }

    .tags ul {
        box-sizing: border-box;
        width: 100%;
        height: 100%;
    }

    .tags-li {
        float: left;
        margin: 3px 5px 2px 3px;
        border-radius: 3px;
        font-size: 12px;
        overflow: hidden;
        cursor: pointer;
        height: 23px;
        line-height: 23px;
        border: 1px solid #e9eaec;
        background: #fff;
        padding: 0 5px 0 12px;
        vertical-align: middle;
        color: #666;
        -webkit-transition: all .3s ease-in;
        -moz-transition: all .3s ease-in;
        transition: all .3s ease-in;
    }

    .tags-li:not(.active):hover {
        background: #f8f8f8;
    }

    .tags-li.active {
        color: #fff;
        border: 1px solid #409eff;
        background-color: #409eff;
    }


    .tags-li-title {
        float: left;
        max-width: 80px;
        overflow: hidden;
        white-space: nowrap;
        text-overflow: ellipsis;
        margin-right: 5px;
        color: #666;
    }

    .tags-li.active .tags-li-title {
        color: #fff;
    }


    .tags-close-box {
        position: absolute;
        right: 0;
        top: 0;
        box-sizing: border-box;
        padding-top: 1px;
        text-align: center;
        width: 110px;
        height: 30px;
        background: #fff;
        box-shadow: -3px 0 15px 3px rgba(0, 0, 0, .1);
        z-index: 10;
    }

</style>