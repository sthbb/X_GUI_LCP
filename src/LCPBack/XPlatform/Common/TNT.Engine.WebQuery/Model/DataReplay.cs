using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TNT.Engine.WebQuery.Model
{
    public class DataReplay
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public StatusCode REPLEY_CODE { get; set; } = StatusCode.BadRequest;
        /// <summary>
        /// 数据集
        /// </summary>
        public DataTable? DATA_TABLE { get; set; }
        /// <summary>
        /// 数据行数或语句影响行数
        /// </summary>
        public int COUNT { get; set; }
        /// <summary>
        /// 数据总行数
        /// </summary>
        public int SUM { get; set; }
        /// <summary>
        /// 单值查询的结果
        /// </summary>
        public object? VALUE { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public string? INFO { get; set; }
    }
}
