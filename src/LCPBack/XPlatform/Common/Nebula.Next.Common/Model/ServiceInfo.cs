
using Nebula.Next.Common.Utilities;
using System;
using System.Reflection;

namespace Nebula.Next.Common.Model
{
    /// <summary>
    /// 服务描述
    /// </summary>
    public class ServiceInfo
    {
        /// <summary>
        /// 服务器名称
        /// </summary>
        public string MachineName { get; set; }
        /// <summary>
        /// 启动时传递的参数,用于指定配置等文件路径
        /// </summary>
        public string CmdArg { get; set; }
        /// <summary>
        /// 服务唯一标识编号
        /// </summary>
        public string ServiceName { get; set; }
        /// <summary>
        /// 服务组名
        /// </summary>
        public string ServiceGroup { get; set; }
        /// <summary>
        /// 服务类型
        /// </summary>
        public string ServiceType { get; set; }

        /// <summary>
        /// 心跳包间隔
        /// </summary>
        public int HeartBeatInterval { get; set; }

        /// <summary>
        ///目录结构:
        ///Root -|Config     配置及数据文件
        ///      |Log        日志
        ///      |WorkPath   应用程序目录
        ///      |WWW        网页文件
        /// </summary>
        public PathInfo Path = new PathInfo();
        /// <summary>
        /// 运行时信息
        /// </summary>
        public RuntimeInfo Runtime = new RuntimeInfo();

        public ServiceInfo GetCurrentDes()
        {
            //服务版本--注意.这是当前类Nebula.Next.Common的版本号.
            Runtime.ServiceVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            //服务目录
            Runtime.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            //占用内存
            Runtime.TakeMem = Environment.WorkingSet.ExtToByteDesString(ByteDesType.MB);
            //空余线程
            Runtime.FreeThread = ExtendEnvironment.FreeWorkerThreads;
            //活动线程
            Runtime.ActiveThread = ExtendEnvironment.ActiveThreadCount;
            //最大线程
            Runtime.MaxThread = ExtendEnvironment.MaxWorkerThreads;
            //当前时间
            Runtime.TimeTicks = DateTime.Now.Ticks;
            return this;
        }

        /// <summary>
        /// 支持的剧本
        /// </summary>
        public string[] ScenarioList { get; set; }

        //发送时间
        public DateTime SendTime { get; set; }
        //ServiceVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();
        //CpuCount = Environment.ProcessorCount;
        //HostUserName = Environment.UserName;
        ////DESKTOP - COU7I1Q 
        //HostName = Environment.MachineName;
        ////16 MB
        //TakeMem = Environment.WorkingSet.ExtToByteDesString(ByteDesType.MB);
        //ThreadsInfo = ExtendEnvironment.ThreadsInfo;
        ////.NET Core 3.1.5
        //FrameworkDescription = RuntimeInformation.FrameworkDescription;
        ////Microsoft Windows 10.0.19041
        //OSDescription = RuntimeInformation.OSDescription;
        ////Microsoft Windows NT 6.2.9200.0
        //OSVersion = Environment.OSVersion.ToString();
        ////X64
        //OSArchitecture = RuntimeInformation.OSArchitecture.ToString();
        //CurrentDirectory = Environment.CurrentDirectory;

        //ServiceStartTime = DateTime.Now;
        //HostIp = ExtendEnvironment.LocalIP;

    }

    public struct RuntimeInfo
    {
        /// <summary>
        /// 服务消耗内存值
        /// </summary>
        public String TakeMem { get; set; }
        public int MaxThread { get; set; }
        public int FreeThread { get; set; }
        public int ActiveThread { get; set; }
        /// <summary>
        /// 当前时间
        /// </summary>
        public long TimeTicks { get; set; }
        /// <summary>
        /// 服务版本
        /// </summary>
        public string ServiceVersion;
        /// <summary>
        /// 当前路径
        /// </summary>
        public string CurrentDirectory { get; set; }
    }


    public struct PathInfo
    {
        /// <summary>
        /// 系统根目录
        /// </summary>
        public string Root { get; set; }
        /// <summary>
        /// 配置文件及数据目录
        /// </summary>
        public string ConfigAndData { get; set; }
        /// <summary>
        /// 日志目录
        /// </summary>
        public string Log { get; set; }
        /// <summary>
        /// 网页目录
        /// </summary>
        public string WWW { get; set; }
        /// <summary>
        /// 程序文件路径
        /// </summary>
        public string WorkPath { get; set; }
        /// <summary>
        /// PID文件
        /// </summary>
        public string PidFilePath { get; set; }
    }

}
