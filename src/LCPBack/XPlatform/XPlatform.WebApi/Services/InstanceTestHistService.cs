using GraphQL;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Linq.Expressions;
using TNT.Engine.Entity;
using TNT.Engine;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Services.Base;
using XPlatform.WebApi.Utils;

namespace XPlatform.WebApi.Services
{
    public class InstanceTestHistService : BaseService, IInstanceTestHistService
    {
        private readonly RedisKey _instanceTestHistRedisKey = RedisKey.Cache_InstanceTestHist;
        private readonly RedisKey _apiRedisKey = RedisKey.Cache_ApiList;
        public InstanceTestHistService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic,
            IOptions<AppSettings> options,
            ServiceInfo serviceInfo,
            Log log) : base(httpContextAccessor, basic, options,serviceInfo, log)
        {
        }

        /// <summary>
        /// 创建测试历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<bool>> CreateAsync(CreateInstanceTestHistDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //先从redis中获取
            var api = GetModel<Api>(_apiRedisKey, input.ApiId);
            if (api == null)
            {
                return AbnormalRes(res, CommonConstants.API_NOT_EXISTS);
            }
            
            //将传进来的dto转换为实体
            var testHist = (InstanceTestHist)input;
            //当前时间
            var currentTime = DateTime.Now;
            testHist.ID = Guid.NewGuid().ToString();
            testHist.PROJECT_ID = api.PROJECT_ID;
            testHist.CREATE_TIME = currentTime;
            testHist.CREATE_USER = UserId;
            EventInfoSetting(testHist, OperateEvent.Create, currentTime);

            try
            {
                res.Data = tnt.Insert(testHist);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_instanceTestHistRedisKey, testHist.ID, JsonConvert.SerializeObject(testHist));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return res;
        }

        /// <summary>
        /// 将实例测试记录新增到redis中
        /// </summary>
        /// <param name="testHists"></param>
        /// <returns></returns>
        public Task AddInstanceTestHistToRedis(List<InstanceTestHist> testHists)
        {
            testHists.ForEach(testHist =>
            {
                _basic.SetRedis(_instanceTestHistRedisKey, testHist.ID, JsonConvert.SerializeObject(testHist));
            });
            return Task.CompletedTask;
        }
        // <summary>
        /// 获取实例对应的测试历史
        /// </summary>
        /// <param name="instanceId"></param>
        /// <returns></returns>
        public Task<ResOutput<List<TestHistoryDto>>> GetTestHistory(string instanceId)
        {
            var res = new ResOutput<List<TestHistoryDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的接口
                var apiEnumerables = _basic.RedisValEnumerable<InstanceTestHist>(_instanceTestHistRedisKey);
                Expression<Func<InstanceTestHist, bool>> redisFilter = w => w.INSTANCE_ID == instanceId;
                var apiDatas = apiEnumerables.Where(redisFilter.Compile()).OrderByDescending(o => o.CREATE_TIME).Select(s => (TestHistoryDto)s).ToList();
                if (apiDatas.Count > 0)
                {
                    res.Data = apiDatas;
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("INSTANCE_ID",OperatorType.Equal, instanceId),
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                
                var dbFilterDatas = tnt.SelectByOperator<InstanceTestHist>(dbFilters.ToArray());
                res.Data = dbFilterDatas.OrderByDescending(o => o.CREATE_TIME).Select(s => (TestHistoryDto)s).ToList();
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }
        
    }
}
