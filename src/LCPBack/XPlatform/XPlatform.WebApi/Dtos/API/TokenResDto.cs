namespace XPlatform.WebApi.Dtos.API
{
    public class TokenResDto
    {
        /// <summary>
        /// token信息
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public int ExpirationTime { get; set; }
    }
}
