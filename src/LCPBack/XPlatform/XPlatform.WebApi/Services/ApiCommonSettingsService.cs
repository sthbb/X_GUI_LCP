using Microsoft.Extensions.Options;
using Nebula.Next.Common.Extensions;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Text;
using TNT.Engine;
using TNT.Engine.Entity;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Services.Base;
using XPlatform.WebApi.Utils;

namespace XPlatform.WebApi.Services
{
    public class ApiCommonSettingsService: BaseService, IApiCommonSettingsService
    {
        private readonly RedisKey _apiCommonSettingsRedisKey = RedisKey.Cache_ApiCommonSettingsList;
        public ApiCommonSettingsService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic, IOptions<AppSettings> options,
            ServiceInfo serviceInfo,
            Log log)
            : base(httpContextAccessor, basic, options,serviceInfo,log)
        {
        }

        /// <summary>
        /// 保存通用设置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> SaveCommonSettingsAsync(SaveCommonSettingsDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            try
            {
                var currentTime = DateTime.Now;

                //查询是否已存在该设置
                var settings = GetCommonSettings(input.ProjectId,input.ApiGroupId);
                if (settings != null)
                {
                    UpdateSetting(settings,input, res);
                    return Task.FromResult(res);
                }
                settings = (ApiCommonSettings)input;
                settings.ID=Guid.NewGuid().ToString();
                settings.CREATE_TIME = currentTime;
                settings.CREATE_USER = UserId;
                EventInfoSetting(settings, OperateEvent.Create, currentTime);
                res.Data = tnt.Insert(settings);
                //新增
                if (res.Data)
                {
                    _basic.SetRedis(_apiCommonSettingsRedisKey, settings.ID, JsonConvert.SerializeObject(settings));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);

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
            Expression<Func<ApiCommonSettings, bool>> redisFilter = w => w.PROJECT_ID == projectId && w.API_GROUP_ID==apiGrpuId;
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
        /// 更新设置
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="input"></param>
        /// <param name="res"></param>
        private void UpdateSetting(ApiCommonSettings settings,SaveCommonSettingsDto input,ResOutput<bool> res)
        {
            settings.USER_ID = input.UserId;
            settings.PASSWORD=input.Password;
            settings.APP_KEY=input.AppKey;
            settings.APP_SECRET=input.AppSecret;
            settings.REQ_URL = input.ReqUrl;
            settings.REQ_HEADERS=input.ReqHeaders;
            settings.API_GROUP_ID = input.ApiGroupId;
            settings.MINIO_END_POINT=input.MinioEndPoint;
            settings.MINIO_PORT=input.MinioPort;
            settings.MINIO_ACCESS_KEY=input.MinioAccessKey;
            settings.MINIO_SECRET_KEY=input.MinioSecretKey;
            settings.MINIO_BUCKET=input.MinioBucket;
            EventInfoSetting(settings, OperateEvent.Update);
            res.Data = tnt.Update(settings);
            if (res.Data)
            {
                _basic.SetRedis(_apiCommonSettingsRedisKey, settings.ID, JsonConvert.SerializeObject(settings));
            }
        }

        /// <summary>
        /// 获取设置详情
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiGroupId"></param>
        /// <returns></returns>
        public Task<ResOutput<SettingsDetailDto>> GetSettingsDetail(string projectId,string apiGroupId)
        {
            var res = new ResOutput<SettingsDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                var settings = GetCommonSettings(projectId,apiGroupId);
                if (settings == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.COMMON_SETTINGS_NOT_EXISTS);
                }
                res.Data = (SettingsDetailDto)settings;
                return Task.FromResult(res);
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取token
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResOutput<TokenResDto>> GetTokenAsync(GetTokenInput input)
        {
            var res = new ResOutput<TokenResDto>
            {
                Code = BusinessCode.Normal
            };
            //获取项目数据中的appkey和appsecret
            var project = GetModel<Project>(RedisKey.Cache_Project, input.ProjectId);
            if (project == null)
            {
                return AbnormalRes(res, CommonConstants.PROJECT_NOT_EXISTS);
            }
            try
            {
                //httpClient
                using var httpClient = new HttpClient();
                using StringContent requContent = new(
                     JsonConvert.SerializeObject(new
                     {
                         input.AppKey,
                         input.AppSecret,
                         userId = input.UserId,
                         password = input.Password,
                     }),
                     Encoding.UTF8,
                     OpenAuth.CONTENT_TYPE
                 );

                using HttpResponseMessage response = await httpClient.PostAsync(input.ReqUrl, requContent);

                if (!response.IsSuccessStatusCode)
                {
                    return AbnormalRes(res, "请求失败，请确认链接地址有效后再试");
                }

                //拿到响应内容
                var jsonContent = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<ResOutput<TokenResDto>>(jsonContent);
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return res;
        }
    }
}
