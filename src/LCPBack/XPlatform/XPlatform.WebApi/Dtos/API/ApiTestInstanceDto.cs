using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class ApiTestInstanceDto : EntityDto<string>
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
        /// 请求体
        /// </summary>
        public string? Body { get; set; }

        /// <summary>
        /// 文件
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 请求头格式
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CreateUser { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// ApiTestInstance将实体转换为dto
        /// </summary>
        /// <param name="instance"></param>
        public static explicit operator ApiTestInstanceDto(ApiTestInstance instance)
        {
            return new ApiTestInstanceDto
            {
                Id = instance.ID,
                ApiId = instance.API_ID,
                Path = instance.PATH,
                Name = instance.NAME,
                ReqMethod = instance.REQ_METHOD,
                QueryParams = instance.QUERY_PARAMS,
                ContentType = instance.CONTENT_TYPE,
                Body = instance.BODY,
                FileName = System.IO.Path.GetFileName(instance.FILE_PATH),
                CreateUser = instance.CREATE_USER,
                CreateTime = instance.CREATE_TIME
            };
        }
    }
}
