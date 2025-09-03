using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Tasks;
using TNT.Engine.Entity;

namespace Nebula.Next.Common.RedisCommon
{
    public class Log : BaseCommon
    {
        ILogger _logger;
        string _appName;
        int _pid;
        LogLevel _level;
        BlockingCollection<LogEntity> _blockingQueue;
        public Log(IOptions<AppSettings> options, ILoggerFactory logger) : base(options)
        {
            _logger = logger.CreateLogger(appSettings.AppName);
            _appName = appSettings.AppName;
            _pid = Process.GetCurrentProcess().Id;
            _blockingQueue = new BlockingCollection<LogEntity>();
            _level = appSettings.LogLevel;
            Task.Factory.StartNew(() =>
            {
                foreach (LogEntity res in _blockingQueue.GetConsumingEnumerable())
                {
                    try
                    {
                        ListAdd($"Log_{appSettings.AppName}", res);
                    }
                    catch (Exception exc) { try { Console.Error.WriteLine(exc.ToString()); } catch { } }
                }
            }, TaskCreationOptions.LongRunning);
        }
        public void SetLogLevel(LogLevel level)
        {
            _level = level;
        }
        void AddLog(string msg, LogLevel level = LogLevel.Warning, string tag = "None", Exception ex = default, string logType = "None", string eventType = "None")
        {
            try
            {
                DateTime dt = DateTime.Now;
                if (level >= _level)
                {
                    _blockingQueue.Add(new LogEntity()
                    {
                        Message = msg,
                        Tag = tag,
                        Exception = ex?.ToString(),
                        LogLevel = level,
                        OccurredTime = dt,
                        LogType = logType,
                        ServiceName = _appName,
                        EventType = eventType,
                        PID = _pid
                    });
                }
                _logger.Log(level, $"{dt}: {msg}");
            }
            catch (Exception exc) { try { Console.WriteLine(exc.ToString()); } catch { } }
        }
        public void AddTrace(string msg, string tag = "None", string _logType = "None", string eventType = "None")
        {
            AddLog(msg, LogLevel.Trace, tag, logType: _logType, eventType: eventType);
        }
        public void AddDebug(string msg, string tag = "None", string _logType = "None", string eventType = "None")
        {
            AddLog(msg, LogLevel.Debug, tag, logType: _logType, eventType: eventType);
        }
        public void AddInfo(string msg, string tag = "None", string _logType = "None", string eventType = "None")
        {
            AddLog(msg, LogLevel.Information, tag, logType: _logType, eventType: eventType);
        }
        public void AddWarning(string msg, string tag = "None", string _logType = "None", string eventType = "None")
        {
            AddLog(msg, LogLevel.Warning, tag, logType: _logType, eventType: eventType);
        }
        public void AddError(string msg, Exception ex = default, string tag = "None", string _logType = "None", string eventType = "None")
        {
            AddLog(msg, LogLevel.Error, tag, ex, logType: _logType, eventType: eventType);
        }
        public void AddCritical(string msg, string tag = "None", string _logType = "None", string eventType = "None")
        {
            AddLog(msg, LogLevel.Critical, tag, logType: _logType, eventType: eventType);
        }
    }
    [DataBase("BASE")]
    [TableName("LOG")]
    public class LogEntity
    {
        [Key]
        [DefaultValue(DefaultValue.Autoincrement)]
        public Int64 ID { get; set; }
        [IsIndex]
        public LogLevel LogLevel { get; set; }
        public object Message { get; set; }
        /// <summary>
        /// 相关ID 标识
        /// </summary>
        [IsIndex]
        public string Tag { get; set; }
        /// <summary>
        /// 日志类型 SECES 等等
        /// </summary>
        [IsIndex]
        public string LogType { get; set; }
        /// <summary>
        /// 事件. 连接 断开连接 收到数据 等
        /// </summary>
        [IsIndex]
        public string EventType { get; set; }
        /// <summary>
        /// 发生日志的服务名称
        /// </summary>
        [IsIndex]
        public string ServiceName { get; set; }
        public string Exception { get; set; }
        [IsIndex]
        public DateTime OccurredTime { get; set; }
        public int PID { get; set; }
    }
}
