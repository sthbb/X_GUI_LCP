using XPlatform.WebApi.Enums;

namespace XPlatform.WebApi.Dtos.Base
{
    public class ResOutput<T>
    {
        /// <summary>
        /// 编码
        /// </summary>
        public BusinessCode Code { get; set; }

        /// <summary>
        ///  返回信息
        /// </summary>
        public string? Msg { get; set; }

        /// <summary>
        /// 返回数据
        /// </summary>
        public T? Data {get;set;}
    }
}
