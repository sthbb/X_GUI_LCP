using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class TestHistoryDto:EntityDto<string>
    {

        /// <summary>
        /// 接口编号
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 响应码
        /// </summary>
        public string StatusCode { get; set; }

        /// <summary>
        /// 响应码文本
        /// </summary>
        public string StausCodeText { get; set; }

        /// <summary>
        /// 常规信息
        /// </summary>
        public string General { get; set; }

        /// <summary>
        /// Query参数
        /// </summary>
        public string QueryParmeters { get; set; }

        /// <summary>
        /// 响应头信息
        /// </summary>
        public string ResponseHeaders { get; set; }

        /// <summary>
        /// 请求头信息
        /// </summary>
        public string RequestHeaders { get; set; }

        /// <summary>
        /// 负载
        /// </summary>
        public string RequestPlayload { get; set; }

        /// <summary>
        /// 响应信息
        /// </summary>
        public string ResponseBody { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        public bool Active { get; set; } = false;

        /// <summary>
        /// 将实体转成对应的dto
        /// </summary>
        /// <param name="testHist"></param>
        public static implicit operator TestHistoryDto(InstanceTestHist testHist)
        {
            return new TestHistoryDto
            {
                Id = testHist.ID,
                ApiId = testHist.API_ID,
                Name = testHist.NAME,
                StatusCode = testHist.STATUS_CODE,
                StausCodeText=testHist.STATUS_CODE_TEXT,
                QueryParmeters = testHist.QUERY_PARAMETERS,
                General = testHist.GENERAL,
                RequestHeaders = testHist.REQUEST_HEADER,
                ResponseHeaders = testHist.REPONSE_HEADER,
                RequestPlayload = testHist.REQUEST_PAYLOAD,
                ResponseBody = testHist.REPONSE_BODY
            };
        }
    }
}
