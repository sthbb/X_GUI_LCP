using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class UpdateApiDto:EntityDto<string>
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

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
        /// ContentType
        /// </summary>
        public string? ContentType { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string? Body { get; set; }

        /// <summary>
        /// 表单参数
        /// </summary>
        public List<FormDataParam>? FormDataParams { get; set; }

        /// <summary>
        /// 将dto转换为实体
        /// </summary>
        /// <param name="dto"></param>
        public static explicit operator Api(UpdateApiDto dto)
        {
            return new Api
            {
                PROJECT_ID = dto.ProjectId,
                TAGS = dto.Tags,
                REQ_METHOD = dto.ReqMethod,
                PATH = dto.Path,
                CONTENT_TYPE = dto.ContentType,
                BODY = dto.Body,
            };
        }
    }
}
