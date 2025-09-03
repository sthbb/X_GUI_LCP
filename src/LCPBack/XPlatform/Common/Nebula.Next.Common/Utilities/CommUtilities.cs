using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;

namespace Nebula.Next.Common.Utilities
{
    public static class CommUtilities
    {
        static BinaryFormatter binaryFormatter = new BinaryFormatter();
        /// <summary>
        /// 从Byte数组反序列化为对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static T DeserializeFromBinary<T>(byte[] data)
        {
            using (MemoryStream memStream = new MemoryStream(data))
            {
                object newobj = binaryFormatter.Deserialize(memStream);
                memStream.Close();
                return (T)newobj;
            }
        }

        public static string DateTimeToStr8(string parameter, int mm)
        {
            try
            {
                if (DateTime.TryParse(parameter, out var dtValue))
                {
                    return dtValue.AddSeconds(mm).ToString("yyyyMMdd");
                }
                else
                    return parameter;
            }
            catch
            {

            }
            return parameter;
        }

        /// <summary>
        /// 获取当前时间是当年的第几周 周日到周六
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static int GetWeekIndexByYear(DateTime dt, out int year)
        {
            dt = Convert.ToDateTime(dt.ToString("yyyy-MM-dd"));
            int currYear = dt.Year;
            //当前时间当年的第一天
            DateTime time = Convert.ToDateTime(dt.ToString("yyyy") + "-01-01");
            TimeSpan ts = dt - time;
            //当年第一天是星期几
            int firstDayOfWeek = (int)time.DayOfWeek;
            //获取当前时间已过的总天数（四舍五入）
            int day = int.Parse(ts.TotalDays.ToString("F0")) + 1;

            //今年第一天星期日
            if (firstDayOfWeek != 0)
            {
                day = day + firstDayOfWeek;
            }
            //第一个星期完整的7天+ 当前时间这个星期的7天 除以7
            int week = day / 7 + (day % 7 == 0 ? 0 : 1);
            //第一天不是星期一
            //if (firstDayOfWeek!=1)
            //{
            //    week--;
            //    if (week==0)
            //    {
            //        return GetWeekIndexByYear(Convert.ToDateTime(dt.ToString("yyyy") + "-01-01").AddDays(-1),out year);
            //    }
            //}
            year = currYear;
            return week;
        }

        public static int GetWeekOfYear(DateTime dt)
        {

            System.Globalization.GregorianCalendar gc = new System.Globalization.GregorianCalendar();
            int weekOfYear = gc.GetWeekOfYear(dt, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            return weekOfYear;
        }

        public static string StringDateTimeToTimeKey(string parameter)
        {
            try
            {
                if (DateTime.TryParse(parameter, out var dtValue))
                {
                    return dtValue.ToString("yyyyMMddHHmm");
                }
                else
                    return parameter;
            }
            catch
            {

            }
            return parameter;
        }

        public static int GetCNWeek(DateTime dt)
        {
            int cnweek = 0;
            switch (dt.DayOfWeek.ToString())
            {
                case "Monday":
                    cnweek = 1;
                    break;
                case "Tuesday":
                    cnweek = 2;
                    break;
                case "Wednesday":
                    cnweek = 3;
                    break;
                case "Thursday":
                    cnweek = 4;
                    break;
                case "Friday":
                    cnweek = 5;
                    break;
                case "Saturday":
                    cnweek = 6;
                    break;
                case "Sunday":
                    cnweek = 0;
                    break;

            }
            return cnweek;
        }

        /// <summary>
        /// 将对象转换为Byte数组
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] SerializeFromBinary<T>(T data)
        {
            using (MemoryStream memStream = new MemoryStream())
            {
                binaryFormatter.Serialize(memStream, data);
                return memStream.ToArray();
            }
        }

