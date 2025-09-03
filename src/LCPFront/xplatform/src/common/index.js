//响应编码
export const resCode={
    //正常
    normal:0,
    //异常
    exception:1,
    //业务异常
    businessException:2
}
//provide名称
export const provideNames={
    //api对应的provide名称
    apiName:'api',
    //storage对应的provide名称
    storageName:'storage',
    //响应编码对应的provide名称
    resCodeName:'resCode',
    //接口添加模式
    apiAddMode:'apiAddMode',
    //项目信息
    projectInfo:'projectInfo',
    //接口详情
    apiDetailInfo:'apiDetailinfo',
    //接口组信息
    apiGroupInfo:'apiGroupInfo',
    //缩略显示宽度
    ellipsisWidth:'ellipsisWidth',
}
//测试状态
export const testStatus={
    None:0,
    //成功
    success:1,
    //警告
    warning:2,
    //错误
    error:3,
}
//请求方式
export const reqMethod={
    get:'GET',
    post:'POST',
    put:'PUT',
    delete:'DELETE'
}
//接口新增模式
export const apiAddMode={
    openApiLink:0,
    openApiFile:1,
    manualAdd:2,
}
//选择类型
export const chooseType={
    group:0,
    tags:1,
    Api:2,
}
//事件名称
export const emitNames={
    //保存成功
    saveSuccess:'saveSuccess',
    //展开|收缩
    expandOrCollapse:"expandOrCollapse",
    //测试状态
    testStatusChange:"testStatusChange",
    //更新进度
    updateProgress:"updateProgress",
    //同步响应结果
    syncResponse:'syncResponse',
    //跳转到详情
    gotoDetail:"gotoDetail",
    //更新实例数量
    updateInstanceCount:'updateInstanceCount'
}

//字符串处理方法
export const formatMessage=(message,str)=>{
    return message.replace('$replace',str);
}

//Content-Type类型
export const reqContentType={
    //普通文件
    multipart:"multipart/form-data",
    //json
    json:"application/json",
    //minio文件
    minio:"minioFile"
}
//multipart/form-data上传头
export const multipartHeader={
    'Content-Type': 'multipart/form-data',
}

//表单参数类型
export const formDataParamType={
    //文本
    Text:'Text',
    //文件
    File:"File",
}
//是否是json判断
export const isJson = (str) => {
    if (typeof str != 'string')  // 1、传入值必须是 字符串
    {
        return false;
    }
    try {
        let obj = JSON.parse(str); // 2、仅仅通过 JSON.parse(str)，不能完全检验一个字符串是JSON格式的字符串
        if (typeof obj == 'object' && obj)   //3、还必须是 object 类型
            return true;
        else
            return false;
    }
    catch (e) {
        return false;
    }
}