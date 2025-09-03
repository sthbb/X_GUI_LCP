using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.IServices
{
    public interface IApiCommonSettingsService
    {
        /// <summary>
        /// 通用设置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> SaveCommonSettingsAsync(SaveCommonSettingsDto input);

        /// <summary>
        /// 获取设置详情
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiGroupId"></param>
        /// <returns></returns>
        Task<ResOutput<SettingsDetailDto>> GetSettingsDetail(string projectId,string apiGroupId);

        /// <summary>
        /// 获取token
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<TokenResDto>> GetTokenAsync(GetTokenInput input);
    }
}
