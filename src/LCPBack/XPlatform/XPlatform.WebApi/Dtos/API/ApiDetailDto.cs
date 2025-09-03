using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class ApiDetailDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }
        /// <summary>
        ///  API编号
        /// </summary>
        public string Id { get; set; }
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
        public string QueryParams { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 响应
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 文件上传参数名称
        /// </summary>
        public string FileParamName { get; set; }

        /// <summary>
        /// 表单数据
        /// </summary>
        public string FormData { get; set; }

        /// <summary>
        /// 新增模式
        /// </summary>
        public ApiAddMode AddMode { get; set; }

        /// <summary>
        /// 将实体转为dto
        /// </summary>
        /// <param name="api"></param>
        public static explicit operator ApiDetailDto(Api api)
        {
            return new ApiDetailDto
            {
                ProjectId = api.PROJECT_ID,
                Id = api.ID,
                Tags = api.TAGS,
                ReqMethod = api.REQ_METHOD,
                Path = api.PATH,
                QueryParams=api.QUERY_PARAMS,
                ContentType = api.CONTENT_TYPE,
                Body = api.BODY,
                Response = api.RESPONSE,
                FileParamName=api.FILE_PARAM_NAME,
                FormData = api.FORM_DATA,
                AddMode=api.ADD_MODE,
            };
        }
    }
}
