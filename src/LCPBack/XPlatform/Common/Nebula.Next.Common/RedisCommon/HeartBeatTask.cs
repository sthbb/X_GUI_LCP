using Microsoft.Extensions.Hosting;
using Nebula.Next.Common.Model;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nebula.Next.Common.RedisCommon
{
    public class HeartBeatTask : BackgroundService
    {
        Basic _basic;
        ServiceInfo _opts;
        Log _log;
        public HeartBeatTask(
            Basic basic,
            ServiceInfo opts,
            Log log)
        {
            _basic = basic;
            _opts = opts;
            _log = log;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_opts.HeartBeatInterval * 1000);
                    _opts.SendTime = DateTime.Now;
                    _basic.AddHeartBeat(_opts);
                }
                catch (Exception ex) {
                    _log.AddError($"服务:{_opts.ServiceName} 心跳包出错", ex);
                    await Task.Delay(100);
                }
            }
        }

    }

}
