using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System;

namespace Nebula.Next.Common.RedisCommon
{
    public class Signal : BaseCommon
    {
        ILogger _logger;
        public Signal(IOptions<AppSettings> options, ILoggerFactory logger) : base(options)
        {
            _logger = logger.CreateLogger(options.Value.AppName);
        }


        /// <summary>
        /// 订阅配置更新事件
        /// </summary>
        /// <param name="callBack"></param>
        public IDisposable SubEventTopic<T>(TopicKey key, Action<T> callBack) =>
            Subscribe<T>((_, msg) => callBack(msg), $"{key}_{AppName}");

        /// <summary>
        /// 发布配置更新消息
        /// </summary> 
        /// <param name="serviceName"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public long SendSignal<T>(TopicKey key, string serviceName, T msg) => Publish(key, serviceName, msg);
        /// <summary>
        /// 发送自身的消息
        /// </summary>
        /// <param name="key"></param>
        /// <param name="serviceName"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public long SendSelfEvent<T>(TopicKey key, T msg) => Publish(key, AppName, msg);
    }
}
