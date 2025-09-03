using GraphQL;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Readers;
using Minio.Exceptions;
using Minio;
using Namotion.Reflection;
using Nebula.Next.Common.Extensions;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using NJsonSchema;
using System;
using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using TNT.Engine;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Services.Base;
using XPlatform.WebApi.Utils;
using Microsoft.AspNetCore.Http;
using Minio.DataModel;
using System.Security.AccessControl;

namespace XPlatform.WebApi.Services
{
    public class ApiService : BaseService, IApiService
    {

        private readonly RedisKey _apiRedisKey = RedisKey.Cache_ApiList;
        private readonly IInstanceChooseService _instanceChooseService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IInstanceTestHistService _instanceTestHistService;

        public ApiService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic,
            IOptions<AppSettings> options,
            IHttpClientFactory httpClientFactory,
            IInstanceChooseService instanceChooseService,
            IInstanceTestHistService instanceTestHistService,
            ServiceInfo serviceInfo,
            Log log) : base(httpContextAccessor, basic, options,serviceInfo,log)
        {
            _httpClientFactory = httpClientFactory;
            _instanceChooseService = instanceChooseService;
            _instanceTestHistService = instanceTestHistService;
        }
        /// <summary>
        /// 创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> CreateAsync(CreateManualApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //进行验证
            var validateRes = ValidatePath(input.ProjectId, input.ReqMethod, input.Path, input.ApiGroupId);
            if (validateRes)
            {
                return AbnormalRes(res, CommonConstants.API_REQUEST_METHOD_PATH_EXISTS);
            }
            //将传进来的dto转换为实体
            var api = (Api)input;
            //当前时间
            var currentTime = DateTime.Now;
            api.ID = Guid.NewGuid().ToString();
            api.CREATE_TIME = currentTime;
            api.CREATE_USER = UserId;
            EventInfoSetting(api, OperateEvent.Create, currentTime);

