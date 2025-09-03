using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.Dtos.API
{
    public class DeleteApiDto:EntityDto<string>
    {
        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }
    }
}
