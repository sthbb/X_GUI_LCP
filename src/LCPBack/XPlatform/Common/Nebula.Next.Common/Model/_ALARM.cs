using System;
using TNT.Engine.Entity;

namespace Nebula.Next.Common.Model
{
    [DataBase("EAP")]
    [TableName("ALARM")]
    public class _ALARM
    {
        [Key]
        public string ALARM_ID { get; set; }

        [Key]
        public string EQP_ID { get; set; }

        public string ALARM_LEVEL { get; set; }

        public string ALARM_TEXT { get; set; }

        public string ALARM_STATE { get; set; }

        public DateTime EVENT_TIME { get; set; }

        //public string CRITICAL_ALARM { get; set; }

        //public string LOT_ID { get; set; }

        //public string RECIPE_ID { get; set; }
    }
}
