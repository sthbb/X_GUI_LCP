namespace XPlatform.WebApi.Models.Base
{
    public interface IEntityKey<T>
    {
        public T ID { get; set; }
    }
}
