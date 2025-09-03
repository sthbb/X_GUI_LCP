using System;

namespace TNT.Engine.Entity.Config
{
    [DataBase("EAP")]
    [TableName("DB_CONFIG")]
    public class DataBaseConfig
    {
        [Key]
        public string NAME { get; set; }
        public string DES { get; set; }
        public TntDbType DATA_BASE { get; set; }
        public string CONN_STR { get; set; }
        [DefaultValue(DefaultValue.DateTimeDefaultNow)]
        public DateTime CREATE_TIME { get; set; }
        public DateTime UPDATE_TIME { get; set; }
    }
}
