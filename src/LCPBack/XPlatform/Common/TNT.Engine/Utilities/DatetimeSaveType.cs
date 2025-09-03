using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TNT.Engine.Utilities
{
    /// <summary>
    /// 日期格式转换
    /// </summary>
    public static class DatetimeSaveType
    {
        /// <summary>
        /// 日期转字符串保存(DateTime => string)
        /// </summary>
        public const string DATE_TO_STRING = "DATE_TO_STRING";
        /// <summary>
        /// 日期格式不变，仍以日期格式保存到数据库(DateTime => DateTime)
        /// </summary>
        public const string DATE_TO_DATE = "DATE_TO_DATE";

        /// <summary>
        /// 以使不同数据库存储相同的内容，默认规则为：日期格式转字符串格式保存
        /// </summary>
        private static string dateType = DATE_TO_STRING;

        /// <summary>
        /// 设置日期格式转字符串格式
        /// </summary>
        public static void SetDateToString()
        {
            dateType = DATE_TO_STRING;
        }
        /// <summary>
        /// 设置日期以原日期格式保存
        /// </summary>
        public static void SetDateToDate()
        {
            dateType = DATE_TO_DATE;
        }
        /// <summary>
        /// 是否为日期转字符串格式保存
        /// </summary>
        /// <returns></returns>
        public static bool IsDateToString()
        {
            return dateType == DATE_TO_STRING;
        }
        /// <summary>
        /// 是否为日期原数据格式保存
        /// </summary>
        /// <returns></returns>
        public static bool IsDateToDate()
        {
            return dateType == DATE_TO_DATE;
        }
    }
}
