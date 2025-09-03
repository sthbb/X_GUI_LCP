using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.Utilities;

namespace Nebula.Next.Common.Base
{
    public abstract class BaseServiceConfig: BaseBackground
    {
        protected ServiceInfo _svrInfo;
        public BaseServiceConfig(IServiceProvider services) : base(services)
        {
            _svrInfo = services.GetService<ServiceInfo>();
            InitServiceConfig();
        }

        public virtual void InitServiceConfig()
        {
            OtherConfig serviceConfig = null;
            try
            {
                serviceConfig = _basic.GetConfig<OtherConfig>(_basic.AppName);
            }
            catch (Exception ex)
            {
                _log.AddError($"{_basic.AppName} 获取GetConfig 异常;" + ex.ToString());
            }

            if (serviceConfig == null)
            {
                serviceConfig = new OtherConfig();
                serviceConfig.SvrId = _basic.AppName;
                serviceConfig.EventTime = DateTime.Now;
                serviceConfig.StartTime = DateTime.Now;
                serviceConfig.EventUser = "System";
                serviceConfig.EventMsg = "ProgramBase read config.";
                serviceConfig.EventObjId = Guid.NewGuid().ToString();
                serviceConfig.IpList = ExtendEnvironment.LocalIP.ToList();
                _basic.AddConfig(_basic.AppName, serviceConfig);
            }
            else
            {
                serviceConfig.StartTime = DateTime.Now;
                serviceConfig.EventObjId = Guid.NewGuid().ToString();
                _basic.AddConfig(_basic.AppName, serviceConfig);
            }
        }
    }


}
