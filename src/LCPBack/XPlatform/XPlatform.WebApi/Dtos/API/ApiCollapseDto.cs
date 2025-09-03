using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Utils;

namespace XPlatform.WebApi.Dtos.API
{
    public class ApiCollapseDto
    {
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// 分组
        /// </summary>
        public string Tags { get; set; }

        /// <summary>
        /// 选择类型
        /// </summary>
        public ChooseType ChooseType { get; set; } = ChooseType.Tags;

        /// <summary>
        /// 接口详情
        /// </summary>
        public List<ApiCollapseDetailDto> Details { get; set; }
    }
    public class ApiCollapseDetailDto: EntityDto<string>
    {
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// API路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 请求方式
        /// </summary>
        public string ReqMethod { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        public bool IsActive { get; set; }=false;

        /// <summary>
        /// 是否禁用
        /// </summary>
        public bool IsDisabled { get; set; }

        /// <summary>
        /// 测试状态
        /// </summary>
        public TestStatus Status { get; set; } = TestStatus.None;

        /// <summary>
        /// 测试进度
        /// </summary>
        public double Progress { get; set; } = 0;

        /// <summary>
        /// 接口添加模式
        /// </summary>
        public ApiAddMode AddMode { get; set; }

        /// <summary>
        /// 接口分组编号
        /// </summary>
        public string ApiGroupId { get; set; }

        /// <summary>
        /// 选择类型
        /// </summary>
        public ChooseType ChooseType { get; set; } = ChooseType.Api;

        /// <summary>
        /// 实例数量
        /// </summary>
        public int InstanceCount { get; set; }

        /// <summary>
        /// 历史实例
        /// </summary>
        public int HistInstanceCount { get; set; }

        /// <summary>
        /// 测试成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 测试失败数量
        /// </summary>
        public int FailCount { get; set; }

        /// <summary>
        /// 将实体转成dto
        /// </summary>
        /// <param name="api"></param>
        public static implicit operator ApiCollapseDetailDto(Api api)
        {
            return new ApiCollapseDetailDto
            {
                Id = api.ID,
                Path = api.PATH,
                ReqMethod = api.REQ_METHOD,
                IsChecked = false,
                Status = TestStatus.None,
                IsDisabled = api.CONTENT_TYPE == CommonConstants.MIN_IO,
                AddMode = api.ADD_MODE,
                ApiGroupId = api.API_GROUP_ID,
                InstanceCount = api.INSTANCE_COUNT,
            };
        }
    }
}
