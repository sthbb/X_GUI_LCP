using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.IServices
{
    public interface IApiTestInstanceService : ICRUDService<CreateApiTestInstanceDto, UpdateApiTestInstanceDto, DeleteApiTestInstanceDto, GetApiTestInstanceDetailInput, ApiTestInstanceDetailDto, GetApiTestInstanceInput, PagedResultDto<ApiTestInstanceDto>>
    {
        /// <summary>
        /// 获取接口对应的测试实例信息
        /// </summary>
        /// <param name="apiIds"></param>
        /// <returns></returns>
        Task<ResOutput<List<ApiTestInstanceInfoDto>>> GetApiTestInstanceInfosAsync(List<string> apiIds);
    }
}
