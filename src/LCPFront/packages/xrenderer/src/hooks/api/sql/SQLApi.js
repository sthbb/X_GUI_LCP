/**
 * @class SQL数据源的占位类
 */
export class SQLApi {
  //refApi的引用
  refApi = null;
  //观察的数据域
  scopedData = null;
  //返回的结果对象
  apiResult = null;

  //选项
  options = null;
  //配置一些基本的events注入到请求的各个阶段后续可能会用到
  events = null;

  //构造函数
  constructor(refApi, scopedData, apiResult, options, events) {
    this.refApi = refApi;
    this.scopedData = scopedData;
    this.apiResult = apiResult;
    this.options = options;
    this.events = events;
    //方便进一步传参
    this.requestMethods = new RequestMethods();
  }
  //sql api
  useApiImpl() {}
}
