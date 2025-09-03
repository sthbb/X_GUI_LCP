namespace XPlatform.WebApi.Dtos.API
{
    public class ApiReponseDto
    {
        /// <summary>
        /// 编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public List<Content> Contents { get; set; }
    }

    public class Content {

        /// <summary>
        /// 
        /// </summary>
        public string MediaType { get; set; }

        /// <summary>
        /// 示例值
        /// </summary>
        public string ExampleValue { get; set; }
    }
}
