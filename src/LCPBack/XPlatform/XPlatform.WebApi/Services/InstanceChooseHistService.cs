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
using XPlatform.WebApi.Dtos.Projects;
using GraphQL;

namespace XPlatform.WebApi.Services
{
    public class InstanceChooseHistService: BaseService, IInstanceChooseService
    {
        private readonly RedisKey _instanceChooseHistRedisKey = RedisKey.Cache_InstanceChooseHist;

        public InstanceChooseHistService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic,
            IOptions<AppSettings> options,
            ServiceInfo serviceInfo,
            Log log) : base(httpContextAccessor, basic, options, serviceInfo,log)
        {

        }

        /// <summary>
        /// 将选择历史新增到redis中
        /// </summary>
        /// <param name="instanceChooseHists"></param>
        /// <returns></returns>
        public Task AddInstanceChooseToRedis(List<InstanceChooseHist> instanceChooseHists)
        {
            instanceChooseHists.ForEach(instanceChooseHist =>
            {
                _basic.SetRedis(_instanceChooseHistRedisKey, instanceChooseHist.ID, JsonConvert.SerializeObject(instanceChooseHist));
            });
            return Task.CompletedTask;
        }

        /// <summary>
        /// 清空实例选择
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> ClearInstanceChoose(string apiId)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的接口
                var chooseDatas = GetInstanceChooseHistsFromRedis(apiId);
                if (chooseDatas.Count == 0)
                {
                    //从数据库获取
                    chooseDatas = GetInstanceChooseHistsFromDB(apiId);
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
                        ("API_ID", apiId)
                    };
                if (tnt.SpliceSqlUpdate(appSettings.ConnStr.DataBase.Key, tnt.GetTableName<InstanceChooseHist>(), updateContents, paramWhere) > 0)
                {
                    res.Data = true;
                    chooseDatas.ForEach(d =>
                    {
                        _basic.DelRedis(_instanceChooseHistRedisKey, d.ID);
                    });
                    return Task.FromResult(res);
                }
                res.Code = BusinessCode.BusinessException;
                res.Data = false;
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 清空redis缓存
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        public Task ClearInstanceFromRedis(string apiId)
        {
            var instanceChooseDatas = GetInstanceChooseHistsFromRedis(apiId);
            instanceChooseDatas.ForEach(instanceChooseData =>
            {
                _basic.DelRedis(_instanceChooseHistRedisKey, instanceChooseData.ID);
            });
            return Task.CompletedTask;
        }



        /// <summary>
        /// 获取最新实例选择
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<List<string>>> GetLastInstanceChoose(GetLastInstanceChooseDto input)
        {
            var res = new ResOutput<List<string>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的测试实例
                var redisDatas = GetInstanceChooseHistsFromRedis(input.ApiId);
                if (redisDatas.Count != 0)
                {
                    res.Data = redisDatas.Select(s=>s.INSTANCE_ID).ToList();
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbDatas = GetInstanceChooseHistsFromDB(input.ApiId);
                res.Data = dbDatas.Select(s => s.INSTANCE_ID).ToList();
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 从数据库中获取api对应的选择实例
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        private List<InstanceChooseHist> GetInstanceChooseHistsFromDB(string apiId)
        {
            var dbFilters = new List<ValueTuple<string, object>>() {
                    ("API_ID",apiId),
                    ("IS_DELETE",false.ToString())
                };
            return tnt.Select<InstanceChooseHist>(dbFilters.ToArray()).ToList();
        }

        /// <summary>
        /// 从redis中获取api对应的选择实例
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        private List<InstanceChooseHist> GetInstanceChooseHistsFromRedis(string apiId)
        {
            var instanceChooseEnumerables = _basic.RedisValEnumerable<InstanceChooseHist>(_instanceChooseHistRedisKey);
            Expression<Func<InstanceChooseHist, bool>> redisFilter = w => w.API_ID == apiId;
            return instanceChooseEnumerables.Where(redisFilter.Compile()).ToList();
        }


    }
}
