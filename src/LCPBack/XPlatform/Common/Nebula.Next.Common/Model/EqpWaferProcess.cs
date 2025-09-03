using Nebula.Next.Common.RedisCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.Next.Common.Model
{
    public class EqpWaferProcess
    {
        public string EQP_ID { get; set; }

        public string CONTROL_STATE { get; set; }

        public string EQP_STATE { get; set; }

        public List<CarrierInfo> CARRIER_LIST { get; set; }

        public List<LotInfo> LOT_LIST { get; set; }
    }

    public class CarrierInfo
    {
        public string PORT_NO { get; set; }
        public string FOUP_ID { get; set; }
        public string LOT_IDS { get; set; }
        public string COUNTS { get; set; }
        public string RECIPE_IDS { get; set; }
        public string STATUS{ get; set; }
    }

    public class LotInfo
    {
        public string PORT_NO { get; set; }
        public string PRJOB_ID { get; set; }
        public string LOT_ID { get; set; }
        public string CARRIER_ID { get; set; }
        public int? COUNT { get; set; }
        public string RECIPE_ID { get; set; }
        public DateTime? JOB_IN { get; set; }
        public string STATUS { get; set; }
    }
}
