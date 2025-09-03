namespace XPlatform.WebApi.Dtos.API
{
    public class InstanceTestDto
    {
        /// <summary>
        /// 接口编号
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 实例编号
        /// </summary>
        public string InstanceId { get; set; }

        /// <summary>
        /// 上传文件
        /// </summary>
        public IFormFile? UpFile { get; set; }
    }
}
