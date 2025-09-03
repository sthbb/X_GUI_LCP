namespace XPlatform.WebApi.Dtos.API
{
    public class ApiTreeDto
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 显示文本
        /// </summary>
        public string Label { get; set; }


        /// <summary>
        /// 层级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string ReqMethod { get; set; }

        /// <summary>
        /// 子节点
        /// </summary>
        public List<ApiTreeDto> Children { get; set; }
    }
}
