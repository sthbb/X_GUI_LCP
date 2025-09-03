using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.IServices
{
    public interface IApiChooseService
    {
        /// <summary>
        /// 清空接口选择
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> ClearApiChoose(string projectId);

        /// <summary>
        /// 获取项目最新选择的api接口信息
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        Task<ResOutput<List<LastApiChooseDto>>> GetLastChooseAsync(string projectId);

        /// <summary>
        /// 将选择历史新增到redis中
        /// </summary>
        /// <param name="chooseHist"></param>
        /// <returns></returns>
        Task AddApiChooseToRedis(ApiChooseHist chooseHist);

        /// <summary>
        /// 新增选择历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> CreateAsync(CreateApiChooseHistDto input);
    }
}
