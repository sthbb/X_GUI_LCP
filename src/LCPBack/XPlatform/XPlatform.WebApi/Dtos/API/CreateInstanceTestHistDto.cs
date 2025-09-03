using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Dtos.API
{
    public class CreateInstanceTestHistDto
    {
        ///// <summary>
        ///// 项目编号
        ///// </summary>
        //public string ProjectId { get; set; }

        // <summary>
        /// 接口编号
        /// </summary>
        public string ApiId { get; set; }

        /// <summary>
        /// 测试实例编号
        /// </summary>
        public string InstanceId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态码
        /// </summary>
        public string StatusCode { get; set; }

        /// <summary>
        /// 常规信息
        /// </summary>
        public string General { get; set; }

        /// <summary>
        /// 响应头
        /// </summary>
        public string ResponseHeader { get; set; }

        /// <summary>
        /// 请求头
        /// </summary>
        public string RequestHeader { get; set; }

        /// <summary>
        /// Query参数
        /// </summary>
        public string QueryParameters { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string RequestPaylod { get; set; }

        /// <summary>
        /// 响应体
        /// </summary>
        public string ResponseBody { get; set; }

        public static explicit operator InstanceTestHist(CreateInstanceTestHistDto dto)
        {
            return new InstanceTestHist
            {
                //PROJECT_ID = dto.ProjectId,
                API_ID = dto.ApiId,
                INSTANCE_ID=dto.InstanceId,
                NAME = dto.Name,
                STATUS_CODE = dto.StatusCode,
                GENERAL = dto.General,
                REPONSE_HEADER = dto.ResponseHeader,
                REQUEST_HEADER = dto.RequestHeader,
                QUERY_PARAMETERS = dto.QueryParameters,
                REQUEST_PAYLOAD = dto.RequestPaylod,
                REPONSE_BODY = dto.ResponseBody

            };
        }
    }
}
