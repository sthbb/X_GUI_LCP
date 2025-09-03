using TNT.Engine.Entity;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("API_TEST_INSTANCE")]
    public class ApiTestInstance : BaseGroupCEModel, IEntityKey<string>
    {
        /// <summary>
        ///  API编号
        /// </summary>
        [Key]
        public string ID { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string PROJECT_ID { get; set; }

        /// <summary>
        /// 接口分组编号
        /// </summary>
        public string API_GROUP_ID { get; set; }

        // <summary>
        /// 接口编号
        /// </summary>
        public string API_ID { get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        public string NAME { get; set; }

        /// <summary>
        ///  API路径
        /// </summary>
        public string PATH { get; set; }

        /// <summary>
        /// 请求方式
        /// </summary>
        public string REQ_METHOD { get; set; }

        /// <summary>
        /// query参数
        /// </summary>
        public string QUERY_PARAMS { get; set; }

        /// <summary>
        ///  请求头格式
        /// </summary>
        public string CONTENT_TYPE { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string BODY { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FILE_PATH { get; set; }

        /// <summary>
        ///上传文件参数名称
        /// </summary>
        public string FILE_PARAM_NAME { get; set; }

        /// <summary>
        /// 表单数据
        /// </summary>
        public string FORM_DATA { get; set; }
    }
}
