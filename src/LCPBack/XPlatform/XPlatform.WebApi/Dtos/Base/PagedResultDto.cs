namespace XPlatform.WebApi.Dtos.Base
{
    public class PagedResultDto<T>
        where T : class
    {
        /// <summary>
        /// 总记录数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 数据列表
        /// </summary>
        public List<T> Datas { get; set; }
    }
}
