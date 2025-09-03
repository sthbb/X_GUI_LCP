

using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.Projects
{
    public class CreateProjectDto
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
        /// 上传文件
        /// </summary>
        public IFormFile? ApiFile { get; set; }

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
        /// 将dto转换为实体
        /// </summary>
        /// <param name="dto"></param>
        public static explicit operator Project(CreateProjectDto dto)
        {
            return new Project
            {
                NAME=dto.Name,
                DESC=dto.Desc,
                SERVER_PROXY=dto.ServerProxy,
                ADD_MODE=dto.AddMode,
                IS_OSS_CONFIG =dto.IsOssConfig,
                DATASOURCE_NAME=dto.DataSourceName,
                DATASOURCE_DESC= dto.DataSourceDesc,
                END_POINT=dto.EndPoint,
                BUCKET=dto.Bucket,
            };
        }
    }

    
}
