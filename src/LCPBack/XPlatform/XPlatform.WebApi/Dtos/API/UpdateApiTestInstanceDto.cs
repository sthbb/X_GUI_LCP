using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.Dtos.API
{
    public class UpdateApiTestInstanceDto:EntityDto<string>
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
        public string ReqMethod { get; set; }

        /// <summary>
        /// Query参数
        /// </summary>
        public string? QueryParams { get; set; }

        /// <summary>
        /// 请求头格式
        /// </summary>
        public string? ContentType { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string? Body { get; set; }

        /// <summary>
        /// 测试文件
        /// </summary>
        public IFormFile? TestFile { get; set; }

        /// <summary>
        /// 表单参数
        /// </summary>
        public List<FormDataParam>? FormDataParams { get; set; }
    }
}
