using GraphQL;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Collections.Generic;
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
    public class ApiChooseService : BaseService, IApiChooseService
    {
        private readonly RedisKey _apiChooseHistRedisKey = RedisKey.Cache_ApiChooseHist;

        public ApiChooseService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic,
            IOptions<AppSettings> options,
            ServiceInfo serviceInfo, Log log) : base(httpContextAccessor, basic, options, serviceInfo, log)
        {
        }


        /// <summary>
        /// 清空接口选择
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> ClearApiChoose(string projectId)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            //判断项目是否存在
            var project = GetModel<Project>(RedisKey.Cache_ApiList,projectId);
            if (project==null)
            {
                return AbnormalTaskRes(res, CommonConstants.API_NOT_EXISTS);
            }
            try
            {
                //先获取缓存数据中的接口
                var chooseDatas = GetApiChooseHistsFromRedis(projectId);
                if (chooseDatas.Count == 0)
                {
                    //从数据库获取
                    chooseDatas = GetApiChooseHistsFromDB(projectId);
                }
                if (chooseDatas.Count == 0)
                {
                    res.Data = true;
                    return Task.FromResult(res);
                }
                var updateContents = new Dictionary<string, object>() {
                        { "IS_DELETE", true.ToString() },
                        { "EVENT_USER", UserId },
                        { "EVENT_TIME", DateTime.Now },
                        { "EVENT_NAME", OperateEvent.Delete.ToString() }
                    };
                var paramWhere = new (string, object)[]{
                        ("PROJECT_ID", projectId)
                    };
                if (tnt.SpliceSqlUpdate(appSettings.ConnStr.DataBase.Key, tnt.GetTableName<ApiChooseHist>(), updateContents, paramWhere) > 0)
                {
                    res.Data = true;
                    chooseDatas.ForEach(d =>
                    {
                        _basic.DelRedis(_apiChooseHistRedisKey, d.ID);
                    });
                    return Task.FromResult(res);
                }
                ResSetting(res, BusinessCode.Expection, string.Empty);

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取项目最新选择
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        public Task<ResOutput<List<LastApiChooseDto>>> GetLastChooseAsync(string projectId)
        {
            var res = new ResOutput<List<LastApiChooseDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的接口
                var redisDatas = GetApiChooseHistsFromRedis(projectId);
                if (redisDatas.Count != 0)
                {
                    res.Data = redisDatas.Select(s => (LastApiChooseDto)s).ToList();
                    return Task.FromResult(res);
                }
                var dbFilterDatas = GetApiChooseHistsFromDB(projectId);
                res.Data = dbFilterDatas.Select(s =>(LastApiChooseDto)s).ToList();
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 将apiChoose新增到redis中
        /// </summary>
        /// <param name="chooseHists"></param>
        /// <returns></returns>
        public Task AddApiChooseToRedis(ApiChooseHist chooseHist)
        {
            _basic.SetRedis(_apiChooseHistRedisKey, chooseHist.ID, JsonConvert.SerializeObject(chooseHist));
            return Task.CompletedTask;
        }


        /// <summary>
        /// 从数据库中获取项目对应的api数据
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        private List<ApiChooseHist> GetApiChooseHistsFromDB(string projectId)
        {
            var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("PROJECT_ID",OperatorType.Equal, projectId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
            return tnt.SelectByOperator<ApiChooseHist>(dbFilters.ToArray());
        }

        /// <summary>
        /// 从redis中获取项目对应的api数据
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        private List<ApiChooseHist> GetApiChooseHistsFromRedis(string projectId)
        {
            var apiChooseEnumerables = _basic.RedisValEnumerable<ApiChooseHist>(_apiChooseHistRedisKey);
            Expression<Func<ApiChooseHist, bool>> redisFilter = w => w.PROJECT_ID == projectId;
            return apiChooseEnumerables.Where(redisFilter.Compile()).ToList();
        }

        /// <summary>
        /// 新增选择历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> CreateAsync(CreateApiChooseHistDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            
            //将传进来的dto转换为实体
            var apiChooseHist = (ApiChooseHist)input;
            //当前时间
            var currentTime = DateTime.Now;
            apiChooseHist.ID = Guid.NewGuid().ToString();
            apiChooseHist.CREATE_TIME = currentTime;
            apiChooseHist.CREATE_USER = UserId;
            EventInfoSetting(apiChooseHist, OperateEvent.Create, currentTime);

            try
            {
                res.Data = tnt.Insert(apiChooseHist);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiChooseHistRedisKey, apiChooseHist.ID, JsonConvert.SerializeObject(apiChooseHist));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

    }
}
