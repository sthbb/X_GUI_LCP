using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class LastApiChooseDto
    {
        /// <summary>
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

        /// <summary>
        /// 将实体转为dto
        /// </summary>
        /// <param name="hist"></param>
        public static implicit operator LastApiChooseDto(ApiChooseHist hist)
        {
            return new LastApiChooseDto
            {
                ApiId = hist.API_ID,
                TestStatus = hist.TEST_STATUS,
                SuccessCount = hist.SUCCESS_COUNT,
                FailCount = hist.FAIL_COUNT,
            };
        }
    }
}
