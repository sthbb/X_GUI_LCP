using TNT.Engine.Entity;

namespace Nebula.Next.Common.Model
{
    [DataBase("EAP")]
    [TableName("EQP_CONFIG")]
    public class EQP_CONFIG
    {
        [Key]
        public string EQP_ID { get; set; }
        [Key]
        public string CONFIG_TYPE { get; set; }
        [Key]
        public string CONFIG_ITEM { get; set; }
        public string CONFIG_VAL { get; set; }
        public string CONFIG_DESC { get; set; }
    }
}
