using FreeRedis;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System.Security.Claims;
using TNT.Engine;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Services.Base
{
    public class BaseService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        protected Basic _basic;

        protected Log _log;

        /// <summary>
        /// 
        /// </summary>
        protected AppSettings appSettings;

        /// <summary>
        /// redis键
        /// </summary>
        protected readonly RedisKey apiRedisKey;

        private readonly ServiceInfo serviceInfo;
        public BaseService(IHttpContextAccessor httpContextAccessor, Basic basic, IOptions<AppSettings> options, ServiceInfo serviceInfo, Log log)
        {
            _httpContextAccessor = httpContextAccessor;
            _basic = basic;
            appSettings = options.Value;
            this.serviceInfo = serviceInfo;
            _log = log;
        }

        /// <summary>
        /// 用户编号
        /// </summary>
        public string? UserId {
            get { 
                return _httpContextAccessor.HttpContext?.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            }
        }

        /// <summary>
        /// 设置事件信息
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="opet"></param>
        /// <param name="currentTime"></param>
        protected void EventInfoSetting<T>(T entity, OperateEvent opet, DateTime? currentTime = null)
            where T : BaseCEModel
        {
            entity.EVENT_NAME = opet.ToString();
            entity.EVENT_TIME = currentTime ?? DateTime.Now;
            entity.EVENT_USER = UserId;
        }

        /// <summary>
        /// 从redis获取实例
        /// </summary>
        /// <param name="redisKey"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public T GetModelFromRedis<T>(RedisKey redisKey,string id)
            where T:class,new()
        {
            return _basic.GetRedis<T>(redisKey, id);
        }

        /// <summary>
        /// 从数据库获取实例
        /// </summary>
        /// <param name="id"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public (bool isExists, T data) GetModelFromDB<T>(string id,string fieldId="ID")
            where T : class,new()
        {
            return tnt.GetModel<T>((fieldId, id), ("IS_DELETE", false.ToString()));
        }

        /// <summary>
        /// 非正常结果返回
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="K"></typeparam>
        /// <param name="res"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public ResOutput<T> AbnormalRes<T>(ResOutput<T> res, string msg, BusinessCode code=BusinessCode.BusinessException, T data=default)
        { 
            ResSetting<T>(res, code, msg, data);
            return res;
        }

        /// <summary>
        /// 非正常结果返回(Task)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="K"></typeparam>
        /// <param name="res"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public Task<ResOutput<T>> AbnormalTaskRes<T>(ResOutput<T> res, string msg, BusinessCode code = BusinessCode.BusinessException, T data = default)
        {
            return Task.FromResult(AbnormalRes<T>(res, msg, code, data));
        }

        /// <summary>
        /// 设置响应结果
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="res"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <param name="data"></param>
        public void ResSetting<T>(ResOutput<T> res, BusinessCode code, string msg=null,T data=default) {
            res.Code = code;
            res.Data = data;
            res.Msg = msg;
        }

        /// <summary>
        /// 设置响应结果
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="res"></param>
        /// <param name="code"></param>
        /// <param name="ex"></param>
        /// <param name="msg"></param>
        /// <param name="data"></param>
        public void ResSettingError<T>(ResOutput<T> res, Exception ex, BusinessCode code = BusinessCode.Expection, string msg = null, T data = default)
        {
            ResSetting<T>(res,code,msg,data);
            _log.AddError(ex.Message, ex);
        }

        /// <summary>
        /// 获取实体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="redisKey"></param>
        /// <param name="id"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public T GetModel<T>(RedisKey redisKey, string id, string fieldId = "ID")
            where T : class,new()
        {
            var model = GetModelFromRedis<T>(redisKey, id);
            if (model != null)
            {
                return model;
            }

            //从数据库中获取
            var dbModel = GetModelFromDB<T>(id,fieldId);

            if (dbModel.isExists)
            {
                return dbModel.data;
            }
            return null;
        }



        /// <summary>
        /// 获取配置路径
        /// </summary>
        /// <returns></returns>
        protected string  GetConfigDataPath()
        {
            return serviceInfo.Path.ConfigAndData;
        }
    }
}
