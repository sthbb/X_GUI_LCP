using System;
using Microsoft.Extensions.Hosting;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Nebula.Next.Common.Base
{
    public abstract class BaseBackground : BackgroundService
    {
        protected Log _log;
        protected Basic _basic;
        protected Signal _signal;
        protected Msg _msg;
        protected AppSettings _appSettings;
        protected IServiceProvider _services;
        public BaseBackground(IServiceProvider services)
        {
            _log = services.GetService<Log>();
            _basic = services.GetService<Basic>();
            _signal = services.GetService<Signal>();
            _msg = services.GetService<Msg>();
            _appSettings = services.GetService<IOptions<AppSettings>>()?.Value;
            _services = services;
        }
    }
}
