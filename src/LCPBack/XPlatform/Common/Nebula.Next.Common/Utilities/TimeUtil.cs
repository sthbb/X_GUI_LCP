using System;
using System.Globalization;

namespace Nebula.Next.Common.Utilities
{
    public class TimeUtil
    {
        private static DateTime timeflag = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1), TimeZoneInfo.Utc, TimeZoneInfo.Local);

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
                DateTime temp = beginDate;
                beginDate = endDate;
                endDate = temp;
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
        /// get Current DateTime (yyyyMMddHHmmssffffff)
        /// </summary>
        /// <returns></returns>
        public static string GetNowDateTime_20()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssffffff");
        }
        /// <summary>
        /// get Current DateTime (yyyyMMddHHmmssfff)
        /// </summary>
        /// <returns></returns>
        public static string GetNowDateTime()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }
        /// <summary>
        /// get Current DateTime (yyMMddHHmmss)
        /// </summary>
        /// <returns></returns>
        public static string GetNowDateTIme_12()
        {
            return DateTime.Now.ToString("yyMMddHHmmss");
        }

        /// <summary>
        /// 获取Systembyte
        /// </summary>
        /// <returns></returns>
        /// systembyte 最大 ff ff ff ff   4294967295
        public static string GetNowDateTime_Systembyte()
        {
            return DateTime.Now.ToString("mmssffffff").Substring(1);
        }

        public static string GetNowDateTIme_14()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmss");
        }
        /// <summary>
        /// get Current DateTime (yyMMddHHmmssff)
        /// </summary>
        /// <returns></returns>
        public static string GetNowDateTIme_16()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssff");
        }


        public static DateTime GetNowDateTime_DateTime()
        {
            return DateTime.Now;
        }

        public static decimal CompareDateTime(DateTime dt1, DateTime dt2, string type)
        {
            decimal diff = 0;

            TimeSpan ts1 = new TimeSpan(dt1.Ticks);
            TimeSpan ts2 = new TimeSpan(dt2.Ticks);

            TimeSpan ts_diff = ts2.Subtract(ts1).Duration();

            switch (type)
            {
                case "day":
                    diff = Convert.ToDecimal(ts_diff.TotalDays);
                    break;
                case "hour":
                    diff = Convert.ToDecimal(ts_diff.TotalHours);
                    break;
                case "minute":
                    diff = Convert.ToDecimal(ts_diff.TotalMinutes);
                    break;
                case "second":
                    diff = Convert.ToDecimal(ts_diff.TotalSeconds);
                    break;
                case "millisecond":
                    diff = Convert.ToDecimal(ts_diff.TotalMilliseconds);
                    break;
                default:
                    diff = Convert.ToDecimal(ts_diff.TotalMilliseconds);
                    break;
            }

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
            }
            return parameter;
        }

        public static bool CheckLisenceTime(string lisenceTime, ref string newLisenceTime)
        {
            bool flag = false;
            string expireDataTime = "2018/08/31";

            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = "yyyy/MM/dd";

            DateTime beforeDt = Convert.ToDateTime(lisenceTime, dtFormat);

            string currDataTime = beforeDt.AddDays(1).ToShortDateString();
            DateTime currDt = Convert.ToDateTime(currDataTime, dtFormat);
            DateTime expireDt = Convert.ToDateTime(expireDataTime, dtFormat);
            newLisenceTime = currDataTime;
            if (DateTime.Compare(currDt, expireDt) == 1)
            {
                // lisence Out
                flag = true;
            }

            return flag;
        }

        public static string DateToStr8(string strDate)
        {
            string YDate = strDate.Substring(0, 4);
            string MDate = strDate.Substring(5, 2);
            string Day = strDate.Substring(8, 2);

            string Date = YDate + MDate + Day;

            return Date;
        }

        public static string DateToFull(string shortDate)
        {
            if (shortDate == "年" || shortDate == "月" || shortDate == "周")
            {
                return shortDate;
            };

            string M = shortDate.Substring(0, 2);
            string D = shortDate.Substring(3, 2);

            string Year = DateTime.Now.Year.ToString();

            string FullDate = Year + "-" + M + "-" + D + " " + "00:00:00";
            return FullDate;
        }

        public static DateTime GetTime(long TimeStamp)
        {
            //DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            return timeflag.AddSeconds(TimeStamp);
        }

        public static string GetTimeByUsed(long TimeStamp)//sec
        {
            //DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            //var use = timeflag.AddSeconds(TimeStamp) - timeflag;
            var use = TimeSpan.FromSeconds(TimeStamp);
            return $"{use.Days}天{use.Hours}小时{use.Minutes}分{use.Seconds}秒";
        }

        public static string GetTimeByUsed_Minute(double TimeStamp)//sec
        {
            //DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            //var startTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1), TimeZoneInfo.Utc, TimeZoneInfo.Local);
            //var use = timeflag.AddSeconds(TimeStamp) - timeflag;
            var use = TimeSpan.FromSeconds(TimeStamp);
            return $"{use.Days}天{use.Hours:00}小时{use.Minutes:00}分";
        }

        public static double GetTimstamp(DateTime datetime)
        {
            return (datetime - timeflag).TotalMilliseconds;
        }

        public static long ConvertDateTimeSec(DateTime time)
        {
            //DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1));
            return (long)(time - timeflag).TotalSeconds;
        }

        //返回当前时间的季度
        public static int GetQuarterNum(DateTime dt)
        {
            int year = dt.Year;
            int jd;
            DateTime dt0 = new DateTime(year, 1, 1);
            DateTime dt1 = new DateTime(year, 4, 1);
            DateTime dt2 = new DateTime(year, 7, 1);
            DateTime dt3 = new DateTime(year, 10, 1);
            if (dt.CompareTo(dt1) < 0)
                jd = 1;
            else if (dt.CompareTo(dt2) < 0)
                jd = 2;
            else if (dt.CompareTo(dt3) < 0)
                jd = 3;
            else
                jd = 4;
            return jd;
        }

        //返回当前日期上半年下半年
        //返回当前时间的季度
        public static string GetHalfNum(DateTime dt)
        {
            int year = dt.Year;
            string half;
            DateTime dt1 = new DateTime(year, 7, 1);

            if (dt.CompareTo(dt1) < 0)
                half = "H1";
            else
                half = "H2";
            return half;
        }

        /// <summary>
        /// 获取已运行时间
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public static string GetUpTime(DateTime startTime)//sec
        {
            TimeSpan ts = DateTime.Now - startTime;
            int day = ts.Days;
            int hour = ts.Hours;
            int min = ts.Minutes;
            int sec = ts.Seconds;
            return day.ToString() + "天" + hour.ToString() + "小时" + min.ToString() + "分" + sec.ToString() + "秒";
        }
    }
}
