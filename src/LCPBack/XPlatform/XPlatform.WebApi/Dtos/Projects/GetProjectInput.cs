using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;

namespace XPlatform.WebApi.Dtos.Projects
{
    public class GetProjectInput : IKeyInputDto,IPagedInputDto
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string? Key { get; set; }

        /// <summary>
        /// 新增方式
        /// </summary>
        public ApiAddMode? AddMode { get; set; }

        /// <summary>
        /// 当前页
        /// </summary>
        public int CurrentPage { get ; set ; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get ; set ; }
        
    }
}
