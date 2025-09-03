using System.IO;
using TNT.Engine.Entity;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{

    [DataBase("LCP")]
    [TableName("API")]
    public class Api: BaseGroupCEModel, IEntityKey<string>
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
        ///   API分组
        /// </summary>
        public string TAGS { get; set; }
        /// <summary>
        ///  请求方式GET/POST/DELETE/PUT
        /// </summary>
        public string REQ_METHOD { get; set; }
        /// <summary>
        ///  API路径
        /// </summary>
        public string PATH { get; set; }
        /// <summary>
        ///   Query参数
        /// </summary>
        public string? QUERY_PARAMS { get; set; }
        /// <summary>
        ///  请求头格式
        /// </summary>
        public string CONTENT_TYPE { get; set; }
        /// <summary>
        ///  请求体
        /// </summary>
        public string? BODY { get; set; }
        /// <summary>
        ///  新增模式
        /// </summary>
        public ApiAddMode ADD_MODE { get; set; }

        /// <summary>
        /// 响应结构
        /// </summary>
        public string RESPONSE { get; set; }

        /// <summary>
        ///上传文件参数名称
        /// </summary>
        public string FILE_PARAM_NAME { get; set; }

        /// <summary>
        /// 表单数据
        /// </summary>
        public string FORM_DATA { get; set; }

        /// <summary>
        /// 实例数量
        /// </summary>
        public int INSTANCE_COUNT { get; set; }

    }
}
