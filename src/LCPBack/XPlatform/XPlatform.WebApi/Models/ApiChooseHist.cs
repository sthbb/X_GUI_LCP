using TNT.Engine.Entity;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("API_CHOOSE_HIST")]
    public class ApiChooseHist : BaseCEModel
    {
        /// <summary>
        ///  API选择编号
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
        /// 测试状态
        /// </summary>
        public TestStatus TEST_STATUS { get; set; }

        /// <summary>
        /// 实例数量
        /// </summary>
        public int INSTANCE_COUNT { get; set; }

        /// <summary>
        /// 成功数量
        /// </summary>
        public int SUCCESS_COUNT { get; set; }

        /// <summary>
        /// 失败数量
        /// </summary>
        public int FAIL_COUNT { get; set; }

    }
}
