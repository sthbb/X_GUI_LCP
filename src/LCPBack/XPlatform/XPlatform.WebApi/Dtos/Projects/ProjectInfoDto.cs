using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.Projects
{
    public class ProjectInfoDto
    {
        /// <summary>
        /// 新增方式
        /// </summary>
        public ApiAddMode AddMode { get; set; }

        /// <summary>
        /// 服务代理
        /// </summary>
        public string ServerProxy { get; set; }


        public static implicit operator ProjectInfoDto(Project project)
        {
            return new ProjectInfoDto
            {
                AddMode = project.ADD_MODE,
                ServerProxy = project.SERVER_PROXY,
            };
        }
    }
}
