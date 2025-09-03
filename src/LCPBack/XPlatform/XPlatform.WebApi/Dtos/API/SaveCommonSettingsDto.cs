using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class SaveCommonSettingsDto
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
        public string? AppKey { get; set; }

        /// <summary>
        /// 获取token对应的AppSecret
        /// </summary>
        public string? AppSecret { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 接口组编号
        /// </summary>
        public string? ApiGroupId { get; set; }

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

        public static explicit operator ApiCommonSettings(SaveCommonSettingsDto dto)
        {
            return new ApiCommonSettings
            {
                USER_ID=dto.UserId,
                PASSWORD=dto.Password,
                APP_KEY=dto.AppKey,
                APP_SECRET=dto.AppSecret,
                PROJECT_ID=dto.ProjectId,
                API_GROUP_ID=dto.ApiGroupId,
                REQ_URL=dto.ReqUrl,
                REQ_HEADERS=dto.ReqHeaders,
                MINIO_END_POINT=dto.MinioEndPoint,
                MINIO_PORT=dto.MinioPort,
                MINIO_ACCESS_KEY=dto.MinioAccessKey,
                MINIO_SECRET_KEY=dto.MinioSecretKey,
                MINIO_BUCKET=dto.MinioBucket,
            };
        }
    }
}
