namespace XPlatform.WebApi.Dtos.API
{
    public class GetApiTestInstanceInput
    {
        /// <summary>
        /// 接口编号
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string? Key { get; set; }
    }
}
