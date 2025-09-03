using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Linq.Expressions;
using TNT.Engine.Entity;
using TNT.Engine;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Services.Base;
using XPlatform.WebApi.Utils;
using XPlatform.WebApi.Dtos.API;
using Nebula.Next.Common.Extensions;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Readers;
using System.Text;
using XPlatform.WebApi.Models.Base;
using GraphQL;
using System.Collections.Generic;

namespace XPlatform.WebApi.Services
{
    public class ApiGroupService : BaseService, IApiGroupService
    {

        private readonly RedisKey _apiGroupRedisKey = RedisKey.Cache_ApiGroup;
        private readonly RedisKey _apiRedisKey = RedisKey.Cache_ApiList;

        public ApiGroupService(
                IHttpContextAccessor httpContextAccessor,
                Basic basic,
                IOptions<AppSettings> options,
                ServiceInfo serviceInfo,
                Log log) : base(httpContextAccessor, basic, options, serviceInfo, log)
        {
        }

        /// <summary>
        /// 创建接口分组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> CreateAsync(CreateApiGroupDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //获取项目
            var project = GetModel<Project>(RedisKey.Cache_Project, input.ProjectId);
            if (project == null)
            {
                return AbnormalRes(res, CommonConstants.PROJECT_NOT_EXISTS);
            }
            var addMode = project.ADD_MODE;
            //验证新增模式对应的数据是否存在
            if ((addMode == ApiAddMode.OpenApiLink && string.IsNullOrWhiteSpace(input.OpenApiLink))||(addMode == ApiAddMode.OpenApiFile && input.OpenApiFile == null))
            {
                return AbnormalRes(res, CommonConstants.ADD_MODE_NOT_MATE);
            }
            //进行验证
            var validateRes = ValidateName(input.Name,input.ProjectId);
            if (validateRes)
            {
                return AbnormalRes(res, CommonConstants.API_GROUP_EXISTS);
            }
            //将传进来的dto转换为实体
            var apiGroup = (ApiGroup)input;
            //当前时间
            var currentTime = DateTime.Now;
            apiGroup.ID = Guid.NewGuid().ToString();
            apiGroup.ADD_MODE = addMode;
            apiGroup.CREATE_TIME = currentTime;
            apiGroup.CREATE_USER = UserId;
            EventInfoSetting(apiGroup, OperateEvent.Create, currentTime);
            var transHelper = new TransactionHelper();
            try
            {
                transHelper.AddInsertTrans(apiGroup);
                if (addMode == ApiAddMode.OpenApiLink)
                {
                    res = await CreateApiByLinkAsync(transHelper, input.OpenApiLink, input.ProjectId, apiGroup.ID);
                }
                else
                {
                    res = await CreateApiByFileAsync(transHelper, input.OpenApiFile, input.ProjectId, apiGroup.ID);
                }
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiGroupRedisKey, apiGroup.ID, JsonConvert.SerializeObject(apiGroup));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }

        /// <summary>
        /// 通过openapi3.0链接地址创建接口
        /// </summary>
        /// <param name="transHelper"></param>
        /// <param name="openApiLink"></param>
        /// <param name="projectId"></param>
        /// <param name="apiGroupId"></param>
        /// <param name="IsDelManualApi"></param>
        /// <returns></returns>
        private async Task<ResOutput<bool>> CreateApiByLinkAsync(TransactionHelper transHelper, string openApiLink,string projectId,string apiGroupId, bool? IsDelManualApi=null)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //httpClient
                using var httpClient = new HttpClient();

