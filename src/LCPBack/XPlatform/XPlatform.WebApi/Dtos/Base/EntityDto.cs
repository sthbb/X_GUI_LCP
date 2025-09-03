namespace XPlatform.WebApi.Dtos.Base
{
    public class EntityDto<T>
        where T:class
    {
        /// <summary>
        /// 编号
        /// </summary>
        public required T Id { get; set; }
    }
}
