namespace XPlatform.WebApi.Dtos.Base
{
    public interface IPagedInputDto
    {
        /// <summary>
        /// 当前页
        /// </summary>
        int CurrentPage { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        int PageSize { get; set; }
    }
}
