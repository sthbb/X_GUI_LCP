using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.Dtos.Projects
{
    public class GetProjectOptionInput : IKeyInputDto
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string? Key { get; set; }
    }
}
