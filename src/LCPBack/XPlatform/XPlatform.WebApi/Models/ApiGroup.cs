using TNT.Engine.Entity;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("API_GROUP")]
    public class ApiGroup : BaseCEModel
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string PROJECT_ID { get; set; }

        /// <summary>
        ///  API编号
        /// </summary>
        [Key]
        public string ID { get; set; }


        /// <summary>
        /// 分组名称
        /// </summary>
        public string NAME { get; set; }

        /// <summary>
        /// 服务代理
        /// </summary>
        public string SERVER_PROXY { get; set; }

        /// <summary>
        ///  新增模式
        /// </summary>
        public ApiAddMode ADD_MODE { get; set; }

        /// <summary>
        /// openapi3.0json地址
        /// </summary>
        public string OPEN_API_LINK { get; set; }
    }
}
