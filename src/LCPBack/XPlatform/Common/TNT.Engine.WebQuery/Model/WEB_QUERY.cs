using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.Entity;

namespace TNT.Engine.WebQuery.Model
{
    /// <summary>
    /// SQL语句
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("WEB_QUERY")]
    public class WEB_QUERY
    {
        /// <summary>
        /// 查询标识
        /// </summary>
        public string QUERY_ID { get; set; } = string.Empty;

        /// <summary>
        /// 版本
        /// </summary>
        public string VERSION { get; set; } = string.Empty;

        /// <summary>
        /// SQL语句
        /// </summary>
        public string QUERY_STR { get; set; } = string.Empty;

        /// <summary>
        /// SQL描述
        /// </summary>
        public string QUERY_DESC { get; set; } = string.Empty;

        /// <summary>
        /// 数据库类型（SQLSERVER/ORACLE等）
        /// </summary>
        public string SQL_TYPE { get; set; } = string.Empty;

        /// <summary>
        /// 系统名称（EAP/EES/EC3I等）
        /// </summary>
        public string SYS_NAME { get; set; } = string.Empty;

        //public string REMARK

        /// <summary>
        /// 数据库key值（EAP/EES/EC3I等）
        /// </summary>
        public string CONN_STR { set; get; } = string.Empty;
    }
}
