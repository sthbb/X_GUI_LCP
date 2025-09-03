using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Utils;

namespace XPlatform.WebApi.Dtos.API
{
    /// <summary>
    /// 手动上传接口的DTO
    /// </summary>
    public class CreateManualApiDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 接口组编号
        /// </summary>
        public string ApiGroupId { get; set; }

        /// <summary>
        /// API分组
        /// </summary>
        public string Tags { get; set; }

        /// <summary>
        /// 请求方式
        /// </summary>
        public string ReqMethod { get; set; }

        /// <summary>
        /// API路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string? QueryParams { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string? ContentType { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string? Body { get; set; }

        /// <summary>
        ///  新增模式
        /// </summary>
        public ApiAddMode AddMode { get; set; }

        /// <summary>
        /// 表单参数
        /// </summary>
        public List<FormDataParam>? FormDataParams { get; set; }

        /// <summary>
        /// 将dto转换为实体
        /// </summary>
        /// <param name="dto"></param>
        public static explicit operator Api(CreateManualApiDto dto)
        {
            return new Api
            {
                PROJECT_ID = dto.ProjectId,
                API_GROUP_ID=dto.ApiGroupId,
                TAGS = dto.Tags,
                REQ_METHOD = dto.ReqMethod,
                PATH = dto.Path,
                QUERY_PARAMS = dto.QueryParams,
                CONTENT_TYPE = dto.ContentType,
                BODY = dto.Body,
                ADD_MODE=dto.AddMode,
            };
        }
    }
}
