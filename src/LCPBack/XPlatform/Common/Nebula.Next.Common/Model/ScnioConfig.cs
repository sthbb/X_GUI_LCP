using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace Nebula.Next.Common.Model
{
    public class ScnioConfig
    {
        /// <summary>
        /// 服务注册唯一标识编号
        /// </summary>
        public string ScnioSvrId { get; set; }

        /// <summary>
        /// 剧本服务对象设备群组
        /// </summary>
        public List<ServiceEqpLink> EqpCluster { get; set; }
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
        public string EventUser { get; set; }

        /// <summary>
        /// 事务信息描述
        /// </summary>
        public string EventMsg { get; set; }

        /// <summary>
        /// 事务唯一标识信息(Guid)
        /// </summary>
        public string EventObjId { get; set; }
        /// <summary>
        /// 日志等级
        /// </summary>
        public LogLevel LogLevel { get; set; }

        /// <summary>
        /// 服务器内网IP list
        /// </summary>
        public List<String> IpList { get; set; }
        /// <summary>
        /// 剧本匹配SFM文件 list
        /// </summary>
        public List<ScnioMapToSFM> ScnioMapToSFMList { get; set; }
    }

    public class ServiceEqpLink
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string EqpId { get; set; }
        /// <summary>
        /// 设备剧本编码
        /// </summary>
        public string ScenarioId { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string Model_Id { get; set; }
    }

    public class ScnioMapToSFM
    {
        /// <summary>
        /// 设备剧本
        /// </summary>
        public string ScenarioId { get; set; }
        /// <summary>
        /// 匹配SFM ID
        /// </summary>
        public string SfmId { get; set; }
        /// <summary>
        /// SFM version
        /// </summary>
        public string SfmVersion{ get; set; }

    }

    /// <summary>
    /// 配置描述
    /// </summary>
    public class ScnioEqpTopicEntity
    {
        /// <summary>
        /// 要读取的配置名称
        /// </summary>
        public string RedisKey { get; set; }
        /// <summary>
        /// 用于指定要热更新剧本的设备列表
        /// </summary>
        public List<ServiceEqpLink> ScnioEqpList { get; set; }
    }
}
