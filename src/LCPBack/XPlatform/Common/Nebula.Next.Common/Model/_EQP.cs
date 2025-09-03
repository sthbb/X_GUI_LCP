using System;
using TNT.Engine.Entity;

namespace Nebula.Next.Common.Model
{
    [DataBase("EAP")]
    [TableName("EQP")]
    public class _EQP
    {
        [Key]
        public string EQP_ID { get; set; }

        public string EQP_OBJ_ID { get; set; }

        public string MODEL_ID { get; set; }

        public string EQP_TYPE { get; set; }

        public string UPPER_EQP_ID { get; set; }

        public string UPPER_EQP_OBJ_ID { get; set; }

        public string FAC_ID { get; set; }

        public string AREA_ID { get; set; }
        public string EQP_DESC { get; set; }
        public string EQP_STATE { get; set; }
        public string CONTROL_STATE { get; set; }
        public int STATE_CODE { get; set; }
        public string RECIPE_ID { get; set; }
        public string MAT_ID { get; set; }
        public string MAT_TYPE { get; set; }
        public string MAINT_FLAG { get; set; }
        public string REPAIRE_FLAG { get; set; }
        public string BUFFER_OUT { get; set; }
        public string BUFFER_OUT_TYPE { get; set; }
        public string EVENT_NAME { get; set; }
        public DateTime EVENT_TIME { get; set; }
        public float OEE { get; set; }
        public string LOT_ID { get; set; }
        //public int ROWS { get; set; }
        //public int COLUMNS { get; set; }
        //public int BLOCK { get; set; }
        public string CUSTCODE { get; set; }
        //public string DIEPART { get; set; }
        public string PROD_TYPE { get; set; }
        public string MES_STATE { get; set; }
        public DateTime MES_STATE_CHANGE_TIME { get; set; }
        public string MES_STATE_CHANGE_RULE { get; set; }

    }
}
