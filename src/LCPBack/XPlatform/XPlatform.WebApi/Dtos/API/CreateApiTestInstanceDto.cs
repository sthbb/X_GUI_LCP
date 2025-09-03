using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class CreateApiTestInstanceDto
    {

        /// <summary>
        /// 接口Id
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 请求方式
        /// </summary>
        public string? ReqMethod { get; set; }

        /// <summary>
        /// Query参数
        /// </summary>
        public string? QueryParams { get; set; }

        /// <summary>
        /// 请求头格式
        /// </summary>
        public string? ContentType { get; set; }

        /// <summary>
        /// 测试文件
        /// </summary>
        public IFormFile? TestFile { get; set; }

        /// <summary>
        /// 文件上传参数名称
        /// </summary>
        public string? FileParamName { get; set; }

        /// <summary>
        /// 表单参数
        /// </summary>
        public List<FormDataParam>? FormDataParams { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string? Body { get; set; }

        public static explicit operator ApiTestInstance(CreateApiTestInstanceDto dto)
        {
            return new ApiTestInstance
            {
                API_ID=dto.ApiId,
                PATH=dto.Path,
                NAME=dto.Name,
                REQ_METHOD = dto.ReqMethod,
                QUERY_PARAMS =dto.QueryParams,
                CONTENT_TYPE = dto.ContentType,
                BODY =dto.Body, 
                FILE_PARAM_NAME=dto.FileParamName
            };
        }
    }

    /// <summary>
    /// 表单参数
    /// </summary>
    public class FormDataParam 
    {
        /// <summary>
        /// 参数名称
        /// </summary>
        public string ParamName { get; set; }

        /// <summary>
        /// 参数类型
        /// </summary>
        public string ParamType { get; set; }

        /// <summary>
        /// 文本值
        /// </summary>
        public string? ParamValue { get; set; }

        /// <summary>
        /// 文件
        /// </summary>
        public IFormFile? ParamFileValue { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        public string? FileName { get; set; }
    }
}
