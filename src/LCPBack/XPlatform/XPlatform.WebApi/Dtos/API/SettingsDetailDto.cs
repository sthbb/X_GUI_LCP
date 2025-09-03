using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class SettingsDetailDto
    {
        /// <summary>
        /// 用户
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        ///密码 
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 获取token对应的AppKey
        /// </summary>
        public string AppKey { get; set; }

        /// <summary>
        /// 获取token对应的AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string ReqUrl { get; set; }

        /// <summary>
        /// 请求头
        /// </summary>
        public string ReqHeaders { get; set; }

        /// <summary>
        /// MINIO对应的url地址
        /// </summary>
        public string MinioEndPoint { get; set; }

        /// <summary>
        /// MINIO对应的端口
        /// </summary>
        public string MinioPort { get; set; }

        /// <summary>
        /// MINIO对应accessKey
        /// </summary>
        public string MinioAccessKey { get; set; }

        /// <summary>
        /// MINIO对应secretKey
        /// </summary>
        public string MinioSecretKey { get; set; }

        /// <summary>
        /// MINIO对应bucket
        /// </summary>
        public string MinioBucket { get; set; }

        /// <summary>
        /// 将通用设置实体转换为dto
        /// </summary>
        /// <param name="settings"></param>
        public static explicit operator SettingsDetailDto(ApiCommonSettings settings)
        {
            return new SettingsDetailDto
            {
                ProjectId = settings.PROJECT_ID,
                UserId =settings.USER_ID,
                AppKey=settings.APP_KEY,
                AppSecret=settings.APP_SECRET,
                Password=settings.PASSWORD,
                ReqUrl=settings.REQ_URL,
                ReqHeaders=settings.REQ_HEADERS,
                MinioEndPoint=settings.MINIO_END_POINT,
                MinioPort=settings.MINIO_PORT,
                MinioAccessKey=settings.MINIO_ACCESS_KEY,
                MinioSecretKey = settings.MINIO_SECRET_KEY,
                MinioBucket =settings.MINIO_BUCKET,
            };
        }
    }
}
