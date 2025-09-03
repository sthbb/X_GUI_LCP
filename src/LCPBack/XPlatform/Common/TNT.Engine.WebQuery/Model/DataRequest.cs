using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TNT.Engine.WebQuery.Model
{
    public class DataRequest
    {
        public string? NAME { get; set; }
        public string? VERSION { get; set; }
        /// <summary>
        /// 分页查询时使用-页数
        /// </summary>
        public int PAGE { get; set; }
        /// <summary>
        /// 分页查询时使用-每页行数
        /// </summary>
        public int SIZE { get; set; }

        public RequestType REQUEST_TYPE { get; set; }
        /// <summary>
        /// 更新字段
        /// </summary>
        public Dictionary<string, object>? PARMS_CONTENT { get; set; }

        /// <summary>
        /// 条件参数字段
        /// </summary>
        public ValueTuple<string, object>[]? PARMS_WHERE { get; set; }
               
        //public TransParam[] TRANS_PARMS
        public ValueTuple<RequestType, string, Dictionary<string, object>, ValueTuple<string, object>[]>[]? PARMS { get; set; }
        
        /// <summary>
        /// 连接系统名(默认:EAP)
        /// </summary>
        public string CONN_SYS_NAME { get; set; } = "EAP";
        
        /// <summary>
        /// web_query 所属系统名（如EAP,EC3I)
        /// </summary>
        public string? SYS_NAME { get; set; }

    }
}
