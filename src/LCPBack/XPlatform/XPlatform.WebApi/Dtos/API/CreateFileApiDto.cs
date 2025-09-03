using Microsoft.AspNetCore.Http;
using XPlatform.WebApi.Enums;

namespace XPlatform.WebApi.Dtos.API
{
    public class CreateFileApiDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 上传文件
        /// </summary>
        public IFormFile ApiFile { get; set; }
    }
}
