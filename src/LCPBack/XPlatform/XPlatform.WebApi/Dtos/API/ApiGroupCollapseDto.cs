using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class ApiGroupCollapseDto
    {

        /// <summary>
        /// 分组编号
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// 分组
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 选择类型
        /// </summary>
        public ChooseType ChooseType { get; set; } = ChooseType.Group;

        /// <summary>
        /// 接口折叠数据
        /// </summary>
        public List<ApiCollapseDto> ApiCollapses { get; set; }

        /// <summary>
        /// 显示转换dto
        /// </summary>
        /// <param name="apiGroup"></param>
        public static implicit operator ApiGroupCollapseDto(ApiGroup apiGroup)
        {
            return new ApiGroupCollapseDto
            {
                Id=apiGroup.ID,
                Name=apiGroup.NAME,
                IsChecked=false
            };
        }

    }
}
