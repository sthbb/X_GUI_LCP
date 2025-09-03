using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.Dtos.API
{
    public class UpdateApiReponseDto
    {
        /// <summary>
        /// 接口Id
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 测试历史
        /// </summary>
        public string TestHistId { get; set; }
    }
}
