using TNT.Engine.Entity;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("API_COMMON_SETTINGS")]
    public class ApiCommonSettings :BaseCEModel
    {

        /// <summary>
        /// 设置编号
        /// </summary>
        [Key]
        public string ID { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string PROJECT_ID { get; set; }

        /// <summary>
        /// 接口组
        /// </summary>
        public string API_GROUP_ID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string USER_ID { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string PASSWORD { get; set; }

        /// <summary>
        /// 获取token对应的AppKey
        /// </summary>
        public string? APP_KEY { get; set; }

        /// <summary>
        /// 获取token对应的AppSecret
        /// </summary>
        public string? APP_SECRET { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string REQ_URL { get; set; }

        /// <summary>
        /// 请求头
        /// </summary>
        public string REQ_HEADERS { get; set; }

        /// <summary>
        /// MINIO对应的url地址
        /// </summary>
        public string MINIO_END_POINT { get; set; }

        /// <summary>
        /// MINIO对应的端口
        /// </summary>
        public string MINIO_PORT { get; set; }

        /// <summary>
        /// MINIO对应accessKey
        /// </summary>
        public string MINIO_ACCESS_KEY { get; set; }

        /// <summary>
        /// MINIO对应secretKey
        /// </summary>
        public string MINIO_SECRET_KEY { get; set; }

        /// <summary>
        /// MINIO对应bucket
        /// </summary>
        public string MINIO_BUCKET { get; set; }

    }
}
