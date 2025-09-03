namespace XPlatform.WebApi.Models.Base
{
    public class BaseCEModel
    {
        /// <summary>
        /// 创建人
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 事件用户
        /// </summary>
        public string? EVENT_USER { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string? EVENT_NAME { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public string IS_DELETE { get; set; } = false.ToString();
    }
}
