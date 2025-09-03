using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace Nebula.Next.Common.Model
{
    /// <summary>
    /// 服务与设备的关联关系
    /// </summary>
    public class HostConfig
    {
        /// <summary>
        /// 服务注册的唯一标识编号
        /// </summary>
        public String SvrId { get; set; }
        public string AutoReplyLibraryKey { get; set; }
        /// <summary>
        /// 服务关联剧本
        /// </summary>
        public List<HostEqpLink> EqpList { get; set; }
        /// <summary>
        /// 是否重连接
        /// </summary>
        public bool IsReConnect { get; set; }
        /// <summary>
        /// 服务开启时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 事务执行时间
        /// </summary>
        public DateTime? EventTime { get; set; }

        /// <summary>
        /// 事务执行者
        /// </summary>
        public String EventUser { get; set; }

        /// <summary>
        /// 事务信息描述
        /// </summary>
        public String EventMsg { get; set; }

        /// <summary>
        /// 事务唯一标识信息(Guid)
        /// </summary>
        public String EventObjId { get; set; }

        /// <summary>
        /// 日志等级
        /// </summary>
        public LogLevel LogLevel { get; set; }
        /// <summary>
        /// 服务器内网IP list
        /// </summary>
        public List<String> IpList { get; set; }
    }

    /// <summary>
    /// 服务关联剧本
    /// </summary>
    public class HostEqpLink
    {
        public string AutoReply { get; set; }
        /// <summary>
        /// 服务连接对象的唯一标识编码(设备编码)
        /// </summary>
        public string EqpId { get; set; }

        /// <summary>
        /// 设备的Ip
        /// </summary>
        public string EqRemoteIp { get; set; }

        /// <summary>
        /// 设备的Port
        /// </summary>
        public int EqRemotePort { get; set; }

        /// <summary>
        /// 设备的驱动标识
        /// </summary>
        public string EqDeviceid { get; set; }

        /// <summary>
        /// 设备的驱动标识
        /// </summary>
        public string ControlState { get; set; }
        public string ModelId { get; set; }

        public string CONFIG_TYPE { get; set; }
    }

    /// <summary>
    /// 配置描述
    /// </summary>
    public class EqpTopicEntity
    {
        /// <summary>
        /// 要读取的配置名称
        /// </summary>
        public string RedisKey { get; set; }
        /// <summary>
        /// 用于指定重连或断开设备的列表
        /// </summary>
        public List<string> EqpIdList { get; set; }
    }
    public class ManualSendSecsMessageEntity
    {
        /// <summary>
        /// 要读取的配置名称
        /// </summary>
        public string RedisKey { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string eqpId { get; set; }
        /// <summary>
        /// 指令类型
        /// </summary>
        public string SescMsgName { get; set; }
        /// <summary>
        /// 强制执行 1强制，0不强制
        /// </summary>
        public string enforced { get; set; }
        public string strPara1 { get; set; }
        /// <summary>
        /// 参数2
        /// </summary>
        public string strPara2 { get; set; }
        /// <summary>
        /// 参数1类型
        /// </summary>
        public string strFormat { get; set; }
        /// <summary>
        /// 参数2类型
        /// </summary>
        public string strFormat_Double { get; set; }
    }
    public class DemoSignalMsg
    {
        public Guid ID;
        public DateTime Time;
        public string Msg;
        public DemoAction ActionType;
    }
    public class DemoMsg
    {
        public Guid ID;
        public DateTime Time;
        public string Msg;
    }
    public enum DemoAction
    {
        Update,
        Stop,
        Start
    }

    public class Ifs_WebServiceConfig
    {
        public string IfsMgrId { get; set; }
        public LogLevel LogLevel { get; set; }
    }

    public class RabbitMQConfig
    {
        public string IfsMgrId { get; set; }
        public List<MQConfig> MqConfig { get; set; }
    }

    public class MQConfig
    {
        public string MGR_ID { get; set; }
        /// <summary>
        /// 服务对象编码(对应配置的旧版本的EAPID)
        /// </summary>
        public string EAP_ID { get; set; }

        /// <summary>
        /// 设置服务的地址。
        /// </summary>
        public string MQ_HOST { get; set; }

        /// <summary>
        /// 设置服务的端口
        /// </summary>
        public int MQ_PORT { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string MQ_USERNAME { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string MQ_PASSWORD { get; set; }

        /// <summary>
        /// 设置虚拟的服务地址
        /// </summary>
        public string VIRTUAL_HOST { get; set; }

        /// <summary>
        /// 设置交换器
        /// </summary>
        public string EXCHANGES { get; set; }

        /// <summary>
        /// 设置队列
        /// </summary>
        public string QUEUES { get; set; }

        /// <summary>
        /// 客户端默认监听的队列名称
        /// </summary>
        public string LISTEN_QUEUENAME { get; set; }

        /// <summary>
        /// 设置路由项
        /// </summary>
        public string ROUTING_KEY { get; set; }

        /// <summary>
        /// 异步接收数据
        /// </summary>
        public bool DISPATCHCONSUMERSASYNC { get; set; }
    }
}
