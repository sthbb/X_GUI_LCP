using System.Net;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;

namespace XPlatform.WebApi.IServices
{
    public interface IApiService : ICRUDService<CreateManualApiDto,UpdateApiDto,DeleteApiDto, GetApiDetailInput, ApiDetailDto, GetApisInput, List<ApiCollapseDto>>
    {
        /// <summary>
        /// 批量删除接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> DeleteAsync(List<DeleteApiDto> input);


        /// <summary>
        /// 通过openapi3.0链接地址创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> CreateApiByLinkAsync(CreateLinkApiDto input);

        /// <summary>
        /// 通过openapi3.0文件创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> CreateApiByFileAsync(CreateFileApiDto input);

        /// <summary>
        /// 实例测试
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<HttpStatusCode>> InstanceTestAsync(InstanceTestDto input);

        /// <summary>
        /// 获取接口对应的响应
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        Task<ResOutput<string>> GetApiResponseAsync(string apiId);
    }
}