                using HttpResponseMessage response = await httpClient.GetAsync(openApiLink);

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
                CreateApiByJson(transHelper,jsonContent, projectId,apiGroupId, ApiAddMode.OpenApiLink, res, IsDelManualApi);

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
        /// <param name="transHelper"></param>
        /// <param name="openApiFile"></param>
        /// <param name="projectId"></param>
        /// <param name="apiGroupId"></param>
        /// <param name="IsDelManualApi"></param>
        /// <returns></returns>
        private async Task<ResOutput<bool>> CreateApiByFileAsync(TransactionHelper transHelper, IFormFile openApiFile, string projectId, string apiGroupId, bool? IsDelManualApi=null)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //读取文件中的内容
                var jsonContent = string.Empty;
                using (var streamReader = new StreamReader(openApiFile.OpenReadStream()))
                {
                    jsonContent = await streamReader.ReadToEndAsync();
                }
                var errMsgs = ValidateOpenApiSchema(jsonContent);
                //验证是否符合openapi规范
                if (errMsgs.Any())
                {
                    return AbnormalRes(res, "请求内容不符合，openapi3.0规范，错误信息如下:" + string.Join(",", errMsgs));
                }
                CreateApiByJson(transHelper,jsonContent, projectId,apiGroupId, ApiAddMode.OpenApiFile, res, IsDelManualApi);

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
        /// <param name="apiGroupId"></param>
        /// <param name="apiAddMode"></param>
        /// <param name="res"></param>
        /// <param name="IsDelManualApi"></param>
        /// <returns></returns>
        private void CreateApiByJson(TransactionHelper transHelper, string openapiJson, string projectId,string apiGroupId, ApiAddMode apiAddMode, ResOutput<bool> res,bool? IsDelManualApi=null)
        {
            var apis = GetCreateApis(openapiJson, apiAddMode,projectId,apiGroupId);
            //先获取缓存数据中的接口
            var apiEnumerables = _basic.RedisValEnumerable<Api>(_apiRedisKey);
            Expression<Func<Api, bool>> redisFilter = w => w.PROJECT_ID == projectId&&w.API_GROUP_ID==apiGroupId;
            //如果不删除手动新增的接口则要排除手动新增的接口
            if (IsDelManualApi.HasValue&&!IsDelManualApi.Value)
            {
                redisFilter = redisFilter.And(w => w.ADD_MODE != ApiAddMode.ManualAdd);
            }
            if (apiEnumerables.Any(redisFilter.Compile()))
            {
                ProcessApis(transHelper, apis, apiEnumerables.Where(redisFilter.Compile()), res);
                return;
            }
            //如果redis查询数量为0则继续查数据库
            var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("PROJECT_ID",OperatorType.Equal, projectId),
                    ("API_GROUP_ID",OperatorType.Equal, apiGroupId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
            //如果不删除手动新增的接口则要排除手动新增的接口
            if (IsDelManualApi.HasValue && !IsDelManualApi.Value)
            {
                dbFilters.Add(("ADD_MODE", OperatorType.NotEqual, ApiAddMode.ManualAdd));
            }
            var dbFilterDatas = tnt.SelectByOperator<Api>(dbFilters.ToArray());
            //真正不存在则新增
            if (dbFilterDatas.Count == 0)
            {
                var nowTime = DateTime.Now;
                //循环api初始化信息
                apis.ForEach(api =>
                {
                    api.ID = Guid.NewGuid().ToString();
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
                ProcessApis(transHelper, apis, dbFilterDatas, res);
            }
        }

        /// <summary>
        /// 处理api,修改存在的记录，新增记录，删除记录，
        /// </summary>
        /// <param name="transHelper"></param>
        /// <param name="apis"></param>
        /// <param name="apiEnumerables"></param>
        /// <param name="res"></param>
        private void ProcessApis(TransactionHelper transHelper, List<Api> apis, IEnumerable<Api> apiEnumerables, ResOutput<bool> res)
        {
            var updateRedisApis = new List<Api>();
            var addRedisApis = new List<Api>();
            //查询要修改的接口
            var updateApiEnumerables = apiEnumerables.Where(w => apis.Select(s => s.REQ_METHOD + s.PATH+s.API_GROUP_ID).Contains(w.REQ_METHOD + w.PATH+w.API_GROUP_ID));
            var nowTime = DateTime.Now;
            //循环迭代器更新
            foreach (var api in updateApiEnumerables)
            {
                var newApi = apis.First(w => w.REQ_METHOD == api.REQ_METHOD && w.PATH == api.PATH&&w.API_GROUP_ID==api.API_GROUP_ID);
                api.QUERY_PARAMS = newApi.QUERY_PARAMS;
                api.CONTENT_TYPE = newApi.CONTENT_TYPE;
                api.BODY = newApi.BODY;
                api.RESPONSE = newApi.RESPONSE;
                api.FILE_PARAM_NAME = newApi.FILE_PARAM_NAME;
                api.FORM_DATA = newApi.FORM_DATA;
                api.ADD_MODE = newApi.ADD_MODE;
                EventInfoSetting(api, OperateEvent.Update, nowTime);
                transHelper.AddUpdateTrans(api);
                updateRedisApis.Add(api);
            }
            //查询需要新增的接口
            var addApiEnumerables = apis.Where(w => !apiEnumerables.Select(s => s.REQ_METHOD + s.PATH + s.API_GROUP_ID).Contains(w.REQ_METHOD + w.PATH + w.API_GROUP_ID));
            //循环迭代器新增
            foreach (var api in addApiEnumerables)
            {
                api.ID = Guid.NewGuid().ToString();
                api.CREATE_TIME = nowTime;
                api.CREATE_USER = UserId;
                EventInfoSetting(api, OperateEvent.Create, nowTime);
                transHelper.AddInsertTrans(api);
                addRedisApis.Add(api);
            }
            //查询需要删除的接口
            var delApiEnumerables = apiEnumerables.Where(w => !apis.Select(s => s.REQ_METHOD + s.PATH + s.API_GROUP_ID).Contains(w.REQ_METHOD + w.PATH + w.API_GROUP_ID));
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
        /// <param name="projectId"></param>
        /// <param name="apiGroupId"></param>
        /// <returns></returns>
        private List<Api> GetCreateApis(string openapiJson, ApiAddMode apiAddMode,string projectId,string apiGroupId)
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
                        PROJECT_ID=projectId,
                        TAGS = operation.Tags.First().Name,
                        PATH = path.Key,
                        REQ_METHOD = operationType.ToString(),
                        ADD_MODE = apiAddMode,
                        API_GROUP_ID = apiGroupId,
                    };
                    var jsonContentType = CommonConstants.APPLICATION_JSON;
                    var fileContentType = CommonConstants.MULTIPART_FORM_DATA;
                    var httpMethod = operationType.ToString().ToLower();
                    // 处理请求体
                    if (requestBody != null && httpMethod != HttpMethod.Get.ToString().ToLower())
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
                        if (httpMethod == HttpMethod.Delete.ToString().ToLower())
                        {
                            continue;
                        }
                        createApi.QUERY_PARAMS = queryParams.Count > 0 ? string.Format("?{0}", string.Join("&", queryParams)) : string.Empty;
                        createApi.BODY = string.Empty;
                    }
                    //获取响应结构
                    var responses = operation.Responses;
                    var responseDtos = new List<ApiReponseDto>();
                    foreach (var key in responses.Keys)
                    {
                        var openApiRes = responses[key];
                        var responseDto = new ApiReponseDto
                        {
                            Code = key,
                            Description = openApiRes.Description,
                            Contents = new List<Content>()
                        };
                        if (openApiRes.Content != null && openApiRes.Content.ContainsKey(jsonContentType))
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
        /// 新增测试实例更新
        /// </summary>
        /// <param name="transHelper"></param>
        /// <param name="apiIds"></param>
        /// <param name="updParams"></param>
        private void AddUpdTestInstance(TransactionHelper transHelper, List<string> apiIds, Dictionary<string, object> updParams)
        {
            if (!apiIds.Any())
            {
                return;
            }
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
                apiInstances = tnt.SelectByOperator<ApiTestInstance>(("API_ID", OperatorType.In, apiIds), ("IS_DELETE", OperatorType.Equal, false.ToString()));
            }
            return apiInstances;
        }


        /// <summary>
        /// 删除接口分组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> DeleteAsync(List<DeleteApiGroupDto> input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //查询为组的id
                var apiGroupIds=input.Where(w=>w.ChooseType==ChooseType.Group).Select(s=>s.Id).ToList();
                var apiIds = input.Where(w => w.ChooseType==ChooseType.Api).Select(s => s.Id).ToList();
                var transHelper = new TransactionHelper();
                //事务删除接口分组、接口以及接口对应的测试实例
                var updParams = new Dictionary<string, object> {
                    { "IS_DELETE",true.ToString()},
                    { "EVENT_NAME",OperateEvent.Delete.ToString()},
                    { "EVENT_TIME",DateTime.Now},
                    { "EVENT_USER",UserId},
                };
                //接口组编号参数
                var apiGroupIdParam = ("API_GROUP_ID", OperatorType.In, apiGroupIds);
                var idParam = ("ID", OperatorType.In, apiGroupIds);
                var paramsGroupIdWhere = new ValueTuple<string, OperatorType, object>[] {
                    apiGroupIdParam
                };
                var paramsIdWhere = new ValueTuple<string, OperatorType, object>[] {
                    idParam
                };

                var paras = new List<ValueTuple<string, OperatorType, object>> {
                    idParam,
                    ( "IS_DELETE",OperatorType.Equal,true.ToString()),
                    ( "EVENT_NAME",OperatorType.Equal,OperateEvent.Delete.ToString()),
                    ( "EVENT_TIME",OperatorType.Equal,DateTime.Now),
                    ("EVENT_USER",OperatorType.Equal,UserId)
                };
                //根据接口组编号更新api组以及api和测试实例
                if (apiGroupIds.Any())
                {
                    var updateApiGroupSql = tnt.GetBean<ApiGroup>().GetSpliceUpdateSql(tnt.GetTableName<ApiGroup>(), updParams, paramsIdWhere);
                    transHelper.AddSqlTransByOperator(appSettings.ConnStr.DataBase.Key, updateApiGroupSql, paras.ToArray());
                    paras.Remove(idParam);
                    paras.Add(apiGroupIdParam);
                    var updateApiByGroupIdSql = tnt.GetBean<Api>().GetSpliceUpdateSql(tnt.GetTableName<Api>(), updParams, paramsGroupIdWhere);
                    transHelper.AddSqlTransByOperator(appSettings.ConnStr.DataBase.Key, updateApiByGroupIdSql, paras.ToArray());
                    var upadteTestSql = tnt.GetBean<ApiTestInstance>().GetSpliceUpdateSql(tnt.GetTableName<ApiTestInstance>(), updParams, paramsGroupIdWhere);
                    transHelper.AddSqlTransByOperator(appSettings.ConnStr.DataBase.Key, upadteTestSql, paras.ToArray());
                }
                

                var paramsApisWhere= ("ID", OperatorType.In, apiIds);
                //删除接口组编号参数
                if (paras.Contains(apiGroupIdParam))
                {
                    paras.Remove(apiGroupIdParam);
                }
               
                paras.Add(paramsApisWhere);
                //根据接口编号集合更新api
                if (apiIds.Any())
                {
                    var updateApiByIdSql = tnt.GetBean<Api>().GetSpliceUpdateSql(tnt.GetTableName<Api>(), updParams, paramsApisWhere);
                    transHelper.AddSqlTransByOperator(appSettings.ConnStr.DataBase.Key, updateApiByIdSql, paras.ToArray());
                    AddUpdTestInstance(transHelper, apiIds, updParams);
                }
                
                res.Data = transHelper.RunTransaction()>0;
                if (res.Data)
                {
                    //删除分组下的接口
                    DelApiOrTestInstancFromRedis<Api>(apiGroupIds, RedisKey.Cache_ApiList);

                    //删除分组下的测试实例
                    DelApiOrTestInstancFromRedis<ApiTestInstance>(apiGroupIds, RedisKey.Cache_ApiTestInstance);
                    apiGroupIds.ForEach(id =>
                    {
                        _basic.DelRedis(RedisKey.Cache_ApiGroup, id);
                    });
                    //删除接口
                    apiIds.ForEach(id =>
                    {
                        _basic.DelRedis(RedisKey.Cache_ApiList, id);
                    });
                    //删除接口实例
                    DelRedisTestInstance(apiIds);
                }

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 通过接口组编号获取接口
        /// </summary>
        /// <param name="apiGroupIds"></param>
        /// <param name="redisKey"></param>
        /// <returns></returns>
        private List<T> GetApiOrTestInstanceByGroupId<T>(List<string> apiGroupIds,RedisKey redisKey)
            where T: BaseGroupCEModel, IEntityKey<string>, new()
        {
            if (!apiGroupIds.Any())
            {
                return new List<T>();
            }
            var instanceEnumerables = _basic.RedisValEnumerable<T>(redisKey);
            Expression<Func<T, bool>> redisFilter = w => apiGroupIds.Contains(w.API_GROUP_ID) && w.IS_DELETE == false.ToString();
            var res = instanceEnumerables.Where(redisFilter.Compile()).ToList();
            if (res == null || res.Count == 0)
            {
                res = tnt.SelectByOperator<T>(("API_GROUP_ID",OperatorType.In, apiGroupIds), ("IS_DELETE",OperatorType.Equal, false.ToString()));
            }
            return res;
        }

        /// <summary>
        /// 从redis删除接口或者测试实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="apiGroupIds"></param>
        /// <param name="redisKey"></param>
        private void DelApiOrTestInstancFromRedis<T>(List<string> apiGroupIds, RedisKey redisKey)
             where T : BaseGroupCEModel, IEntityKey<string>, new()
        {
            var res = GetApiOrTestInstanceByGroupId<T>(apiGroupIds, redisKey);
            if (res != null && res.Count > 0)
            {
                res.ForEach(i =>
                {
                    _basic.DelRedis(redisKey, i.ID);
                });
            }
        }


        /// <summary>
        /// 获取接口分组列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<List<ApiGroupCollapseDto>>> GetAllAsync(GetApiGroupInput input)
        {
            var res = new ResOutput<List<ApiGroupCollapseDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的接口分组
                var apiGroupEnumerables = _basic.RedisValEnumerable<ApiGroup>(_apiGroupRedisKey);
                Expression<Func<ApiGroup, bool>> redisFilter = w => true && w.PROJECT_ID==input.ProjectId;
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    redisFilter = redisFilter.And(w => w.NAME.Contains(input.Key));
                }

                if (apiGroupEnumerables.Any(redisFilter.Compile()))
                {
                    res.Data = apiGroupEnumerables.Where(redisFilter.Compile()).OrderByDescending(o => o.CREATE_TIME).Select(s =>(ApiGroupCollapseDto)s).ToList();
                    //查询分组下面的接口数据
                    res.Data.ForEach(gd =>
                    {
                        GetApiColapseDtos(res, gd.Id, gd);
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
                    dbFilters.Add(("NAME", OperatorType.Like, input.Key));
                }
                res.Data = tnt.SelectByOperator<ApiGroup>(dbFilters.ToArray()).OrderByDescending(o=>o.CREATE_TIME).Select(s=>(ApiGroupCollapseDto)s).ToList();
                res.Data.ForEach(gd =>
                {
                    GetApiColapseDtos(res, gd.Id, gd);
                });
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取接口组对应的接口折叠数据
        /// </summary>
        /// <param name="res"></param>
        /// <param name="apiGroupId"></param>
        /// <returns></returns>
        private void GetApiColapseDtos(ResOutput<List<ApiGroupCollapseDto>> res,string apiGroupId,ApiGroupCollapseDto apiGroupCollapse)
        {
            try
            {
                //先获取缓存数据中的接口
                var apiEnumerables = _basic.RedisValEnumerable<Api>(_apiRedisKey);
                Expression<Func<Api, bool>> redisFilter = w => w.API_GROUP_ID == apiGroupId;
                
                if (apiEnumerables.Any(redisFilter.Compile()))
                {
                    //分组查询Tags
                    apiGroupCollapse.ApiCollapses = apiEnumerables.Where(redisFilter.Compile()).GroupBy(g => g.TAGS).Select(s => new ApiCollapseDto
                    {
                        IsChecked = false,
                        Tags = s.Key
                    }).OrderBy(o => o.Tags).ToList();
                    var redisFilterDatas = apiEnumerables.Where(redisFilter.Compile()).Select(s => s).ToList();
                    //查询Tags下面的接口详情
                    apiGroupCollapse.ApiCollapses.ForEach(s =>
                    {
                        s.Details = redisFilterDatas.Where(w => w.TAGS == s.Tags).Select(s => (ApiCollapseDetailDto)s).OrderBy(o => o.Path).ToList();
                    });
                    return;
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("API_GROUP_ID",OperatorType.Equal, apiGroupId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                
                var dbFilterDatas = tnt.SelectByOperator<Api>(dbFilters.ToArray());
                apiGroupCollapse.ApiCollapses = dbFilterDatas.GroupBy(g => g.TAGS).Select(s => new ApiCollapseDto
                {
                    IsChecked = false,
                    Tags = s.Key
                }).OrderBy(o => o.Tags).ToList();
                //查询Tags下面的接口详情
                apiGroupCollapse.ApiCollapses.ForEach(s =>
                {
                    s.Details = dbFilterDatas.Where(w => w.TAGS == s.Tags).Select(s =>(ApiCollapseDetailDto)s).OrderBy(o => o.Path).ToList();
                });
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
        }

        /// <summary> 
        /// 获取接口分组详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<ApiGroupDetailDto>> GetAsync(GetApiGroupDetailInput input)
        {
            var res = new ResOutput<ApiGroupDetailDto>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var apiGroup = GetModel<ApiGroup>(_apiGroupRedisKey, input.Id);
                if (apiGroup == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.API_GROUP_NOT_EXISTS);
                }
                res.Data = (ApiGroupDetailDto)apiGroup;
                return Task.FromResult(res);
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 更新接口分组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> UpdateAsync(UpdateApiGroupDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            var apiGroup = GetModel<ApiGroup>(_apiGroupRedisKey, input.Id);
            if (apiGroup == null)
            {
                return AbnormalRes(res, CommonConstants.API_GROUP_NOT_EXISTS);
            }
            //获取项目
            var project = GetModel<Project>(RedisKey.Cache_Project, input.ProjectId);
            if (project == null)
            {
                return AbnormalRes(res, CommonConstants.PROJECT_NOT_EXISTS);
            }
            //进行验证
            var validateRes = ValidateName(input.Name,input.ProjectId, input.Id);
            if (validateRes)
            {
                return AbnormalRes(res, CommonConstants.API_GROUP_EXISTS);
            }
            var addMode = project.ADD_MODE;
            //赋值修改
            apiGroup.NAME = input.Name;
            apiGroup.SERVER_PROXY = input.ServerProxy;
            apiGroup.ADD_MODE = addMode;
            apiGroup.OPEN_API_LINK = input.OpenApiLink;
            EventInfoSetting(apiGroup, OperateEvent.Update);
            var transHelper = new TransactionHelper();
            try
            {
                transHelper.AddUpdateTrans(apiGroup);
                if (addMode == ApiAddMode.OpenApiLink)
                {
                    res = await CreateApiByLinkAsync(transHelper, input.OpenApiLink, input.ProjectId, apiGroup.ID,input.IsDelManualApi);
                }
                else if (addMode == ApiAddMode.OpenApiFile)
                {
                    res = await CreateApiByFileAsync(transHelper, input.OpenApiFile, input.ProjectId, apiGroup.ID,input.IsDelManualApi);
                }
                else
                {
                    res.Data = transHelper.RunTransaction() > 0;
                }
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiGroupRedisKey, apiGroup.ID, JsonConvert.SerializeObject(apiGroup));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }

        /// <summary>
        /// 获取接口分组下拉列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<List<OptionDto>>> GetApiGroupOptions(GetApiGroupOptionInput input)
        {
            var res = new ResOutput<List<OptionDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的接口分组
                var apiGroupEnumerables = _basic.RedisValEnumerable<ApiGroup>(_apiGroupRedisKey);
                Expression<Func<ApiGroup, bool>> redisFilter = w => w.PROJECT_ID==input.ProjectId;
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    redisFilter = redisFilter.And(w => w.NAME.Contains(input.Key));
                }
                if (apiGroupEnumerables.Any(redisFilter.Compile()))
                {
                    res.Data = apiGroupEnumerables.Where(redisFilter.Compile()).Select(s => new OptionDto
                    {
                        Label = s.NAME,
                        Value = s.ID
                    }).ToList();
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("PROJECT_ID",OperatorType.Equal, input.ProjectId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    dbFilters.Add(("NAME", OperatorType.Like, input.Key));
                }
                res.Data = tnt.SelectByOperator<ApiGroup>(dbFilters.ToArray()).Select(s => new OptionDto
                {
                    Label = s.NAME,
                    Value = s.ID
                }).ToList();
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }


        /// <summary>
        /// 判断接口分组名是否重复
        /// </summary>
        /// <param name="name"></param>
        /// <param name="projectId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private bool ValidateName(string name,string projectId, string id = null)
        {
            //先获取缓存数据中的接口分组
            var apiGroupEnumerables = _basic.RedisValEnumerable<ApiGroup>(_apiGroupRedisKey);
            Expression<Func<ApiGroup, bool>> redisFilter = w => w.PROJECT_ID==projectId && w.NAME == name && w.IS_DELETE == false.ToString();
            if (!string.IsNullOrWhiteSpace(id))
            {
                redisFilter = redisFilter.And(w => w.ID != id);
            }
            if (apiGroupEnumerables.Any(redisFilter.Compile()))
            {
                return true;
            }
            //如果redis不存在继续查数据库
            var dbFilter = new List<ValueTuple<string, OperatorType, object>>
            {
                ("PROJECT_ID", OperatorType.Equal, projectId),
                ("NAME", OperatorType.Equal, name),
                ("IS_DELETE", OperatorType.Equal, false.ToString())
            };
            if (!string.IsNullOrWhiteSpace(id))
            {
                dbFilter.Add(("ID", OperatorType.NotEqual, id));
            }
            return tnt.SelectByOperator<ApiGroup>(dbFilter.ToArray()).Any();
        }
    }
}
