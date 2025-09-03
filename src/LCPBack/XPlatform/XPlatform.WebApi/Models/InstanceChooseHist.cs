using TNT.Engine.Entity;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models.Base;

namespace XPlatform.WebApi.Models
{
    [DataBase("LCP")]
    [TableName("INSTANCE_CHOOSE_HIST")]
    public class InstanceChooseHist : BaseCEModel
    {
        /// <summary>
        ///  测试实例选择编号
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
        /// 测试实例编号
        /// </summary>
        public string INSTANCE_ID { get; set; }
    }
}
