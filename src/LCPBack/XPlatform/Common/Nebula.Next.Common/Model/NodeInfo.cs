
namespace Nebula.Next.Common.Model
{
    /// <summary>
    /// 节点信息
    /// </summary>
    public class NodeInfo
    {
        /// <summary>
        /// Id
        /// </summary>
        public int? Id { get; set; }
        /// <summary>
        /// 节点Id
        /// </summary>
        public string NodeId { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// 主节点Id
        /// </summary>
        public string MasterId { get; set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public string ConnectStatus { get; set; }

        /// <summary>
        /// 插槽范围
        /// </summary>
        public string SlotRange { get; set; }
        /// <summary>
        /// redis模式
        /// </summary>
        public string RedisMode { get; set; }
    }
}
