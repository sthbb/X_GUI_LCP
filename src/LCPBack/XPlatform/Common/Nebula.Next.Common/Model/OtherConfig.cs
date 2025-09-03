using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace Nebula.Next.Common.Model
{
    /// <summary>
    /// 其它服务基本信息（除host.scnio外的其它服务如ifs,center ,log）
    /// </summary>
    public class OtherConfig
    {
        /// <summary>
        /// 服务注册的唯一标识编号
        /// </summary>
        public String SvrId { get; set; }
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
        /// <summary>
        /// 其它服务特定信息
        /// </summary>
        public Object OtherData { get; set; }
    }
}
