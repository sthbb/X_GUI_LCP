using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class CreateApiGroupDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 服务代理
        /// </summary>
        public string? ServerProxy { get; set; }

        /// <summary>
        /// openapi3.0对应json链接
        /// </summary>
        public string? OpenApiLink { get; set; }

        /// <summary>
        /// openapi3.0对应的json文件
        /// </summary>
        public IFormFile? OpenApiFile { get; set; }

        /// <summary>
        /// 显示转换dto到实体
        /// </summary>
        /// <param name="dto"></param>

        public static implicit operator ApiGroup(CreateApiGroupDto dto)
        {
            return new ApiGroup
            {
                PROJECT_ID = dto.ProjectId,
                NAME=dto.Name,
                SERVER_PROXY=dto.ServerProxy,
                OPEN_API_LINK=dto.OpenApiLink,
            };
        }

    }
}
