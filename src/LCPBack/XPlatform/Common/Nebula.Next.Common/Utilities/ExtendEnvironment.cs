using System;
using System.Linq;
using System.Net;
using System.Threading;

namespace Nebula.Next.Common.Utilities
{
    public static class ExtendEnvironment
    {
        /// <summary>
        /// 返回线程池中活动的线程数
        /// </summary>
        public static int ActiveThreadCount
        {
            get => MaxWorkerThreads - FreeWorkerThreads;
        }
        /// <summary>
        /// 获得最大的线程数量
        /// </summary>
        public static int MaxWorkerThreads
        {
            get
            {  //获得最大的线程数量
                ThreadPool.GetMaxThreads(out int _MaxWorkerThreads, out _);
                return _MaxWorkerThreads;
            }
        }
        /// <summary>
        /// 当前可用的线程数量
        /// </summary>
        public static int FreeWorkerThreads
        {
            get
            {  //获得最大的线程数量
                ThreadPool.GetAvailableThreads(out int _free, out _);
                return _free;
            }
        }
        public static string ThreadsInfo { get => $"Max:[{ MaxWorkerThreads}]\tFree:[{FreeWorkerThreads}]\tActive:[{ActiveThreadCount}]"; }


        /// <summary>
        /// 本机IP
        /// </summary>
        public static string[] LocalIP
        {
            get => Dns.GetHostEntry(Environment.MachineName).AddressList.Where(obj => obj.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).Select(ip => ip.ToString()).ToArray();
        }
    }
}
