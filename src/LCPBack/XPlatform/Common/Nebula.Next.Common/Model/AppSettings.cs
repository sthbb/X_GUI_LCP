using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using TNT.Engine.Entity;

namespace Nebula.Next.Common.Model
{
    public class AppSettings
    {
        public string AppName { get; set; }
        public LogLevel LogLevel { get; set; }
        public ConnInfo ConnStr { get; set; }
        public int HeartBeatTime { get; set; }
        /// <summary>
        /// 系统日志.按天保存, 包含一切系统(SECS)信息
        /// </summary>
        public string SecsLogFilePath { get; set; }

        /// <summary>
        /// 日志文件过滤等级
        /// </summary>
        public LogLevel LogFileLevel { get; set; }
        public string PasswordSecretKey { get; set; }
        public string PasswordSecretIV { get; set; }

        /// <summary>
        /// 前端域名
        /// </summary>
        public string FrontDomain { get; set; }

        public Token Token { get; set; }

        public Token RefreshToken { get; set; }

        public int RpcTimeout { get; set; }
        public string IfsAppName { get; set; }
        public string EesSvrAppName { get; set; }
        public ExternalUrl ExternalUrl { get; set; }
        
        /// <summary>
        /// 对接外部系统接口
        /// </summary>
        public ExternalSrvInfo ExternalSrvInfo { get; set; }
        /// <summary>
        /// 可加载那些类型的菜单，加载多种类型，各类型以逗号分隔
        /// </summary>
        public string LoadMenuTypes { get; set; }
    }
    public struct RedisConfig
    {
        public HashSet<string> ClusterArray { get; set; }
        public string BasicConfig { get; set; }
    }

    public struct ExternalUrl
    {
        public string MesUrl { get; set; }
    }

    public struct ExternalSrvInfo
    {
        //供PPC模块调用EAP-PPC服务接口使用
        public ParameterProcessControl ppc{ get; set; }

        //供WMC模块调用EAP-WMC服务接口使用
        public WaferMapConvert wmc { get; set; }
    }

    public struct ConnInfo
    {
        public DataBase DataBase { get; set; }
        /// <summary>
        /// Redis集群连接信息
        /// </summary>
        public RedisConfig RedisConfig { get; set; }

    }
    public struct DataBase
    {
        //系统数据库
        public string BaseKey { get; set; }
        public string BaseValue { get; set; }
        public TntDbType BaseType { get; set; }
        //EAP 数据库
        public string EapKey { get; set; }
        public string EapValue { get; set; }
        public TntDbType EapType { get; set; }

        //InfluxDB FDC 时序数据库
        public string InfluxDB_Token { get; set; }
        public string InfluxDB_Bucket { get; set; }
        public string InfluxDB_Org { get; set; }
        public string InfluxDB_Url { get; set; }

        //系统数据库
        public string Key { get; set; }
        public string Value { get; set; }
        public TntDbType Type { get; set; }

        //日志数据库
        public string LogKey { get; set; }
        public string LogValue { get; set; }
        public TntDbType LogType { get; set; }

        //指标数据库
        public string IndexKey { get; set; }
        public string IndexValue { get; set; }
        public TntDbType IndexType { get; set; }
    }
    public struct Token
    {
        public string Secret { get; set; }

        public string Issuer { get; set; }

        public string Audience { get; set; }

        public int AccessExpiration { get; set; }

        public int RefreshExpiration { get; set; }
    }
    public struct ParameterProcessControl
    {
        public string ServerName { get; set; } 
    }

    public struct WaferMapConvert
    {
        public string ServerName { get; set; }
    }
    
}
