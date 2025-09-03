using System.Threading.Tasks;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.IServices
{
    public interface IProjectService:ICRUDService<CreateProjectDto,UpdateProjectDto, DeleteProjectDto, GetProjectDetailInput, ProjectDetailDto, GetProjectInput, PagedResultDto<ProjectDto>>
    {
        /// <summary>
        /// 获取项目下拉列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<List<OptionDto>>> GetProjectOptions(GetProjectOptionInput input);

        /// <summary>
        /// 获取项目对应的新增模式
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        Task<ResOutput<ProjectInfoDto>> GetProjectInfo(string projectId);

        /// <summary>
        /// 创建项目副本
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> CopyProject(CopyProjectDto input);

        /// <summary> 
        /// 根据名称获取项目详情
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Task<ResOutput<ProjectDetailDto>> GetByNameAsync(string name);
    }
}
