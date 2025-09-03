using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class CreateApiChooseHistDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        // <summary>
        /// 接口编号
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 测试状态
        /// </summary>
        public TestStatus TestStatus { get; set; }


        /// <summary>
        /// 实例数量
        /// </summary>
        public int InstanceCount { get; set; }

        /// <summary>
        /// 测试成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 测试失败数量
        /// </summary>
        public int FailCount { get; set; }

        public static explicit operator ApiChooseHist(CreateApiChooseHistDto dto)
        {
            return new ApiChooseHist
            {
                PROJECT_ID = dto.ProjectId,
                API_ID = dto.ApiId,
                TEST_STATUS = dto.TestStatus,
                INSTANCE_COUNT = dto.InstanceCount,
                SUCCESS_COUNT = dto.SuccessCount,
                FAIL_COUNT = dto.FailCount,
            };
        }
    }
}
