using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.IServices
{
    public interface IInstanceTestHistService
    {

        /// <summary>
        /// 创建测试历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> CreateAsync(CreateInstanceTestHistDto input);

        /// <summary>
        /// 将实例测试记录新增到redis中
        /// </summary>
        /// <param name="testHists"></param>
        /// <returns></returns>
        Task AddInstanceTestHistToRedis(List<InstanceTestHist> testHists);

        /// <summary>
        /// 获取实例对应的测试历史
        /// </summary>
        /// <param name="instanceId"></param>
        /// <returns></returns>
        Task<ResOutput<List<TestHistoryDto>>> GetTestHistory(string instanceId);
    }
}
