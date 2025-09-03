using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;

namespace XPlatform.WebApi.Dtos.API
{
    public class DeleteApiGroupDto : EntityDto<string>
    {
        /// <summary>
        /// 选择类型
        /// </summary>
        public ChooseType ChooseType { get; set; }
    }
}
