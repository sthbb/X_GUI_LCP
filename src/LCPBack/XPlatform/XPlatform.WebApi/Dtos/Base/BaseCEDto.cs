namespace XPlatform.WebApi.Dtos.Base
{
    public class BaseCEDto
    {
        /// <summary>
        /// 创建人
        /// </summary>
        public required string CreateUser { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 事件用户
        /// </summary>
        public string? EventUser { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EventTime { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string? EventName { get; set; }
    }
}
