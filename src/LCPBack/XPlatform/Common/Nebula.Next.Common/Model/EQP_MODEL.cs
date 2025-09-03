using TNT.Engine.Entity;

namespace Nebula.Next.Common.Model
{
    [DataBase("EAP")]
    [TableName("EQP_MODEL")]
    public class _EQP_MODEL
    {
        [Key]
        public string MODEL_ID { get; set; }

        public string MODEL_TYPE { get; set; }

        public string MODEL_DESC { get; set; }
        public string VENDOR_ID { get; set; }
        public string VENDOR_DESC { get; set; }
        public string RECIPE_PROD_PATH { get; set; }
        public string RECIPE_ENG_PATH { get; set; }
    }
}
