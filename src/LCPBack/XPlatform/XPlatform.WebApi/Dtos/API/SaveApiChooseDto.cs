namespace XPlatform.WebApi.Dtos.API
{
    public class SaveApiChooseDto
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 接口编号集合
        /// </summary>
        public List<ApiInfo> ApiInfos { get; set; }
    }

    public class ApiInfo { 

        /// <summary>
        /// 接口编号
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 接口路径
        /// </summary>
        public string Path { get; set; }

    }
}