            try
            {
                await FormDataParamsUtil.FormDataProcess(GetConfigDataPath(), input.FormDataParams);
                api.FORM_DATA = JsonConvert.SerializeObject(input.FormDataParams);
                res.Data = tnt.Insert(api);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiRedisKey, api.ID, JsonConvert.SerializeObject(api));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }
        /// <summary> 
        /// 获取api详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<ApiDetailDto>> GetAsync(GetApiDetailInput input)
        {
            var res = new ResOutput<ApiDetailDto>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var api = GetModel<Api>(_apiRedisKey, input.Id);
                if (api == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.API_NOT_EXISTS);

                }
                res.Data = (ApiDetailDto)api;
                return Task.FromResult(res);

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取接口列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<List<ApiCollapseDto>>> GetAllAsync(GetApisInput input)
        {
            var res = new ResOutput<List<ApiCollapseDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的接口
                var apiEnumerables = _basic.RedisValEnumerable<Api>(_apiRedisKey);
                Expression<Func<Api, bool>> redisFilter = w => w.PROJECT_ID == input.ProjectId;
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    redisFilter = redisFilter.And(w => w.PATH.Contains(input.Key));
                }
                if (apiEnumerables.Any(redisFilter.Compile()))
                {
                    //分组查询Tags
                    res.Data = apiEnumerables.Where(redisFilter.Compile()).GroupBy(g => g.TAGS).Select(s => new ApiCollapseDto
                    {
                        IsChecked = false,
                        Tags = s.Key
                    }).OrderBy(o => o.Tags).ToList();
                    var redisFilterDatas = apiEnumerables.Where(redisFilter.Compile()).Select(s => s).ToList();
                    //查询Tags下面的接口详情
                    res.Data.ForEach(s =>
                    {
                        s.Details = redisFilterDatas.Where(w => w.TAGS == s.Tags).Select(s => GetApiCollapseDetailData(s)).OrderBy(o=>o.Path).ToList();
                    });
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("PROJECT_ID",OperatorType.Equal, input.ProjectId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    dbFilters.Add(("PATH", OperatorType.Like, input.Key));
                }
                var dbFilterDatas = tnt.SelectByOperator<Api>(dbFilters.ToArray());
                res.Data = dbFilterDatas.GroupBy(g => g.TAGS).Select(s => new ApiCollapseDto {
                    IsChecked = false,
                    Tags = s.Key
                }).OrderBy(o => o.Tags).ToList();
                //查询Tags下面的接口详情
                res.Data.ForEach(s =>
                {
                    s.Details = dbFilterDatas.Where(w => w.TAGS == s.Tags).Select(s => GetApiCollapseDetailData(s)).OrderBy(o => o.Path).ToList();
                });
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取接口折叠详情数据
        /// </summary>
        /// <param name="api"></param>
        /// <returns></returns>
        private ApiCollapseDetailDto GetApiCollapseDetailData(Api api)
        {
            return new ApiCollapseDetailDto
            {
                Id = api.ID,
                Path = api.PATH,
                ReqMethod = api.REQ_METHOD,
                IsChecked = false,
                Status = TestStatus.None,
                IsDisabled=api.CONTENT_TYPE==CommonConstants.MIN_IO,
                AddMode = api.ADD_MODE,
            };
        }

        /// <summary>
        /// 更新接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> UpdateAsync(UpdateApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //先从redis中获取
            var api = GetModel<Api>(_apiRedisKey, input.Id);
            if (api == null)
            {
                return AbnormalRes(res, CommonConstants.API_NOT_EXISTS);
            }
            //进行验证
            var validateRes = ValidatePath(input.ProjectId, input.ReqMethod, input.Path,api.API_GROUP_ID, input.Id);
            if (validateRes)
            {
                return AbnormalRes(res, CommonConstants.API_REQUEST_METHOD_PATH_EXISTS);
            }
            //赋值修改
            api.TAGS = input.Tags;
            api.REQ_METHOD = input.ReqMethod;
            api.PATH = input.Path;
            api.QUERY_PARAMS = input.QueryParams;
            api.CONTENT_TYPE = input.ContentType;
            api.BODY = input.Body;
            EventInfoSetting(api, OperateEvent.Update);
            try
            {
                var configDataPath = GetConfigDataPath();
                var hisFormData = api.FORM_DATA;
                await FormDataParamsUtil.FormDataProcess(configDataPath, input.FormDataParams);
                //FormDataParamsUtil.ProcessHisFile(configDataPath, hisFormData, input.FormDataParams);
                api.FORM_DATA= JsonConvert.SerializeObject(input.FormDataParams);
                res.Data = tnt.Update(api);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiRedisKey, api.ID, JsonConvert.SerializeObject(api));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }

        /// <summary>
        /// 判断路径是否重复
        /// </summary>
        /// <param name="projectId">接口编号</param>
        /// <param name="path">路径</param>
        /// <param name="reqMethod">请求方式</param>
        /// <param name="apiGroupId">接口组编号</param>
        /// <param name="id">接口编号</param>
        /// <returns></returns>
        private bool ValidatePath(string projectId, string reqMethod, string path,string apiGroupId, string id = null)
        {
            //先获取缓存数据中的接口
            var apiEnumerables = _basic.RedisValEnumerable<Api>(_apiRedisKey);
            Expression<Func<Api, bool>> redisFilter = w => w.PROJECT_ID == projectId && w.REQ_METHOD == reqMethod && w.PATH == path&&w.API_GROUP_ID==apiGroupId && w.IS_DELETE == false.ToString();
            if (!string.IsNullOrWhiteSpace(id))
            {
                redisFilter = redisFilter.And(w => w.ID != id);
            }
            if (apiEnumerables.Any(redisFilter.Compile()))
            {
                return true;
            }
            //如果redis不存在继续查数据库
            var dbFilter = new List<ValueTuple<string, OperatorType, object>>
            {
                ("PROJECT_ID",OperatorType.Equal,projectId),
                ("API_GROUP_ID",OperatorType.Equal,apiGroupId),
                ("REQ_METHOD",OperatorType.Equal,reqMethod),
                ("PATH", OperatorType.Equal, path),
                ("IS_DELETE", OperatorType.Equal, false.ToString())
            };
            if (!string.IsNullOrWhiteSpace(id))
            {
                dbFilter.Add(("ID", OperatorType.NotEqual, id));
            }
            return tnt.SelectByOperator<Api>(dbFilter.ToArray()).Any();
        }

        /// <summary>
        /// 删除多个接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> DeleteAsync(List<DeleteApiDto> input)
        {
            //不存在的接口信息
            var notExistsApis = new List<DeleteApiDto>();
            //存在的接口
            var existsApis = new List<Api>();
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                input.ForEach(d =>
                {
                    var api = GetModel<Api>(_apiRedisKey, d.Id);
                    if (api == null)
                    {
                        notExistsApis.Add(d);
                    }
                    else
                    {
                        existsApis.Add(api);
                    }
                });
                var existsApiIds = existsApis.Select(s => s.ID).ToList();
                var updParams = new Dictionary<string, object> {
                    { "IS_DELETE",true.ToString()},
                    { "EVENT_NAME",OperateEvent.Delete.ToString()},
                    { "EVENT_TIME",DateTime.Now},
                    { "EVENT_USER",UserId},
                };
                var apiWhere = new ValueTuple<string, OperatorType, object>[] {
                    ("ID", OperatorType.In, existsApiIds)
                };
                //获取更新api语句
                var updateApiSql = tnt.GetBean<Api>().GetSpliceUpdateSql(tnt.GetTableName<Api>(), updParams, apiWhere);
                var transHelper = new TransactionHelper();
                var paras = new List<ValueTuple<string, OperatorType, object>> {
                    ("ID", OperatorType.In, existsApiIds),
                    ( "IS_DELETE",OperatorType.Equal,true.ToString()),
                    ( "EVENT_NAME",OperatorType.Equal,OperateEvent.Delete.ToString()),
                    ( "EVENT_TIME",OperatorType.Equal,DateTime.Now),
                    ("EVENT_USER",OperatorType.Equal,UserId)
                };
                transHelper.AddSqlTransByOperator(appSettings.ConnStr.DataBase.Key, updateApiSql, paras.ToArray());
                AddUpdTestInstance(transHelper, existsApiIds,updParams);
                if (transHelper.RunTransaction()>0)
                {
                    existsApis.ForEach(api => {
                        _basic.DelRedis(_apiRedisKey, api.ID);
                    });
                    DelRedisTestInstance(existsApiIds);
                    if (notExistsApis.Count > 0)
                    {
                        if (input.Count == notExistsApis.Count)
                        {
                            ResSetting(res, BusinessCode.BusinessException, string.Format("以下接口路径{0}不存在,删除失败", string.Join(",", notExistsApis.Select(s => s.Path).ToArray())));
                        }
                        else
                        {
                            ResSetting(res, BusinessCode.BusinessException, string.Format("以下接口路径{0}不存在,删除失败，其余存在的已删除成功", string.Join(",", notExistsApis.Select(s => s.Path).ToArray())));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 新增测试实例更新
        /// </summary>
        /// <param name="transHelper"></param>
        /// <param name="apiIds"></param>
        /// <param name="updParams"></param>
        private void AddUpdTestInstance(TransactionHelper transHelper,List<string> apiIds,Dictionary<string,object> updParams)
        {
            var apiInstanceWhere = new ValueTuple<string, OperatorType, object>[] {
                    ("API_ID", OperatorType.In,apiIds)
                };
            //获取更新实例语句
            var updateApiInstanceSql = tnt.GetBean<ApiTestInstance>().GetSpliceUpdateSql(tnt.GetTableName<ApiTestInstance>(), updParams, apiInstanceWhere);
            var paras = new List<ValueTuple<string, OperatorType, object>> {
                    ("API_ID", OperatorType.In, apiIds),
                    ( "IS_DELETE",OperatorType.Equal,true.ToString()),
                    ( "EVENT_NAME",OperatorType.Equal,OperateEvent.Delete.ToString()),
                    ( "EVENT_TIME",OperatorType.Equal,DateTime.Now),
                    ("EVENT_USER",OperatorType.Equal,UserId)
                };
            transHelper.AddSqlTransByOperator(appSettings.ConnStr.DataBase.Key, updateApiInstanceSql, paras.ToArray());
        }

        /// <summary>
        /// 删除redis中的测试实例
        /// </summary>
        /// <param name="apiIds"></param>
        private void DelRedisTestInstance(List<string> apiIds)
        {
            var apiInstances = GetApiTestInstancesByApiIds(apiIds);
            if (apiInstances != null && apiInstances.Count > 0)
            {
                apiInstances.ForEach(i =>
                {
                    _basic.DelRedis(RedisKey.Cache_ApiTestInstance, i.ID);
                });
            }
        }

        /// <summary>
        /// 获取测试实例
        /// </summary>
        /// <param name="apiIds"></param>
        /// <returns></returns>
        private List<ApiTestInstance> GetApiTestInstancesByApiIds(List<string> apiIds)
        {
            var instanceEnumerables = _basic.RedisValEnumerable<ApiTestInstance>(RedisKey.Cache_ApiTestInstance);
            Expression<Func<ApiTestInstance, bool>> redisFilter = w => apiIds.Contains(w.API_ID) && w.IS_DELETE == false.ToString();
            var apiInstances = instanceEnumerables.Where(redisFilter.Compile()).ToList();
            if (apiInstances == null || apiInstances.Count == 0)
            {
                apiInstances=tnt.SelectByOperator<ApiTestInstance>(("API_ID", OperatorType.In, apiIds), ("IS_DELETE", OperatorType.Equal, false.ToString()));
            }
            return apiInstances;
        }

        /// <summary>
        /// 通过openapi3.0链接地址创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResOutput<bool>> CreateApiByLinkAsync(CreateLinkApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //httpClient
                using var httpClient = new HttpClient();

                using HttpResponseMessage response = await httpClient.GetAsync(input.Link);

                if (!response.IsSuccessStatusCode)
                {
                    return AbnormalRes(res, "请求失败，请确认链接地址有效后再试");
                }

                //拿到响应内容
                var jsonContent = await response.Content.ReadAsStringAsync();
                var errMsgs = ValidateOpenApiSchema(jsonContent);
                //验证是否符合openapi规范
                if (errMsgs.Any())
                {
                    return AbnormalRes(res, "请求内容不符合，openapi3.0规范，错误信息如下:" + string.Join(",", errMsgs));
                }
                CreateApiByJson(jsonContent, input.ProjectId, ApiAddMode.OpenApiLink, res);

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return res;

        }

        /// <summary>
        /// 通过openapi3.0文件创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResOutput<bool>> CreateApiByFileAsync(CreateFileApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //读取文件中的内容
                var jsonContent = string.Empty;
                using (var streamReader = new StreamReader(input.ApiFile.OpenReadStream()))
                {
                    jsonContent = await streamReader.ReadToEndAsync();
                }
                var errMsgs = ValidateOpenApiSchema(jsonContent);
                //验证是否符合openapi规范
                if (errMsgs.Any())
                {
                    return AbnormalRes(res, "请求内容不符合，openapi3.0规范，错误信息如下:" + string.Join(",", errMsgs));
                }
                CreateApiByJson(jsonContent, input.ProjectId, ApiAddMode.OpenApiFile, res);

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return res;

        }

        /// <summary>
        /// 验证json内容是否符合openapi3.0规范
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <returns></returns>
        private IList<string> ValidateOpenApiSchema(string jsonContent)
        {
            //首先验证内容是否符合openapi3.0规范
            var openapiSchema = JSchema.Parse(File.ReadAllText("openapi3.0-schema.json"));
            //将json内容转换为JsonObject
            var openApiJson = JObject.Parse(jsonContent);
            openApiJson.IsValid(openapiSchema, out IList<string> errMsgs);
            return errMsgs;
        }

        /// <summary>
        /// 根据openapiJsonx新增接口
        /// </summary>
        /// <param name="openapiJson"></param>
        /// <param name="projectId"></param>
        /// <param name="apiAddMode"></param>
        /// <param name="res"></param>
        /// <returns></returns>
        private void CreateApiByJson(string openapiJson, string projectId, ApiAddMode apiAddMode, ResOutput<bool> res)
        {
            var transHelper = new TransactionHelper();
            var apis = GetCreateApis(openapiJson, apiAddMode);
            //检查已存在的api则更新
            //先获取缓存数据中的接口
            var apiEnumerables = _basic.RedisValEnumerable<Api>(_apiRedisKey);
            Expression<Func<Api, bool>> redisFilter = w => w.PROJECT_ID == projectId;
            if (apiEnumerables.Any(redisFilter.Compile()))
            {
                ProcessApis(transHelper, apis, apiEnumerables.Where(redisFilter.Compile()), projectId, res);
                return;
            }
            //如果redis查询数量为0则继续查数据库
            var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("PROJECT_ID",OperatorType.Equal, projectId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
            var dbFilterDatas = tnt.SelectByOperator<Api>(dbFilters.ToArray());
            //真正不存在则新增
            if (dbFilterDatas.Count == 0)
            {
                var nowTime = DateTime.Now;
                //循环api初始化信息
                apis.ForEach(api =>
                {
                    api.ID = Guid.NewGuid().ToString();
                    api.PROJECT_ID = projectId;
                    api.CREATE_TIME = nowTime;
                    api.CREATE_USER = UserId;
                    EventInfoSetting(api, OperateEvent.Create, nowTime);
                    transHelper.AddInsertTrans(api);
                });
                //查找已存在的接口数据
                res.Data = transHelper.RunTransaction() > 0;
                if (res.Data)
                {
                    apis.ForEach(api =>
                    {
                        //同步缓存
                        _basic.SetRedis(_apiRedisKey, api.ID, JsonConvert.SerializeObject(api));
                    });
                }
            }
            else
            {
                ProcessApis(transHelper, apis, dbFilterDatas, projectId, res);
            }
        }
        /// <summary>
        /// 处理api,修改存在的记录，新增记录，删除记录，
        /// </summary>
        /// <param name="transHelper"></param>
        /// <param name="apis"></param>
        /// <param name="apiEnumerables"></param>
        /// <param name="projectId"></param>
        /// <param name="res"></param>
        private void ProcessApis(TransactionHelper transHelper, List<Api> apis, IEnumerable<Api> apiEnumerables, string projectId, ResOutput<bool> res)
        {
            var updateRedisApis = new List<Api>();
            var addRedisApis = new List<Api>();
            //查询要修改的接口
            var updateApiEnumerables = apiEnumerables.Where(w => apis.Select(s => s.REQ_METHOD + s.PATH).Contains(w.REQ_METHOD + w.PATH));
            var nowTime = DateTime.Now;
            //循环迭代器更新
            foreach (var api in updateApiEnumerables)
            {
                var newApi = apis.First(w => w.REQ_METHOD == api.REQ_METHOD && w.PATH == api.PATH);
                api.QUERY_PARAMS = newApi.QUERY_PARAMS;
                api.CONTENT_TYPE = newApi.CONTENT_TYPE;
                api.BODY = newApi.BODY;
                api.RESPONSE = newApi.RESPONSE;
                api.FILE_PARAM_NAME = newApi.FILE_PARAM_NAME;
                api.FORM_DATA= newApi.FORM_DATA;
                EventInfoSetting(api, OperateEvent.Update, nowTime);
                transHelper.AddUpdateTrans(api);
                updateRedisApis.Add(api);
            }
            //查询需要新增的接口
            var addApiEnumerables = apis.Where(w => !apiEnumerables.Select(s => s.REQ_METHOD + s.PATH).Contains(w.REQ_METHOD + w.PATH));
            //循环迭代器新增
            foreach (var api in addApiEnumerables)
            {
                api.ID = Guid.NewGuid().ToString();
                api.PROJECT_ID = projectId;
                api.CREATE_TIME = nowTime;
                api.CREATE_USER = UserId;
                EventInfoSetting(api, OperateEvent.Create, nowTime);
                transHelper.AddInsertTrans(api);
                addRedisApis.Add(api);
            }
            //查询需要删除的接口
            var delApiEnumerables = apiEnumerables.Where(w => !apis.Select(s => s.REQ_METHOD + s.PATH).Contains(w.REQ_METHOD + w.PATH));
            var delApiEnumerator = delApiEnumerables.GetEnumerator();
            //循环迭代器新增
            while (delApiEnumerator.MoveNext())
            {
                var api = delApiEnumerator.Current;
                api.IS_DELETE = true.ToString();
                EventInfoSetting(api, OperateEvent.Delete, nowTime);
                transHelper.AddUpdateTrans(api);
            }
            var updParams = new Dictionary<string, object> {
                    { "IS_DELETE",true.ToString()},
                    { "EVENT_NAME",OperateEvent.Delete.ToString()},
                    { "EVENT_TIME",DateTime.Now},
                    { "EVENT_USER",UserId},
                };
            var delApiIds = delApiEnumerables.Select(s => s.ID).ToList();
            //新增接口对应的删除实例
            AddUpdTestInstance(transHelper, delApiIds, updParams);
            res.Data = transHelper.RunTransaction() > 0;
            if (res.Data)
            {
                //循环更新redisApi
                updateRedisApis.ForEach(api =>
                {
                    _basic.SetRedis(_apiRedisKey, api.ID, JsonConvert.SerializeObject(api));
                });

                //循环新增redis
                addRedisApis.ForEach(api =>
                {
                    _basic.SetRedis(_apiRedisKey, api.ID, JsonConvert.SerializeObject(api));
                });
                delApiEnumerator = delApiEnumerables.GetEnumerator();
                //循环迭代器删除redis
                while (delApiEnumerator.MoveNext())
                {
                    var api = delApiEnumerator.Current;
                    _basic.DelRedis(_apiRedisKey, api.ID);
                }
                DelRedisTestInstance(delApiIds);
            }
        }

        /// <summary>
        /// 根据openapiJson获取创建的接口对象
        /// </summary>
        /// <param name="openapiJson"></param>
        /// <param name="apiAddMode"></param>
        /// <returns></returns>
        private List<Api> GetCreateApis(string openapiJson, ApiAddMode apiAddMode)
        {
            var createApis = new List<Api>();

            // 创建 OpenAPIReader
            var reader = new OpenApiStreamReader();

            // 解析 OpenAPI 3.0 JSON
            var document = reader.Read(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(openapiJson)), out var diagnostic);

            // 输出路径和操作信息
            foreach (var path in document.Paths)
            {
                //参数集合
                var queryParams = new List<string>();
                foreach (var operationMapping in path.Value.Operations)
                {
                    var operationType = operationMapping.Key;
                    var operation = operationMapping.Value;
                    var addFlag = true;
                    // 处理请求参数
                    foreach (var parameter in operation.Parameters)
                    {
                        //如果参数不在query里面则设置新增标记为false，该接口不处理
                        if (parameter.In != ParameterLocation.Query)
                        {
                            addFlag = false;
                            break;
                        }
                        queryParams.Add(string.Format("{0}=", parameter.Name));
                    }
                    if (!addFlag)
                    {
                        //参数不是query则跳过
                        continue;
                    }
                    var requestBody = operation.RequestBody;
                    var createApi = new Api
                    {
                        TAGS = operation.Tags.First().Name,
                        PATH = path.Key,
                        REQ_METHOD = operationType.ToString(),
                        ADD_MODE = apiAddMode,
                    };
                    var jsonContentType = CommonConstants.APPLICATION_JSON;
                    var fileContentType = CommonConstants.MULTIPART_FORM_DATA;
                    var httpMethod = operationType.ToString().ToLower();
                    // 处理请求体
                    if (requestBody != null&& httpMethod != HttpMethod.Get.ToString().ToLower())
                    {
                        var content = requestBody.Content;
                        if (content.ContainsKey(jsonContentType))
                        {
                            //查找content下为application/json的值
                            var appJson = content[jsonContentType];
                            createApi.CONTENT_TYPE = jsonContentType;
                            createApi.BODY = OpenApiBodyJsonHelper.GenerateJsonStr(appJson.Schema.Properties);
                        }
                        else if (content.ContainsKey(fileContentType))
                        {
                            var appFile = content[fileContentType];
                            createApi.CONTENT_TYPE = fileContentType;
                            //获取到json字符串然后将字符串转成表单参数对应的json字符串
                            var jToken = JToken.Parse(OpenApiBodyJsonHelper.GenerateJsonStr(appFile.Schema.Properties));
                            var sbBuilder = new StringBuilder();
                            var sw = new StringWriter(sbBuilder);
                            using var writer = new JsonTextWriter(sw);
                            writer.WriteStartArray();
                            JsonHelper.GetMultipartFormDataJsonStr(writer, jToken);
                            writer.WriteEndArray();
                            createApi.FORM_DATA = sw.ToString();
                        }
                    }
                    else
                    {
                        if(httpMethod == HttpMethod.Delete.ToString().ToLower())
                        {
                            continue;
                        }
                        createApi.QUERY_PARAMS = queryParams.Count > 0 ? string.Format("?{0}", string.Join("&", queryParams)) : string.Empty;
                        createApi.BODY = string.Empty;
                    }
                    //获取响应结构
                    var responses=operation.Responses;
                    var responseDtos = new List<ApiReponseDto>();
                    foreach (var key in responses.Keys)
                    {
                        var openApiRes = responses[key];
                        var responseDto = new ApiReponseDto {
                            Code = key,
                            Description = openApiRes.Description,
                            Contents = new List<Content>()
                        };
                        if (openApiRes.Content != null&& openApiRes.Content.ContainsKey(jsonContentType))
                        {
                            var jsonSchema = openApiRes.Content[jsonContentType].Schema;
                            var jsonStr = string.Empty;
                            if (jsonSchema.Items == null)
                            {
                                if (jsonSchema.Type == "object")
                                {
                                    jsonStr = "{}";
                                }
                            }
                            else
                            {
                                jsonStr = OpenApiBodyJsonHelper.GenerateJsonStr(jsonSchema.Items.Properties);
                                if (!string.IsNullOrWhiteSpace(jsonStr) && jsonSchema.Type == CommonConstants.ARRAY)
                                {
                                    jsonStr = $"[{jsonStr}]";
                                }
                            }
                           
                            responseDto.Contents.Add(new Content
                            {
                                MediaType = jsonContentType,
                                ExampleValue = jsonStr
                            });
                        }
                        responseDtos.Add(responseDto);
                    }
                    createApi.RESPONSE = JsonConvert.SerializeObject(responseDtos);
                    createApis.Add(createApi);

                }
            }
            return createApis;
        }

        /// <summary>
        /// 将请求头字符串转换为Dictionary
        /// </summary>
        /// <param name="headerString"></param>
        /// <returns></returns>
        private Dictionary<string, string> ParseHeaderDictionary(string headerString)
        {
            var headers = new Dictionary<string, string>();

            string[] lines = headerString.Split(new[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                int index = line.IndexOf(':');
                if (index > 0)
                {
                    string key = line.Substring(0, index).Trim();
                    string value = line.Substring(index + 1).Trim();
                    headers[key] = value;
                }
            }

            return headers;
        }

        /// <summary>
        /// 实例测试
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<HttpStatusCode>> InstanceTestAsync(InstanceTestDto input)
        {
            var res = new ResOutput<HttpStatusCode>
            {
                Code = BusinessCode.Normal,
            };
            var fsDatas = new List<FileStream>();
            try
            {
                //是否同步接口响应
                var isSyncReponse = false;
                //获取接口
                var api = GetModel<Api>(_apiRedisKey, input.ApiId);
                if (api == null)
                {
                    return AbnormalRes(res, CommonConstants.API_NOT_EXISTS);
                }
                //查询接口对应的接口组
                var apiGroup = GetModel<ApiGroup>(RedisKey.Cache_ApiGroup, api.API_GROUP_ID);
                if (apiGroup == null)
                {
                    return AbnormalRes(res, CommonConstants.API_GROUP_NOT_EXISTS);
                }
                var projectId = api.PROJECT_ID;
                //获取项目
                var project = GetModel<Project>(RedisKey.Cache_Project, projectId);
                if (project == null)
                {
                    return AbnormalRes(res, CommonConstants.PROJECT_NOT_EXISTS);
                }

                //查询接口对应的实例
                var apiInstance = GetModel<ApiTestInstance>(RedisKey.Cache_ApiTestInstance, input.InstanceId);
                if (apiInstance == null)
                {
                    return AbnormalRes(res, CommonConstants.INSTANCE_NOT_EXISTS);
                }
                
                var serverProxy = apiGroup.SERVER_PROXY;
                //查询接口组对应的通用设置
                var commonSettings = GetCommonSettings(apiInstance.PROJECT_ID,apiInstance.API_GROUP_ID);
                if (commonSettings == null)
                {
                    //查询项目对应的通用设置
                    commonSettings= GetCommonSettings(apiInstance.PROJECT_ID, CommonConstants.ALL);
                    if (commonSettings == null)
                    {
                        return AbnormalRes(res, CommonConstants.COMMON_SETTINGS_NOT_EXISTS);
                    }
                }
                //如果接口组对应的代理为空则默认为项目的服务代理
                if (string.IsNullOrWhiteSpace(serverProxy))
                {
                    serverProxy = project.SERVER_PROXY;
                }                
                var translationHelper = new TransactionHelper();
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.BaseAddress = new Uri(serverProxy);
                var headerDics = ParseHeaderDictionary(commonSettings.REQ_HEADERS);
                //新增请求头
                foreach (var key in headerDics.Keys)
                {
                    if (key.ToLower() != CommonConstants.CONTENT_TYPE)
                    {
                        httpClient.DefaultRequestHeaders.Add(key, headerDics[key]);
                    }
                }
                //获取实例请求方式
                var httpMethod = new HttpMethod(apiInstance.REQ_METHOD);
                var pathBuilder = new StringBuilder();
                pathBuilder.Append(apiInstance.PATH);
                if (!string.IsNullOrWhiteSpace(apiInstance.QUERY_PARAMS))
                {
                    //路径结束没带问号和参数开始没带问号
                    if (!apiInstance.PATH.EndsWith(CommonConstants.QUESTION_MARK) && !apiInstance.QUERY_PARAMS.StartsWith(CommonConstants.QUESTION_MARK))
                    {
                        pathBuilder.Append(CommonConstants.QUESTION_MARK);
                    }
                    //路径和参数都带问号
                    else if (apiInstance.PATH.EndsWith(CommonConstants.QUESTION_MARK) && apiInstance.QUERY_PARAMS.StartsWith(CommonConstants.QUESTION_MARK))
                    {
                        pathBuilder = pathBuilder.Replace(CommonConstants.QUESTION_MARK, "");
                    }
                    pathBuilder.Append(apiInstance.QUERY_PARAMS);

                }
                var requestMsg = new HttpRequestMessage(httpMethod, pathBuilder.ToString());
                HttpResponseMessage response = null;
                //如果存在body并且请求方式不等于get和delete
                if (httpMethod != HttpMethod.Get)
                {
                    if (!string.IsNullOrEmpty(apiInstance.BODY))
                    {
                        requestMsg.Content = new StringContent(apiInstance.BODY);
                        requestMsg.Content.Headers.ContentType = new MediaTypeHeaderValue(apiInstance.CONTENT_TYPE);
                        response = await httpClient.SendAsync(requestMsg);
                    }
                    else if (!string.IsNullOrEmpty(apiInstance.FORM_DATA) && apiInstance.FORM_DATA != "null")
                    {
                        var formDataParams = JsonConvert.DeserializeObject<List<FormDataParam>>(apiInstance.FORM_DATA);
                        if (httpMethod == HttpMethod.Post)
                        {
                            var boundary = "---------------" + DateTime.Now.Ticks.ToString("x");
                            MultipartFormDataContent formData = new(boundary);
                            formDataParams.ForEach(p =>
                            {
                                if (p.ParamType == CommonConstants.FORM_DATA_FILE)
                                {
                                    var fs = File.Open(Path.Combine(GetConfigDataPath(), p.ParamValue), FileMode.Open, FileAccess.Read);
                                    fsDatas.Add(fs);
                                    formData.Add(new StreamContent(fs, (int)fs.Length), p.ParamName, Path.GetFileName(p.ParamValue));
                                }
                                else
                                {
                                    formData.Add(new StringContent(p.ParamValue, Encoding.UTF8), p.ParamName);
                                }
                            });
                            var contentType = new MediaTypeHeaderValue(apiInstance.CONTENT_TYPE);
                            contentType.Parameters.Add(new NameValueHeaderValue(CommonConstants.BOUNDARY, boundary));
                            requestMsg.Content = formData;
                            requestMsg.Content.Headers.ContentType = contentType;
                            response = await httpClient.SendAsync(requestMsg);
                        }
                        else if (httpMethod == HttpMethod.Put)
                        {
                            //获取minio上传链接
                            var minioClient = new MinioClient()
                                             .WithEndpoint(commonSettings.MINIO_END_POINT, int.Parse(commonSettings.MINIO_PORT))
                                             .WithCredentials(commonSettings.MINIO_ACCESS_KEY, commonSettings.MINIO_SECRET_KEY)
                                             .Build();
                            var args = new PresignedPutObjectArgs()
                                                              .WithBucket(commonSettings.MINIO_BUCKET)
                                                              .WithObject(formDataParams[0].ParamValue)
                                                              .WithExpiry(60 * 5);
                            requestMsg.RequestUri = new Uri(await minioClient.PresignedPutObjectAsync(args));
                            
                            httpClient.DefaultRequestHeaders.Remove(CommonConstants.AUTHORIZATION);
                            var formData = new MultipartFormDataContent();
                            using var fs = File.Open(Path.Combine(GetConfigDataPath(), formDataParams[1].ParamValue), FileMode.Open, FileAccess.Read);
                            formData.Add(new StreamContent(fs, (int)fs.Length), "file", formDataParams[1].ParamName);
                            requestMsg.Content = formData;
                            response = await httpClient.SendAsync(requestMsg);
                        }
                        
                    }
                }
                else
                {
                    response = await httpClient.SendAsync(requestMsg);
                }
                // 读取响应内容
                var responseBody = string.Empty;
                var responseMeidaType = response?.Content.Headers?.ContentType?.MediaType;
                //判断如果响应对应的content-type为application/octet-stream则响应头默认为字符串
                if (responseMeidaType == "application/octet-stream")
                {
                    responseBody = "This request has no  response data available";
                }
                else
                {
                    responseBody = await response.Content.ReadAsStringAsync();
                    //手动新增并且响应为空则同步响应结果
                    if (api.ADD_MODE == ApiAddMode.ManualAdd && string.IsNullOrEmpty(api.RESPONSE)&&!string.IsNullOrWhiteSpace(responseBody))
                    {
                        isSyncReponse = true;
                        var jToken = JToken.Parse(responseBody);
                        var sbBuilder = new StringBuilder();
                        var sw = new StringWriter(sbBuilder);
                        using var writer = new JsonTextWriter(sw);
                        JsonHelper.GetJsonStr(writer, jToken);
                        var apiReponse = new List<ApiReponseDto> {
                            new ApiReponseDto{
                                Code = HttpStatusCode.OK.ToString(),
                                Description = CommonConstants.SUCCESS,
                                Contents=new List<Content> {
                                    new Content{
                                        MediaType=CommonConstants.APPLICATION_JSON,
                                        ExampleValue=sbBuilder.ToString()
                                    }
                                }
                            }
                        };
                        api.RESPONSE = JsonConvert.SerializeObject(apiReponse);
                        EventInfoSetting(api, OperateEvent.Update, DateTime.Now);
                        translationHelper.AddUpdateTrans(api);
                    }
                }
                var currentTime = DateTime.Now;
                var instanceChoseHist = new InstanceChooseHist
                {
                    ID = Guid.NewGuid().ToString(),
                    PROJECT_ID = projectId,
                    API_ID = input.ApiId,
                    INSTANCE_ID = apiInstance.ID,
                    CREATE_USER = UserId,
                    CREATE_TIME = currentTime
                };
                EventInfoSetting(instanceChoseHist, OperateEvent.Create, currentTime);
                translationHelper.AddInsertTrans(instanceChoseHist);
                var requestUrl = requestMsg.RequestUri.ToString();
                var generalDic = new Dictionary<string, string>() {
                                { "Request URL",requestUrl},
                                { "Request Method",requestMsg.Method.ToString()},
                                { "Status Code",response.StatusCode.ToString()},
                                { "Remote Address",requestMsg.RequestUri.Host},
                            };
                var responseContentHeader = response.Content.Headers.ToImmutableDictionary();
                var responseHeader = response.Headers.ToImmutableDictionary();
                var instanceTestHist = new InstanceTestHist
                {
                    ID = Guid.NewGuid().ToString(),
                    PROJECT_ID = projectId,
                    API_ID = input.ApiId,
                    NAME = requestUrl.Substring(requestUrl.LastIndexOf('/')),
                    INSTANCE_ID = apiInstance.ID,
                    STATUS_CODE = ((int)response.StatusCode).ToString(),
                    STATUS_CODE_TEXT = response.StatusCode.ToString(),
                    GENERAL = JsonConvert.SerializeObject(generalDic),
                    REPONSE_HEADER = JsonConvert.SerializeObject(responseContentHeader.AddRange(responseHeader)),
                    REQUEST_HEADER = JsonConvert.SerializeObject(requestMsg.Headers.ToImmutableDictionary()),
                    QUERY_PARAMETERS = TransferQueryToDicStr(apiInstance.QUERY_PARAMS),
                    REQUEST_PAYLOAD = apiInstance.BODY,
                    REPONSE_BODY = responseBody,
                    CREATE_TIME = currentTime,
                    CREATE_USER = UserId
                };
                if (apiInstance.CONTENT_TYPE == CommonConstants.MULTIPART_FORM_DATA)
                {
                    instanceTestHist.REQUEST_PAYLOAD = apiInstance.FILE_PARAM_NAME + "(" + CommonConstants.BOUNDARY + ")";
                }
                else if (apiInstance.CONTENT_TYPE == CommonConstants.MIN_IO)
                {
                    instanceTestHist.REQUEST_PAYLOAD = "file(" + CommonConstants.BOUNDARY + ")";
                }
                EventInfoSetting(instanceTestHist, OperateEvent.Create, currentTime);
                translationHelper.AddInsertTrans(instanceTestHist);
                if (translationHelper.RunTransaction() > 0)
                {
                    await _instanceChooseService.AddInstanceChooseToRedis(new List<InstanceChooseHist> { instanceChoseHist });
                    await _instanceTestHistService.AddInstanceTestHistToRedis(new List<InstanceTestHist> { instanceTestHist });
                    if (isSyncReponse)
                    {
                        _basic.SetRedis(_apiRedisKey, api.ID, JsonConvert.SerializeObject(api));
                    }
                    res.Data = response.StatusCode;
                    return res;
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            finally {
                CloseFileStream(fsDatas);
            }
            return res;
        }

        

        /// <summary>
        /// 关闭流
        /// </summary>
        private void CloseFileStream(List<FileStream> fsDatas)
        {
            if (fsDatas == null || fsDatas.Count == 0)
            {
                return;
            }
            // 关闭文件流
            foreach (var fs in fsDatas)
            {
                fs.Close();
            }
        }

        /// <summary>
        /// 根据项目编号和接口组获取通用设置
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiGrpuId"></param>
        /// <returns></returns>
        public ApiCommonSettings GetCommonSettings(string projectId, string apiGrpuId)
        {
            var settingsEnumerable = _basic.RedisValEnumerable<ApiCommonSettings>(RedisKey.Cache_ApiCommonSettingsList);
            Expression<Func<ApiCommonSettings, bool>> redisFilter = w => w.PROJECT_ID == projectId && w.API_GROUP_ID == apiGrpuId;
            var settings = settingsEnumerable.FirstOrDefault(redisFilter.Compile());
            if (settings != null)
            {
                return settings;
            }
            //如果redis不存在继续查数据库
            var dbFilter = new List<ValueTuple<string, OperatorType, object>>
            {
                ("PROJECT_ID",OperatorType.Equal,projectId),
                ("API_GROUP_ID", OperatorType.Equal, apiGrpuId),
                ("IS_DELETE", OperatorType.Equal, false.ToString())
            };
            return tnt.SelectByOperator<ApiCommonSettings>(dbFilter.ToArray()).FirstOrDefault();

        }


        /// <summary>
        /// 将query转换为dictionary然后序列化为字符串
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private string TransferQueryToDicStr(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return "{}";
            }
            if (query.StartsWith("?"))
            {
                query = query.Substring(1);
            }
            return JsonConvert.SerializeObject(query
                //2.通过&划分各个参数
                .Split(new char[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
                //3.通过=划分参数key和value,且保证只分割第一个=字符
                .Select(param => param.Split(new char[] { '=' }, 2, StringSplitOptions.RemoveEmptyEntries))
                //4.通过相同的参数key进行分组
                .GroupBy(part => part[0], part => part.Length > 1 ? part[1] : string.Empty)
                //5.将相同key的value以,拼接
                .ToDictionary(group => group.Key, group => string.Join(",", group)));
            
        }


        /// <summary>
        /// 获取接口对应的响应
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        public Task<ResOutput<string>> GetApiResponseAsync(string apiId)
        {
            var res = new ResOutput<string>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var api=GetModel<Api>(_apiRedisKey, apiId);
                if(api==null)
                {
                    return AbnormalTaskRes<string>(res, CommonConstants.API_NOT_EXISTS);
                }
                res.Data = api.RESPONSE;

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg:ex.Message);
            }
            return Task.FromResult(res);
        }
        
    }
}
