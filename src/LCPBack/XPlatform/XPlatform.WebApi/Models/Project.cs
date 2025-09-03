using TNT.Engine.Entity;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("PROJECT")]
    public class Project: BaseCEModel
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        [Key]
        public string ID { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string NAME { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string? DESC { get; set; }

        /// <summary>
        /// 服务代理
        /// </summary>
        public string SERVER_PROXY { get; set; }

        /// <summary>
        ///  新增模式
        /// </summary>
        public ApiAddMode ADD_MODE { get; set; }

        /// <summary>
        /// 是否配置OSS
        /// </summary>
        public string IS_OSS_CONFIG { get; set; }

        /// <summary>
        /// 数据源名称
        /// </summary>
        public string? DATASOURCE_NAME { get; set; }

        /// <summary>
        /// 数据源描述
        /// </summary>
        public string? DATASOURCE_DESC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? END_POINT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? BUCKET { get; set; }
    }
}
