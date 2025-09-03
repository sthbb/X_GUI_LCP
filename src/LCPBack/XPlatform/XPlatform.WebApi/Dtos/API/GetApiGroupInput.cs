using XPlatform.WebApi.Dtos.Base;

namespace XPlatform.WebApi.Dtos.API
{
    public class GetApiGroupInput : IKeyInputDto
    {
        /// <summary>
        /// 项目项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string? Key { get; set; }
    }
}
