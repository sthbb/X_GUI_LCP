using GraphQL;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic;
using Nebula.Next.Common.Extensions;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.DirectoryServices.ActiveDirectory;
using System.Linq.Expressions;
using TNT.Engine;
using TNT.Engine.Entity;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Services.Base;
using XPlatform.WebApi.Utils;

namespace XPlatform.WebApi.Services
{
    public class ApiTestInstanceService : BaseService,IApiTestInstanceService
    {
        private readonly RedisKey _apiTestInstanceRedisKey = RedisKey.Cache_ApiTestInstance;
        public ApiTestInstanceService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic,
            IOptions<AppSettings> options,
            ServiceInfo serviceInfo,
            Log log) : base(httpContextAccessor, basic, options,serviceInfo,log)
        {
            
        }

        /// <summary>
        /// 创建测试实例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> CreateAsync(CreateApiTestInstanceDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //获取接口
            var api = GetModel<Api>(RedisKey.Cache_ApiList, input.ApiId);
            if (api == null)
            {
                return AbnormalRes(res, CommonConstants.API_NOT_EXISTS);
            }
            //进行验证
            var validateRes = ValidateName(input.Name,api.PROJECT_ID);
            if (validateRes)
            {
                return AbnormalRes(res, CommonConstants.NAME_EXISTS);
            }
            //将传进来的dto转换为实体
            var apiTestInstance = (ApiTestInstance)input;
            //当前时间
            var currentTime = DateTime.Now;
            apiTestInstance.ID = Guid.NewGuid().ToString();
            apiTestInstance.PROJECT_ID = api.PROJECT_ID;
            apiTestInstance.API_GROUP_ID = api.API_GROUP_ID;
            apiTestInstance.CREATE_TIME = currentTime;
            apiTestInstance.CREATE_USER = UserId;
            EventInfoSetting(apiTestInstance, OperateEvent.Create, currentTime);
            var transHelper = new TransactionHelper();
            try
            {
                await FormDataParamsUtil.FormDataProcess(GetConfigDataPath(),input.FormDataParams);
                apiTestInstance.FORM_DATA=JsonConvert.SerializeObject(input.FormDataParams);
                transHelper.AddInsertTrans(apiTestInstance);
                //更新接口测试实例数量
                api.INSTANCE_COUNT++;
                EventInfoSetting(api, OperateEvent.Update, currentTime);
                transHelper.AddUpdateTrans(api);
                res.Data=transHelper.RunTransaction()>0;
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiTestInstanceRedisKey, apiTestInstance.ID, JsonConvert.SerializeObject(apiTestInstance));
                    _basic.SetRedis(RedisKey.Cache_ApiList, api.ID, JsonConvert.SerializeObject(api));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }

        /// <summary>
        /// 判断实例名称是否重复
        /// </summary>
        /// <param name="name"></param>
        /// <param name="projectId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private bool ValidateName(string name, string projectId, string id = null)
        {
            //先获取缓存数据中的测试实例
            var instanceEnumerables = _basic.RedisValEnumerable<ApiTestInstance>(_apiTestInstanceRedisKey);
            Expression<Func<ApiTestInstance, bool>> redisFilter = w => w.NAME == name &&w.PROJECT_ID==projectId && w.IS_DELETE == false.ToString();
            if (!string.IsNullOrWhiteSpace(id))
            {
                redisFilter = redisFilter.And(w => w.ID != id);
            }
            if (instanceEnumerables.Any(redisFilter.Compile()))
            {
                return true;
            }
            //如果redis不存在继续查数据库
            var dbFilter = new List<ValueTuple<string, OperatorType, object>>
            {
                ("NAME", OperatorType.Equal, name),
                ("PROJECT_ID",OperatorType.Equal,projectId),
                ("IS_DELETE", OperatorType.Equal, false.ToString())
            };
            if (!string.IsNullOrWhiteSpace(id))
            {
                dbFilter.Add(("ID", OperatorType.NotEqual, id));
            }
            return tnt.SelectByOperator<ApiTestInstance>(dbFilter.ToArray()).Any();
        }


        /// <summary>
        /// 获取测试实例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<ResOutput<PagedResultDto<ApiTestInstanceDto>>> GetAllAsync(GetApiTestInstanceInput input)
        {
            var res = new ResOutput<PagedResultDto<ApiTestInstanceDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的测试实例
                var instanceEnumerables = _basic.RedisValEnumerable<ApiTestInstance>(_apiTestInstanceRedisKey);
                Expression<Func<ApiTestInstance, bool>> redisFilter = w => w.API_ID==input.ApiId;
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    redisFilter = redisFilter.And(w => w.NAME.Contains(input.Key));
                }
                if (instanceEnumerables.Any(redisFilter.Compile()))
                {
                    var datas = instanceEnumerables.Where(redisFilter.Compile()).OrderByDescending(o => o.CREATE_TIME).Select(s => (ApiTestInstanceDto)s).ToList();
                    res.Data = new PagedResultDto<ApiTestInstanceDto>
                    {
                        Datas = datas,
                        Total =datas.Count 
                    };
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("API_ID",OperatorType.Equal, input.ApiId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    dbFilters.Add(("NAME", OperatorType.Like, input.Key));
                }
                var pageData = tnt.SelectByOperator<ApiTestInstance>(dbFilters.ToArray()).OrderByDescending(o=>o.CREATE_TIME);
                res.Data = new PagedResultDto<ApiTestInstanceDto>
                {
                    Datas = pageData.Select(s => (ApiTestInstanceDto)s).ToList(),
                    Total = pageData.Count(),
                };
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取测试实例详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<ResOutput<ApiTestInstanceDetailDto>> GetAsync(GetApiTestInstanceDetailInput input)
        {
            var res = new ResOutput<ApiTestInstanceDetailDto>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先从redis中获取
                var apiTestInstance = GetModel<ApiTestInstance>(_apiTestInstanceRedisKey,input.Id);
                if (apiTestInstance == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.INSTANCE_NOT_EXISTS);
                }
                res.Data = (ApiTestInstanceDetailDto)apiTestInstance;
                return Task.FromResult(res);
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 更新测试实例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> UpdateAsync(UpdateApiTestInstanceDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //获取接口
            var api = GetModel<Api>(RedisKey.Cache_ApiList, input.ApiId);
            if (api == null)
            {
                return AbnormalRes(res, CommonConstants.API_NOT_EXISTS);
            }
            //获取测试实例
            var apiTestInstance = GetModel<ApiTestInstance>(_apiTestInstanceRedisKey, input.Id);
            if (apiTestInstance == null)
            {
                return AbnormalRes(res, CommonConstants.INSTANCE_NOT_EXISTS);
            }
            //进行验证
            var validateRes = ValidateName(input.Name,api.PROJECT_ID, input.Id);
            if (validateRes)
            {
                return AbnormalRes(res, CommonConstants.NAME_EXISTS);
            }
            //赋值修改
            apiTestInstance.PROJECT_ID = api.PROJECT_ID;
            apiTestInstance.PATH = input.Path;
            apiTestInstance.NAME = input.Name;
            apiTestInstance.REQ_METHOD = input.ReqMethod;
            apiTestInstance.QUERY_PARAMS = input.QueryParams;
            apiTestInstance.CONTENT_TYPE = input.ContentType;
            apiTestInstance.BODY = input.Body;
            EventInfoSetting(apiTestInstance, OperateEvent.Update);
            try
            {
                var configDataPath = GetConfigDataPath();
                var hisFormData = apiTestInstance.FORM_DATA;
                await FormDataParamsUtil.FormDataProcess(configDataPath,input.FormDataParams);
                //FormDataParamsUtil.ProcessHisFile(configDataPath, hisFormData, input.FormDataParams);
                apiTestInstance.FORM_DATA= JsonConvert.SerializeObject(input.FormDataParams);
                res.Data = tnt.Update(apiTestInstance);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiTestInstanceRedisKey, apiTestInstance.ID, JsonConvert.SerializeObject(apiTestInstance));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> DeleteAsync(DeleteApiTestInstanceDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //从redis获取测试实例
                var apiTestInstance = GetModel<ApiTestInstance>(_apiTestInstanceRedisKey,input.Id);
                if (apiTestInstance == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.INSTANCE_NOT_EXISTS);
                }
                //获取接口
                var api = GetModel<Api>(RedisKey.Cache_ApiList, apiTestInstance.API_ID);
                if (api == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.API_NOT_EXISTS);
                }
                apiTestInstance.IS_DELETE = true.ToString();
                EventInfoSetting(apiTestInstance, OperateEvent.Delete);
                var transHelper = new TransactionHelper();
                transHelper.AddUpdateTrans(apiTestInstance);
                //更新接口测试实例数量
                api.INSTANCE_COUNT--;
                EventInfoSetting(api, OperateEvent.Update);
                transHelper.AddUpdateTrans(api);

                res.Data = transHelper.RunTransaction()>0;
                if (res.Data)
                {
                    _basic.DelRedis(_apiTestInstanceRedisKey, apiTestInstance.ID);
                    _basic.SetRedis(RedisKey.Cache_ApiList, api.ID, JsonConvert.SerializeObject(api));
                }

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取接口对应的测试实例信息
        /// </summary>
        /// <param name="apiIds"></param>
        /// <returns></returns>
        public Task<ResOutput<List<ApiTestInstanceInfoDto>>> GetApiTestInstanceInfosAsync(List<string> apiIds)
        {
            var res = new ResOutput<List<ApiTestInstanceInfoDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的测试实例
                var instanceEnumerables = _basic.RedisValEnumerable<ApiTestInstance>(_apiTestInstanceRedisKey);
                Expression<Func<ApiTestInstance, bool>> redisFilter = w => apiIds.Contains(w.API_ID);
                if (instanceEnumerables.Any(redisFilter.Compile()))
                {
                    res.Data = instanceEnumerables.Where(redisFilter.Compile()).Select(s => new ApiTestInstanceInfoDto
                    {
                        Id = s.ID,
                        ApiId = s.API_ID,
                        Name = s.NAME,
                    }).ToList();
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("API_ID", OperatorType.In, apiIds),
                    ("IS_DELETE", OperatorType.Equal, false.ToString())
                };
                res.Data = tnt.SelectByOperator<ApiTestInstance>(dbFilters.ToArray()).Select(s=>new ApiTestInstanceInfoDto {
                    Id = s.ID,
                    ApiId = s.API_ID,
                    Name = s.NAME,
                }).ToList();
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }
    }
}
