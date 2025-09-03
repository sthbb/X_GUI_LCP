namespace XPlatform.WebApi.Dtos.API
{
    public class TestGetTokenInput
    {
        /// <summary>
        /// 
        /// </summary>
        public string AppKey { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
    }
}