        public static string GetJsonByObject(Object obj)
        {
            //实例化DataContractJsonSerializer对象，需要待序列化的对象类型
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            //实例化一个内存流，用于存放序列化后的数据
            MemoryStream stream = new MemoryStream();
            //使用WriteObject序列化对象
            serializer.WriteObject(stream, obj);
            //写入内存流中
            byte[] dataBytes = new byte[stream.Length];
            stream.Position = 0;
            stream.Read(dataBytes, 0, (int)stream.Length);
            //通过UTF8格式转换为字符串
            return Encoding.UTF8.GetString(dataBytes);
        }

        public static Object GetObjectByJson(string jsonString, Object obj)
        {
            //实例化DataContractJsonSerializer对象，需要待序列化的对象类型
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            //把Json传入内存流中保存
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonString));
            // 使用ReadObject方法反序列化成对象
            return serializer.ReadObject(stream);
        }

        //private static char[] random = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e' };
        private static char[] randomFDC = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd' };
        private static Random r = new Random();

        /// <summary> 
        /// 获取Systembyte HEX
        /// systembyte 第一位第一个字节用e表示Sceanrio的消息
        /// </summary>
        /// <returns></returns>
        /// systembyte 最大 ff ff ff ff
        public static long GetSystembyteHex_EAP()
        {
            var hex = "e" + Guid.NewGuid().ToString().Substring(24, 1) + Guid.NewGuid().ToString().Substring(6, 2) + Guid.NewGuid().ToString().Substring(10, 2) + Guid.NewGuid().ToString().Substring(16, 2);
            return Convert.ToInt64(hex, 16);
        }

        /// <summary> 
        /// 获取Systembyte HEX
        /// systembyte 第一位第一个字节用f表示RMS的消息
        /// </summary>
        /// <returns></returns>
        /// systembyte 最大 ff ff ff ff
        public static long GetSystembyteHex_RMS()
        {
            var hex = "f" + Guid.NewGuid().ToString().Substring(24, 1) + Guid.NewGuid().ToString().Substring(6, 2) + Guid.NewGuid().ToString().Substring(10, 2) + Guid.NewGuid().ToString().Substring(16, 2);
            return Convert.ToInt64(hex, 16);
        }

        /// <summary>
        /// 获取SystemByte
        /// 第一位前一个字节 0-d 表示FDC的Systembyte(之前已取消的定义： 第一位前一个字节 0-e 表示FDC的Systembyte）
        /// </summary>
        /// <returns></returns>
        public static long GetSystembyteHex_FDC()
        {
            var hex = randomFDC[r.Next(0, randomFDC.Length - 1)].ToString() + Guid.NewGuid().ToString().Substring(24, 1) + Guid.NewGuid().ToString().Substring(6, 2) + Guid.NewGuid().ToString().Substring(10, 2) + Guid.NewGuid().ToString().Substring(16, 2);
            return Convert.ToInt64(hex, 16);
        }

        public static int ToInt(object value, int defaultValue = 0)
        {
            if (value == null)
            {
                return defaultValue;
            }
            int.TryParse(value.ToString(), out defaultValue);
            return defaultValue;
        }

        public static long ToLong(object value, long defaultValue = 0)
        {
            if (value == null)
            {
                return defaultValue;
            }
            long.TryParse(value.ToString(), out defaultValue);
            return defaultValue;
        }

        public static int ToInt(string value, int defaultValue = 0)
        {
            int.TryParse(value, out defaultValue);
            return defaultValue;
        }

        public static double ToDouble(string value, double defaultValue = 0)
        {
            double.TryParse(value, out defaultValue);
            return defaultValue;
        }

        public static float ToFloat(string value, float defaultValue = 0)
        {
            float.TryParse(value, out defaultValue);
            return defaultValue;
        }

        public static int? ToNullableInt(object value, int defaultValue = 0)
        {
            if (value == null)
            {
                return null;
            }
            int.TryParse(value.ToString(), out defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// 获取容量转换后带单位的字符串
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public static string GetSizeText(double size)
        {
            /* 
             * 1B = 1
             * 1KB = 1B * 1024                     * 0.9 = 921.6
             * 1MB = 1K * 1024 = 1048576           * 0.9 = 943718.4
             * 1GB = 1M * 1024 = 1073741824        * 0.9 = 966367641.6
             * 1TB = 1G * 1024 = 1099511627776     * 0.9 = 989560464998.4
             */
            if (size <= 921.6)
            {
                return $"{Math.Round(size, 2):N2}B";
            }
            else if (size <= 943718.4)
            {
                return $"{Math.Round(size / 1024, 2):N2}KB";
            }
            else if (size <= 966367641.6)
            {
                return $"{Math.Round(size / 1048576, 2):N2}MB";
            }
            else if (size <= 989560464998.4)
            {
                return $"{Math.Round(size / 1073741824, 2):N2}GB";
            }
            else
            {
                return $"{Math.Round(size / 1099511627776, 2):N2}TB";
            }
        }

        /// <summary>
        /// 获取出KB对应的文本
        /// </summary>
        /// <param name="kbsize"></param>
        /// <returns></returns>
        public static string GetKBSizeText(double kbsize)
        {
            /* 
             * 1K = 1024                          * 0.9 = 921.6
             * 1M = 1K * 1024 = 1048576           * 0.9 = 943718.4
             * 1G = 1M * 1024 = 1073741824        * 0.9 = 966367641.6
             * 1T = 1G * 1024 = 1099511627776     * 0.9 = 989560464998.4
             */
            if (kbsize <= 921.6)
            {
                return $"{Math.Round(kbsize, 2):N2}KB";
            }
            else if (kbsize <= 943718.4)
            {
                return $"{Math.Round(kbsize / 1024, 2):N2}MB";
            }
            else if (kbsize <= 966367641.6)
            {
                return $"{Math.Round(kbsize / 1048576, 2):N2}GB";
            }
            else
            {
                return $"{Math.Round(kbsize / 1073741824, 2):N2}TB";
            }
        }

        public static string GetSizeText(int size)
        {
            /* 
             * 1B = 1
             * 1KB = 1B * 1024                     * 0.9 = 921.6
             * 1MB = 1K * 1024 = 1048576           * 0.9 = 943718.4
             * 1GB = 1M * 1024 = 1073741824        * 0.9 = 966367641.6
             * 1TB = 1G * 1024 = 1099511627776     * 0.9 = 989560464998.4
             */
            if (size <= 921.6)
            {
                return $"{MathF.Round(float.Parse(size.ToString()), 2):N2}B";
            }
            else if (size <= 943718.4)
            {
                return $"{MathF.Round(size / 1024F, 2):N2}KB";
            }
            else if (size <= 966367641.6)
            {
                return $"{MathF.Round(size / 1048576F, 2):N2}MB";
            }
            else if (size <= 989560464998.4)
            {
                return $"{MathF.Round(size / 1073741824F, 2):N2}GB";
            }
            else
            {
                return $"{MathF.Round(size / 1099511627776F, 2):N2}TB";
            }
        }

        public static string GetSizeText(long size)
        {
            /* 
             * 1B = 1
             * 1KB = 1B * 1024                     * 0.9 = 921.6
             * 1MB = 1K * 1024 = 1048576           * 0.9 = 943718.4
             * 1GB = 1M * 1024 = 1073741824        * 0.9 = 966367641.6
             * 1TB = 1G * 1024 = 1099511627776     * 0.9 = 989560464998.4
             */
            if (size <= 921.6)
            {
                return $"{Math.Round(double.Parse(size.ToString()), 2):N2}B";
            }
            else if (size <= 943718.4)
            {
                return $"{Math.Round(size / 1024D, 2):N2}KB";
            }
            else if (size <= 966367641.6)
            {
                return $"{Math.Round(size / 1048576D, 2):N2}MB";
            }
            else if (size <= 989560464998.4)
            {
                return $"{Math.Round(size / 1073741824D, 2):N2}GB";
            }
            else
            {
                return $"{Math.Round(size / 1099511627776D, 2):N2}TB";
            }
        }

        /// <summary>
        ///时间转换成天/时/分/秒
        /// </summary>
        /// <param name="second"></param>
        /// <returns></returns>
        public static string GetTimeText(int second)
        {
            TimeSpan ts = new TimeSpan(0, 0, second);
            string str = "";
            if (ts.Days > 0)
            {
                return ts.Days.ToString() + "天" + ts.Hours.ToString() + "小时" + ts.Minutes.ToString() + "分钟" + ts.Seconds + "秒";
            }
            if (ts.Days == 0 && ts.Hours > 0)
            {
                return ts.Hours.ToString() + "小时" + ts.Minutes.ToString() + "分钟" + ts.Seconds + "秒";
            }
            if (ts.Days == 0 && ts.Hours == 0 && ts.Minutes > 0)
            {
                return ts.Minutes.ToString() + "分钟" + ts.Seconds + "秒";
            }
            if (ts.Days == 0 && ts.Hours == 0 && ts.Minutes == 0)
            {
                return ts.Seconds + "秒";
            }
            return str;
        }

        public static DataTable EntitiesToDataTable<T>(IEnumerable<T> entites)
        {
            Type t = typeof(T);
            DataTable dt = new DataTable(t.Name);
            PropertyInfo[] properties = t.GetProperties();
            foreach (var property in properties)
            {
                dt.Columns.Add(property.Name, GetCoreType(property.PropertyType));
            }
            foreach (var item in entites)
            {
                var row = dt.NewRow();
                foreach (var property in properties)
                {
                    var value = property.GetValue(item, null);
                    row[property.Name] = value;
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        private static Type GetCoreType(Type t)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return System.Nullable.GetUnderlyingType(t);
            }
            else
            {
                return t;
            }
        }

        /// <summary>
        /// 给相同类赋值
        /// </summary>
        /// <typeparam name="TIn"></typeparam>
        /// <typeparam name="TOut"></typeparam>
        /// <param name="tIn"></param>
        /// <returns></returns>
        public static TOut TransReflection<TIn, TOut>(TIn tIn)
        {
            TOut tOut = Activator.CreateInstance<TOut>();
            var tInType = tIn.GetType();
            foreach (var itemOut in tOut.GetType().GetProperties())
            {
                var itemIn = tInType.GetProperty(itemOut.Name); ;
                if (itemIn != null)
                {
                    itemOut.SetValue(tOut, itemIn.GetValue(tIn));
                }
            }
            return tOut;
        }

        public static IEnumerable<Guid> ToGuids(string[] stringArray)
        {
            foreach (var item in stringArray)
            {
                if (System.Guid.TryParse(item, out Guid result))
                {
                    yield return result;
                }
            }
        }

        /// <summary>
        /// 验证字符串是否是域名
        /// </summary>
        /// <param name="str">指定字符串</param>
        /// <returns></returns>
        public static bool IsDomain(string str)
        {
            string pattern = @"^[a-zA-Z0-9][-a-zA-Z0-9]{0,62}(\.[a-zA-Z0-9][-a-zA-Z0-9]{0,62})+$";
            return IsMatch(pattern, str);
        }
        /// <summary>
        /// 判断一个字符串，是否匹配指定的表达式(区分大小写的情况下)
        /// </summary>
        /// <param name="expression">正则表达式</param>
        /// <param name="str">要匹配的字符串</param>
        /// <returns></returns>
        public static bool IsMatch(string expression, string str)
        {
            Regex reg = new Regex(expression);
            if (string.IsNullOrEmpty(str))
                return false;
            return reg.IsMatch(str);
        }

        /// <summary>
        /// SHA512 Hash 函数
        /// </summary>
        /// <returns></returns>
        public static string SHA512(string str)
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(str);
            var hashValue = System.Security.Cryptography.SHA512.HashData(bytes);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < hashValue.Length; i++)
            {
                sb.Append(hashValue[i].ToString("x2"));
            }
            return sb.ToString();

        }
    }
}
