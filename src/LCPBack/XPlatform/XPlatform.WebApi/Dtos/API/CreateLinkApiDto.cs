using XPlatform.WebApi.Enums;

namespace XPlatform.WebApi.Dtos.API
{
    public class CreateLinkApiDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Link { get; set; }
    }
}
