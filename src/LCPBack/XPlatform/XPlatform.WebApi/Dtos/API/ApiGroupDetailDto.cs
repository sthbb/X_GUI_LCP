using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class ApiGroupDetailDto : EntityDto<string>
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
        public string ServerProxy { get; set; }

        /// <summary>
        /// openapi3.0json地址
        /// </summary>
        public string OpenApiLink { get; set; }

        /// <summary>
        /// 新增方式
        /// </summary>
        public ApiAddMode AddMode { get; set; }

        /// <summary>
        /// 显示转换dto到实体
        /// </summary>
        /// <param name="apiGroup"></param>

        public static implicit operator ApiGroupDetailDto(ApiGroup apiGroup)
        {
            return new ApiGroupDetailDto
            {
                ProjectId=apiGroup.PROJECT_ID,
                Id = apiGroup.ID,
                Name = apiGroup.NAME,
                ServerProxy= apiGroup.SERVER_PROXY,
                OpenApiLink = apiGroup.OPEN_API_LINK,
                AddMode=apiGroup.ADD_MODE,
            };
        }
    }
}
