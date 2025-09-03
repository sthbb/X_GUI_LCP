using System;

namespace Nebula.Next.Utilities
{
    public static class TimeUtil
    {
        /// <summary>
        /// get day count
        /// </summary>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public static int GetWorkDay(DateTime beginDate, DateTime endDate)
        {
            if (beginDate > endDate)
            {
                (endDate, beginDate) = (beginDate, endDate);
            }
            int i = 0;
            TimeSpan p_Day = endDate - beginDate;
            for (int x = 0; x < p_Day.Days; x++)
            {
                if (beginDate.DayOfWeek != DayOfWeek.Sunday && beginDate.DayOfWeek != DayOfWeek.Saturday)
                {
                    i++;
                }
                beginDate = beginDate.AddDays(1);
            }
            return i;
        }

        /// <summary>
        /// get Month count
        /// </summary>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public static int GetMonthDifference(DateTime? beginDate, DateTime? endDate)
        {
            if (beginDate == null || endDate == null) return 0;
            if (beginDate.Value == endDate.Value) return 0;
            DateTime begDate, enDate;
            if (beginDate > endDate)
            {
                begDate = endDate.Value;
                enDate = beginDate.Value;
            }
            else
            {
                begDate = beginDate.Value;
                enDate = endDate.Value;
            }
            return (enDate.Year - begDate.Year) * 12 + (enDate.Month - begDate.Month);
        }

        /// <summary>
        /// get Current DateTime (yyyyMMddHHmmssfff)
        /// </summary>
        /// <returns></returns>
        public static string GetNowDateTime()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }

        public static string GetDateTimeNow()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static string GetNowDateTime_FileNameSuffix()
        {
            return DateTime.Now.ToString("_yyyyMMdd_HHmmss");
        }

        public static string GetNowDateTime_LogType()
        {
            return "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ms") + "]";
        }

        public static DateTime GetNowDateTime_DateTime()
        {
            return DateTime.Now;
        }

        public static int CompareDateTime(DateTime dt1, DateTime dt2, string type)
        {
            TimeSpan ts1 = new(dt1.Ticks);
            TimeSpan ts2 = new(dt2.Ticks);

            TimeSpan ts_diff = ts2.Subtract(ts1).Duration();
            var diff = type switch
            {
                "day" => Convert.ToInt32(ts_diff.TotalDays),
                "hour" => Convert.ToInt32(ts_diff.TotalHours),
                "minute" => Convert.ToInt32(ts_diff.TotalMinutes),
                "second" => Convert.ToInt32(ts_diff.TotalSeconds),
                "millisecond" => Convert.ToInt32(ts_diff.TotalMilliseconds),
                _ => Convert.ToInt32(ts_diff.TotalMilliseconds),
            };
            return diff;
        }

        public static string StringToDateTimeType(string parameter)
        {
            if (!String.IsNullOrEmpty(parameter))
            {
                try
                {
                    DateTime dtvalue = DateTime.Parse(parameter);
                    string dt = string.Format("{0:yyyy-MM-dd HH:mm:ss}", dtvalue);
                    return dt;
                }
                catch
                {
                    return parameter;
                }
            }
            else
            {
                return parameter;
            }
        }

        public static string StringToDateType(string parameter)
        {
            try
            {
                if (!String.IsNullOrEmpty(parameter))
                {
                    DateTime dtvalue = DateTime.Parse(parameter);
                    string dt = string.Format("{0:yyyy-MM-dd}", dtvalue);
                    return dt;
                }
                else
                {
                    return parameter;
                }
            }
            catch
            {
                return parameter;
            }
           
        }

        /// <summary>
        /// get Current DateTime (yyyyMMddHHmmssffffff)
        /// </summary>
        /// <returns></returns>
        public static string GetNowDateTime_20()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssffffff");
        }
    }
}