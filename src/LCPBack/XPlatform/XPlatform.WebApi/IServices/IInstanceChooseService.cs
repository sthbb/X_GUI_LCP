using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.IServices
{
    public interface IInstanceChooseService
    {
        // <summary>
        /// 将选择历史新增到redis中
        /// </summary>
        /// <param name="instanceChooseHists"></param>
        /// <returns></returns>
        Task AddInstanceChooseToRedis(List<InstanceChooseHist> instanceChooseHists);

        /// <summary>
        /// 清空redis缓存
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        Task ClearInstanceFromRedis(string apiId);

        /// <summary>
        /// 清空实例选择
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> ClearInstanceChoose(string apiId);

        /// <summary>
        /// 获取最新实例选择
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<List<string>>> GetLastInstanceChoose(GetLastInstanceChooseDto input);
    }
}
