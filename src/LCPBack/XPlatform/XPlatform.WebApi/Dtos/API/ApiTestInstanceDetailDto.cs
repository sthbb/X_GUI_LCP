using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class ApiTestInstanceDetailDto:EntityDto<string>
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
        public string ContentType { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string? Body { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 上传文件参数名称
        /// </summary>
        public string FileParamName { get; set; }

        /// <summary>
        /// 上传的文件
        /// </summary>
        public List<UpFile> FileList { get; set; }

        /// <summary>
        /// 表单数据
        /// </summary>
        public string FormData { get; set; }

        /// <summary>
        /// ApiTestInstance将实体转换为dto
        /// </summary>
        /// <param name="instance"></param>
        public static explicit operator ApiTestInstanceDetailDto(ApiTestInstance instance)
        {
            return new ApiTestInstanceDetailDto
            {
                Id = instance.ID,
                ApiId = instance.API_ID,
                Path =instance.PATH,
                Name = instance.NAME,
                ReqMethod = instance.REQ_METHOD,
                QueryParams = instance.QUERY_PARAMS,
                ContentType = instance.CONTENT_TYPE,
                Body = instance.BODY,
                FilePath = instance.FILE_PATH,
                FileParamName=instance.FILE_PARAM_NAME,
                FileList=new List<UpFile> { new UpFile { name = System.IO.Path.GetFileName(instance.FILE_PATH) } },
                FormData=instance.FORM_DATA
            };
        }

        public class UpFile {
            public string name { get; set; }
        }

    }
}
