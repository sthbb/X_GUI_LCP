using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.Projects
{
    /// <summary>
    /// 项目列表dto
    /// </summary>
    public class ProjectDto :EntityDto<string>
    {
        /// <summary>
        /// 项目名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string? Desc { get; set; }

        /// <summary>
        /// 服务代理
        /// </summary>
        public string ServerProxy { get; set; }

        /// <summary>
        /// 接口添加模式
        /// </summary>
        public ApiAddMode AddMode { get; set; }

        /// <summary>
        /// 是否配置OSS
        /// </summary>
        public string IsOssConfig { get; set; }

        /// <summary>
        /// 数据源名称
        /// </summary>
        public string? DataSourceName { get; set; }

        /// <summary>
        /// 数据源描述
        /// </summary>
        public string? DataSourceDesc { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? EndPoint { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Bucket { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CreateUser { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 将project实体转换为dto
        /// </summary>
        /// <param name="project"></param>
        public static explicit operator ProjectDto(Project project)
        {
            return new ProjectDto
            {
                Id = project.ID,
                Name = project.NAME,
                Desc = project.DESC,
                ServerProxy = project.SERVER_PROXY,
                AddMode = project.ADD_MODE,
                IsOssConfig = project.IS_OSS_CONFIG,
                DataSourceName = project.DATASOURCE_NAME,
                DataSourceDesc = project.DATASOURCE_DESC,
                EndPoint = project.END_POINT,
                Bucket = project.BUCKET,
                CreateUser = project.CREATE_USER,
                CreateTime = project.CREATE_TIME,
            };
        }
    }
}
