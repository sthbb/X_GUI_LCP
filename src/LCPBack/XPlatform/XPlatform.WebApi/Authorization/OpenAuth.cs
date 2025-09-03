namespace XPlatform.WebApi
{
    /// <summary>
    /// OAuth的实体
    /// </summary>
    public class OpenAuth
    {
        /// <summary>
        /// 请求的CONTENT_TYPE
        /// </summary>
        public const string CONTENT_TYPE = "application/json";
        /// <summary>
        /// 获取Token的URL
        /// </summary>
        public string TOKEN_URL
        {
            set;
            get;
        }
        /// <summary>
        /// APP_KEY
        /// </summary>
        public string APP_KEY
        {
            set;
            get;
        }
        /// <summary>
        /// APP_SECRET
        /// </summary>
        public string APP_SECRET
        {
            set;
            get;
        }
        /// <summary>
        ///登录的URL 
        /// </summary>
        public string LOGIN_URL
        {
            set;
            get;
        }

        /// <summary>
        /// APP_SECRET
        /// </summary>
        public string I18N_URL
        {
            set;
            get;
        }

        /// <summary>
        /// 公钥
        /// </summary>
        public string RSA_PUBLIC_KEY
        {
            set;
            get;
        }


    }
}
