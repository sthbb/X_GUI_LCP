import Axios from './customerAxios'

//获取query参数，有值才传递
const getQueryConfig=(params)=>{
    const config={
        params:Object.fromEntries(
            Object.entries(params).filter(([_,value])=>value)
        )
    }
    return config;
}
const api={
    //token设置
    token:{
        //设置token
        set(token){
            Axios.defaults.headers.common['Authorization'] = token;
        },
        //删除token
        del(){
            Axios.defaults.headers.common['Authorization'] = "";
        },
        //获取token
        get(){
            return Axios.defaults.headers.common['Authorization']
        }
    },
    //授权
    auth:{
        //获取登录url
        getOpenAuthLoginUrl(){
            return Axios.get(`/Auth/GetOpenAuthLoginUrl`);
        },
        //获取token和信息
        getTokenAndInfo(code){
            return Axios.get(`/Auth/OpenAuthenticate?code=${code}`);
        },
    },
    //项目管理
    projectManager:{
        //获取项目详情
        getProjectDetail(id){
            return Axios.get('Project?id='+id);
        },
        //删除项目
        delProject(id){
            return Axios.delete('Project?id='+id);
        },
        //新增项目
        addPrject(params){
            return Axios.post('Project',params);
        },
        //更新项目
        updateProject(params){
            return Axios.put('Project',params);
        },
        //获取项目集合
        getProjects(params){
            return Axios.get('Project/all',getQueryConfig(params));
        },
        //获取项目下拉选项
        getProjectOptions(key){
            const params={
                key
            }
            return Axios.get('Project/options',getQueryConfig(params));
        },
        //获取新增方式
        getProjectInfo(projectId){
            const params={
                projectId
            }
            return Axios.get('Project/info',getQueryConfig(params));
        },
        //创建项目副本
        copyProject(params){
            return Axios.post('Project/copy',params);
        },
        //根据名称获取项目
        getProjectByName(name){
            const params={
                name
            }
            return Axios.get('Project/name',getQueryConfig(params));
        }
    },
    apiManager:{
        //获取项目详情
        getApiDetail(id){
            return Axios.get('Api?id='+id);
        },
        //手动新增接口
        manualAddApi(params,config){
            return Axios.post('Api/manual',params,config);
        },
        //更新接口
        updateApi(params){
            return Axios.put('Api',params);
        },
        //获取接口折叠数据
        getApis(params){
            return Axios.get('Api/all',getQueryConfig(params));
        },
        //删除接口
        delApis(params){
            return Axios.post('Api/multiDel',params);
        },
        //通过openapi3.0链接地址创建接口
        createApiByLink(params){
            return Axios.post('Api/link',params);
        },
        //通过openapi3.0文件创建接口
        createApiByFile(params,config){
            return Axios.post('Api/file',params,config);
        },
        //保存通用设置
        saveCommonSettings(params){
            return Axios.post('Api/settings',params);
        },
        //获取通用设置
        getCommonSettings(params){
            return Axios.get('Api/settings',getQueryConfig(params));
        },
        //获取token
        getToken(params){
            return Axios.post('Api/token',params);
        },
        //获取测试用例详情
        getTestInstancesDetail(id){
            return Axios.get('Api/testinstance?id='+id);
        },
        //获取测试用例
        getTestInstances(params){
            return Axios.get('Api/testinstance/all',getQueryConfig(params));
        },
        //新增测试用例
        addTestInstances(params,config){
            return Axios.post('Api/testinstance',params,config);
        },
        //更新测试用例
        updateTestInstances(params,config,){
            return Axios.put('Api/testinstance',params,config);
        },
        //更新测试用例
        delTestInstances(id){
            return Axios.delete('Api/testinstance?id='+id);
        },
        //清空api选择
        clearApiChoose(params,config){
            return Axios.get('Api/clear?unload=t',getQueryConfig(params),config);
        },
        //接口测试
        test(params){
            return Axios.post('Api/test',params);
        },
        //清空最新实例选择
        clearInstanceChoose(params,config){
            return Axios.get('Api/testinstance/clear?unload=t',getQueryConfig(params),config);
        },
        //获取最新实例选择
        getLastInstanceChoose(params){
            return Axios.get('Api/testinstance/lastchoose',getQueryConfig(params));
        },
        //测试实例测试
        instanceTest(params,config){
            return Axios.post('Api/testinstance/test?unload=t',params,config);
        },
        //获取接口对应的测试实例信息
        getInstanceInfos(params,config){
            return Axios.post('Api/testinstance/instanceinfos?unload=t',params,config);
        },
        //创建接口历史
        createApiChooseHist(params,config)
        {
            return Axios.post('Api/choosehist?unload=t',params,config);
        },
         //获取实例测试历史
         getTestHistory(params)
         {
             return Axios.get('Api/testinstance/hist',getQueryConfig(params));
         },
         //获取接口响应
         getApiReponse(params){
            return Axios.get('Api/response',getQueryConfig(params));
         },
         //上传到minio
         uploadMinIO(url,params,config){
            return Axios.put(url,params,config);
         },
         //创建测试历史
         createInstanceTestHist(params,config){
            return Axios.post('Api/testinstance/hist',params,config);
         },
         //创建接口组
         createApiGroup(params,config){
            return Axios.post('Api/group',params,config);
         },
         //修改接口组
         updateApiGroup(params){
            return Axios.put('Api/group',params);
         },
         //获取接口组
         getApiGroupDetail(id){
            return Axios.get('Api/group?id='+id);
         },
         //获取所有接口组
         getApiGroups(params){
            return Axios.get('Api/group/all',getQueryConfig(params));
         },
         //删除接口组
         delApiGroup(params){
            return Axios.delete('Api/group',params);
         },
         //获取接口组选项
         getApiGroupOptions(params){
            return Axios.get('Api/group/options',getQueryConfig(params));
         }
    }

}

export default api;
