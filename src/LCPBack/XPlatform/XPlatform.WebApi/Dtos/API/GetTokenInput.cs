namespace XPlatform.WebApi.Dtos.API
{
    public class GetTokenInput
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 接口组编号
        /// </summary>
        public string ApiGroupId { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 获取token对应的AppKey
        /// </summary>
        public string? AppKey { get; set; }

        /// <summary>
        /// 获取token对应的AppSecret
        /// </summary>
        public string? AppSecret { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string ReqUrl { get; set; }
    }
}
