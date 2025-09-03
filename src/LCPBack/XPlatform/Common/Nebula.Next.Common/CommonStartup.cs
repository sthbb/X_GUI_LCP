using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.IO;
using System.Text;
using System.Threading;

namespace Nebula.Next.Common
{
    public static class CommonStartup
    {
        public static ServiceInfo InitServiceInfo(string cmdArg, string svrGroup = "OTHER", string svrType = "OTHER", bool isWeb = false)
        {
            StringBuilder sbError = new StringBuilder();
            if (string.IsNullOrWhiteSpace(cmdArg)) sbError.AppendLine($"CommandLineArgs Is Null!");
            if (string.IsNullOrWhiteSpace(svrGroup)) sbError.AppendLine($"ServiceGroup Is Null!");
            if (string.IsNullOrWhiteSpace(svrType)) sbError.AppendLine($"ServiceType Is Null!");
            if (sbError.Length > 1)
            {
                Console.WriteLine(sbError.ToString());
                //输出错误,暂停执行
                new EventWaitHandle(false, EventResetMode.ManualReset).WaitOne();
            }

            ServiceInfo ServiceInfo = new ServiceInfo();
            ServiceInfo.MachineName = GetMachineName();
            ServiceInfo.CmdArg = cmdArg;
            ServiceInfo.ServiceGroup = svrGroup;
            ServiceInfo.ServiceType = svrType;

            //home/eap_core/service/controlCenter/Nebula.Next.ControlCenter  controlCenter
            //Console.WriteLine($"AppDomain.CurrentDomain.BaseDirectory:{AppDomain.CurrentDomain.BaseDirectory}");
            //Console.WriteLine($"Environment.CurrentDirectory:{Environment.CurrentDirectory}");
            //Console.WriteLine($"Directory.GetCurrentDirectory():{Directory.GetCurrentDirectory() }");

            var basPath = string.Empty;
            var workPath = AppDomain.CurrentDomain.BaseDirectory;
#if DEBUG  //调试环境
            //网页
            if (isWeb) basPath = Directory.GetParent(Environment.CurrentDirectory).FullName;
            //控制台
            else basPath = Directory.GetParent(workPath).Parent.Parent.Parent.Parent.FullName;

            basPath = Path.Combine(basPath, "publish");
#else //正式环境
            
            basPath = Directory.GetParent(workPath).Parent.Parent.FullName;
            if (basPath.EndsWith("\\bin"))//封装成nuget时，不能识别调试环境
            {
                if (isWeb) basPath = Directory.GetParent(Environment.CurrentDirectory).FullName;
                else basPath = Directory.GetParent(workPath).Parent.Parent.Parent.Parent.FullName;
                basPath = Path.Combine(basPath, "publish");
            }
#endif

            ServiceInfo.Path.Root = basPath;
            ServiceInfo.Path.WorkPath = workPath;
            ServiceInfo.Path.ConfigAndData = Path.Combine(ServiceInfo.Path.Root, "data", ServiceInfo.CmdArg);
            ServiceInfo.Path.Log = Path.Combine(ServiceInfo.Path.Root, "log", ServiceInfo.CmdArg);
            ServiceInfo.Path.WWW = Path.Combine(ServiceInfo.Path.Root, "www", ServiceInfo.CmdArg);
            ServiceInfo.Path.PidFilePath = Path.Combine(ServiceInfo.Path.ConfigAndData, $"{ServiceInfo.CmdArg}.pid");

            if (!Directory.Exists(ServiceInfo.Path.Root)) sbError.AppendLine($"Service Root Path:[{ServiceInfo.Path.Root}] Is Not Exists!");
            if (!Directory.Exists(ServiceInfo.Path.WorkPath)) sbError.AppendLine($"Service Work Path:[{ServiceInfo.Path.WorkPath}] Is Not Exists!");
            if (!Directory.Exists(ServiceInfo.Path.ConfigAndData)) sbError.AppendLine($"Service Config Path:[{ServiceInfo.Path.ConfigAndData}] Is Not Exists!");
            if (!Directory.Exists(ServiceInfo.Path.Log)) sbError.AppendLine($"Service Log Is Path:[{ServiceInfo.Path.Log}] Not Exists!");
            if (isWeb && !Directory.Exists(ServiceInfo.Path.WWW)) sbError.AppendLine($"Service WWW Is Path:[{ServiceInfo.Path.WWW}] Not Exists!");
            if (sbError.Length > 1)
            {
                Console.WriteLine(sbError.ToString());
                //输出错误,暂停执行
                new EventWaitHandle(false, EventResetMode.ManualReset).WaitOne();
            }

            Console.WriteLine($"Root Path:\t{ServiceInfo.Path.Root}");
            Console.WriteLine($"WorkPath Path:\t{ServiceInfo.Path.WorkPath}");
            Console.WriteLine($"Log Path:\t{ServiceInfo.Path.Log}");
            Console.WriteLine($"Config Path:\t{ServiceInfo.Path.ConfigAndData}");
            if (isWeb) Console.WriteLine($"WWW Path:\t{ServiceInfo.Path.WWW}");
            return ServiceInfo;

        }
        public static IHostBuilder GetDefaultHost(ServiceInfo svrInfo)
        {
            //未捕获的系统异常。需要重视起来。
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler((s, e) =>
            {
                Console.Error.WriteLine($"{DateTime.Now}发生未捕获的系统异常。\r\n{e.ExceptionObject}\r\n\r\n\r\n");
            });
            //在配置目录输出PID文件
            File.WriteAllText(svrInfo.Path.PidFilePath, Environment.ProcessId.ToString(), new UTF8Encoding(false));
            //监听退出事件，自动删除PID
            AppDomain.CurrentDomain.ProcessExit += new EventHandler((s, e) => File.Delete(svrInfo.Path.PidFilePath));

            var hostBuilder = Host.CreateDefaultBuilder();
            hostBuilder.ConfigureHostConfiguration(config =>
            {
                config
                .SetBasePath(svrInfo.Path.ConfigAndData)
                .AddJsonFile("appsettings.json", true, true);
            });
            return hostBuilder;
        }
        public static AppSettings AddBaseService(this IServiceCollection services, ServiceInfo svrInfo, IConfigurationSection cSection)
        {
            services.Configure<AppSettings>(cSection);
            var settings = cSection.Get<AppSettings>();
            svrInfo.HeartBeatInterval = settings.HeartBeatTime;
            svrInfo.ServiceName = settings.AppName;
            services.AddSingleton<Log>()//注入日志处理服务
                   .AddSingleton<Basic>()//注入日志处理服务
                   .AddSingleton<Msg>()//注入日志处理服务
                   .AddSingleton<Signal>()//注入日志处理服务
                   .AddSingleton(svrInfo)//注入心跳包配置
                   .AddHostedService<HeartBeatTask>();//开启后台心跳包服务
            services.AddLogging(loggingBuilder =>//配置日志
            {
                //loggingBuilder.AddConfiguration(config.GetSection("Logging"));
                loggingBuilder.AddConsole();
            });
            return settings;
        }

        public static string GetMachineName()
        {
            if (!OperatingSystem.IsLinux())
            {
                return Environment.MachineName;
            }
            //MachineName :linux 如果带有域名，用Environment.MachineName不能获取到，它只能获取点号前的名称
            string filePath = "/etc/hostname"; //centos 主机文件名放在这个路径的文件里面
            if (!System.IO.File.Exists(filePath))
            {
                return Environment.MachineName;
            }
            return System.IO.File.ReadAllText(filePath).Replace(Environment.NewLine, string.Empty).Trim();
        }
    }

}
