using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.Dtos.API
{
    public class GetApisInput:IKeyInputDto
    {
        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string? Key { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }
        
    }
}
