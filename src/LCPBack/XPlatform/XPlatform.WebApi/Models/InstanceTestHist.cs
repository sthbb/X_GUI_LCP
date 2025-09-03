using TNT.Engine.Entity;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("INSTANCE_TEST_HIST")]
    public class InstanceTestHist: BaseCEModel
    {
        /// <summary>
        /// 测试历史编号
        /// </summary>
        [Key]
        public string ID { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string PROJECT_ID { get; set; }

        // <summary>
        /// 接口编号
        /// </summary>
        public string API_ID { get; set; }

        /// <summary>
        /// 实例编号
        /// </summary>
        public string INSTANCE_ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string NAME { get; set; }

        /// <summary>
        /// 状态码
        /// </summary>
        public string STATUS_CODE { get; set; }

        /// <summary>
        /// 状态码文本
        /// </summary>
        public string STATUS_CODE_TEXT { get; set; }

        /// <summary>
        /// 常规信息
        /// </summary>
        public string GENERAL { get; set; }

        /// <summary>
        /// 响应头
        /// </summary>
        public string REPONSE_HEADER { get; set; }

        /// <summary>
        /// 请求头
        /// </summary>
        public string REQUEST_HEADER { get; set; }

        /// <summary>
        /// Query参数
        /// </summary>
        public string QUERY_PARAMETERS { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string REQUEST_PAYLOAD { get; set; }

        /// <summary>
        /// 响应体
        /// </summary>
        public string REPONSE_BODY { get; set; }

    }
}
