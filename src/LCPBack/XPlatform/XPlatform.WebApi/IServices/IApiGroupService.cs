using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;

namespace XPlatform.WebApi.IServices
{
    public interface IApiGroupService : ICRUDService<CreateApiGroupDto, UpdateApiGroupDto, List<DeleteApiGroupDto>, GetApiGroupDetailInput, ApiGroupDetailDto, GetApiGroupInput, List<ApiGroupCollapseDto>>
    {
        /// <summary>
        /// 获取接口分组下拉列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<List<OptionDto>>> GetApiGroupOptions(GetApiGroupOptionInput input);
    }
}
